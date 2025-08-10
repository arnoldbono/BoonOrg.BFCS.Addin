// (c) 2016, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class ClipIntegrationTask : IClipIntegrationTask
    {
        // Multi-threading issue; need a curve per trajectory.
        private readonly Dictionary<Guid, IBezierCurve> m_curves = new();
        private readonly Func<IBezierCurve> m_bezierCurveFunc;

        private IClipSettings m_clipSettings;
        private IVectorFieldEvaluator m_vectorFieldEvaluator;

        public ClipIntegrationTask(Func<IBezierCurve> bezierCurveFunc)
        {
            m_bezierCurveFunc = bezierCurveFunc;
        }

        public void Configure(IClipSettings clipSettings, IVectorFieldEvaluator vectorFieldEvaluator)
        {
            m_clipSettings = clipSettings;
            m_vectorFieldEvaluator = vectorFieldEvaluator;
        }

        public void PreIntegration(IIntegrationItem _, IEnumerable<ITrajectory3D> trajectories)
        {
            var clipList = m_clipSettings?.DistanceItems.Where(x => x != null).ToArray();
            if (clipList == null || clipList.Length == 0)
            {
                return;
            }

            foreach (var trajectory in trajectories)
            {
                if (m_curves.ContainsKey(trajectory.Identification.Id))
                {
                    continue;
                }

                m_curves.Add(trajectory.Identification.Id, m_bezierCurveFunc());

                var position = trajectory.Last.Position;

                foreach (var clipBoundary in clipList)
                {
                    if (clipBoundary != null && clipBoundary.Distance(position) > 0.0)
                    {
                        trajectory.Properties |= ETrajectoryProperties.OutsideDomain;
                        break;
                    }
                }
            }
        }

        public void PostIntegrationStep(IIntegrationItem _, ITrajectory3D trajectory)
        {
            if (trajectory.Done)
            {
                return;
            }

            bool isInsideDomain = ClipTrajectory(trajectory);
            if (!isInsideDomain)
            {
                trajectory.Properties |= ETrajectoryProperties.OutsideDomain;
                trajectory.Last.SetMarker(Marker.OutsideDomain, true);
            }
        }

        private bool ClipTrajectory(ITrajectory3D trajectory)
        {
            var isInsideDomain = true; // retval

            var clipList = m_clipSettings?.DistanceItems.Where(x => x != null).ToArray();
            if (clipList == null || clipList.Length == 0)
            {
                return isInsideDomain;
            }

            var curve = m_curves[trajectory.Identification.Id];

            var count = trajectory.Count;
            var pointIndex = count - 1;
            Debug.Assert(pointIndex >= 0);

            var accuracy2 = m_clipSettings.AdaptiveAccuracy * m_clipSettings.AdaptiveAccuracy;

            var point2 = trajectory[pointIndex];
            Debug.Assert(point2.HasMarker(Marker.Step));
            var pointIndex2 = pointIndex;

            trajectory.GetNextStep(pointIndex, ETrajectoryDirection.Reverse, out var pointIndex1);
            var point1 = trajectory[pointIndex1];

            var stepSize = trajectory.GetStepSize(pointIndex1, pointIndex);

            curve.SetPointsToControlPoints(stepSize, point1, point2);

            // NOTE. No Clip markers have been placed between 'point1' and 'point2'.
            var newPointCount = 0;
            foreach (var item in clipList)
            {
                var position1 = point1.Position;
                var position2 = point2.Position;

                var distance1 = item.Distance(position1);
                var distance2 = item.Distance(position2);

                var isInside1 = distance1 < 0.0;
                var isInside2 = distance2 < 0.0;

                distance1 = Math.Abs(distance1);
                distance2 = Math.Abs(distance2);

                // see if clipping is necessary, if not continue with next:
                isInsideDomain = isInsideDomain && isInside2;
                if (isInside1 == isInside2)
                {
                    continue;
                }

                // Perform clipping
                if (!m_clipSettings.Adaptive)
                {
                    point2.SetMarker(Marker.Clip, true);
                    point2.SetMarker(Marker.ClipCritical, true);

                    // TODO
                    //foreach (IAttribute attribute in item.Attributes)
                    //{
                    //    if (attribute is AttributeClipPassThrough)
                    //    {
                    //        point2.SetMarker(Marker.ClipCritical, false);
                    //        break; // for now
                    //    }
                    //}
                    continue;
                }

                // Use Picard iteration to find clipping point.
                // t = 0.5 is a good starting aPoint:
                var position = position2.Clone();
                var t = 1.0;
                var beginT = 0.0;
                var endT = 1.0;
                var iteration = 0;
                var insideNorm = false;

                do
                {
                    ++iteration;

                    if (iteration >= m_clipSettings.MaxIterations)
                    {
                        throw new InvalidOperationException("clipping accuracy requires too many operations");
                    }

                    t = m_clipSettings.Picard
                        ? 0.5 * (beginT + endT)
                        : beginT + (endT - beginT) * distance1 / (distance1 + distance2);

                    curve.ComputePoint(t, position);
                    var d = item.Distance(position);
                    var norm = m_clipSettings.DistanceNorm ? d : Math.Max(Math.Abs(t - beginT), Math.Abs(t - endT));
                    insideNorm = (norm * norm) < accuracy2;

                    if (!insideNorm)
                    {
                        var inside = d < 0.0;
                        d = Math.Abs(d);
                        if (isInside1 == inside)
                        {
                            beginT = t;
                            distance1 = d;
                        }
                        else
                        {
                            endT = t;
                            distance2 = d;
                        }
                    }
                }
                while (!insideNorm);

                // store interpolation point:
                int pointNewIndex = pointIndex1 + 1;
                if (newPointCount > 0)
                {
                    // Some intersection points may have been placed
                    // already between 'point1' and 'point2'
                    while (true)
                    {
                        // index of point_new equals index of point2?
                        if (pointNewIndex == pointIndex2)
                        {
                            break;
                        }

                        // make sure that the intersection point are
                        // ordered by increasing step size.
                        var pointT = trajectory[pointNewIndex];
                        if (pointT.HasMarker(Marker.Clip) && pointT.StepSize > t)
                        {
                            break;
                        }
                        ++pointNewIndex;
                    }
                }

                ++newPointCount;
                ++pointIndex2;

                var pointAdd = trajectory.CreateAndInsert(pointNewIndex, position, m_vectorFieldEvaluator.Evaluate(position));
                pointAdd.StepSize = t;
                pointAdd.SetMarker(Marker.Clip, true);
                pointAdd.SetMarker(Marker.ClipCritical, true);

                // TODO
                //foreach (IAttribute attribute in item.Attributes)
                //{
                //    if (attribute is AttributeClipPassThrough)
                //    {
                //        pointAdd.SetMarker(Marker.ClipCritical, false);
                //        break; // for now
                //    }
                //}
            }

            if (newPointCount > 0)
            {
                // Repair step sizes of trajectory
                var sumStepSizes = 0.0;
                while (true)
                {
                    var point = trajectory[pointIndex];
                    if (pointIndex + 1 < pointIndex2)
                    {
                        var pointNext = trajectory[pointIndex + 1];
                        var theLocalStepSize = pointNext.StepSize;
                        sumStepSizes += theLocalStepSize;
                        point.StepSize = sumStepSizes * stepSize;
                    }
                    else
                    {
                        point.StepSize = (1.0 - sumStepSizes) * stepSize;
                        break;
                    }
                    ++pointIndex;
                }
            }
            return isInsideDomain;
        }
    }
}
