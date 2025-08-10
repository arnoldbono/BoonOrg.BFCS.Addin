// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class TrajectoryToTrimeshConverter : ITrajectoryToTrimeshConverter
    {
        private const int kCircleControlPoints = 12;

        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<ITrajectory3D> m_trajectoryFunc;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly ITrimeshCreator m_trimeshCreator;
        private readonly ICircleToTrajectoryConverter m_converter;

        public TrajectoryToTrimeshConverter(IVectorLogic vectorLogic,
            Func<ITrajectory3D> trajectoryFunc,
            Func<IBezierCurve> bezierCurveFunc,
            ITrimeshCreator trimeshCreator,
            ICircleToTrajectoryConverter converter)
        {
            m_vectorLogic = vectorLogic;
            m_trajectoryFunc = trajectoryFunc;
            m_bezierCurveFunc = bezierCurveFunc;
            m_trimeshCreator = trimeshCreator;
            m_converter = converter;
        }

        public ITrimesh TrajectoryToTubularTrimesh(ITrajectory3D trajectory, double tubeRadius, int lengthMultiple, string name)
        {
            int trajectoryPointCount = trajectory.Count;
            if (trajectoryPointCount <= 1)
            {
                // No points, that is okay
                return null;
            }

            if (tubeRadius <= 0.0)
            {
                tubeRadius = 0.01;
            }

            var previousTrajectoryPoint = trajectory[0];

            var curve = m_bezierCurveFunc();
            var tubeTrajectory1 = m_trajectoryFunc();
            var tubeTrajectory2 = m_trajectoryFunc();
            var lastUp = m_vectorLogic.GetCrossProduct(trajectory[0].Tangent, trajectory[1].Tangent);

            var stepSize = 0.0;
            var copyLastToFirst = false;

            for (int trajectoryPointIndex = 1; trajectoryPointIndex < trajectoryPointCount; ++trajectoryPointIndex)
            {
                var trajectoryPoint = trajectory[trajectoryPointIndex];

                stepSize += previousTrajectoryPoint.StepSize;
                if (!trajectoryPoint.HasMarker(Marker.Step))
                {
                    continue;
                }

                // Initialize Bezier curve from a section between two trajectory points:
                curve.SetPointsToControlPoints(stepSize, previousTrajectoryPoint, trajectoryPoint);

                BezierCurveToTubularTrimesh(curve, tubeTrajectory1, tubeTrajectory2, tubeRadius, lengthMultiple, copyLastToFirst, lastUp);

                previousTrajectoryPoint = trajectoryPoint;
                stepSize = 0.0;
                copyLastToFirst = true;
            }

            return m_trimeshCreator.Create(name);
        }

        private void BezierCurveToTubularTrimesh(IBezierCurve curve, ITrajectory3D tubeTrajectory1, ITrajectory3D tubeTrajectory2,
            double radius, int lengthMultiple, bool copyLastToFirst, IVector lastUp)
        {
            int j = 0;
            if (copyLastToFirst)
            {
                // The last control points from previous curve will be the first control points on this curve
                j = 1;
            }

            if (lengthMultiple <= 1)
            {
                lengthMultiple = 5;
            }

            var length = curve.ComputeLength();
            var maxTriangleLength = radius * lengthMultiple;
            var count = 2;
            if (length > maxTriangleLength)
            {
                count = (int)Math.Ceiling(length / maxTriangleLength);
            }

            var scale = 1.0 / radius;

            var circleOriginPrev = curve.ComputePoint(0.0); // point on the curve used as the circle's origin.

            for (; j < count; ++j)
            {
                tubeTrajectory1.Clear();

                if (j != 0)
                {
                    foreach (var point in tubeTrajectory2)
                    {
                        tubeTrajectory1.Add(point);
                    }
                }

                tubeTrajectory2.Clear();

                double fraction = j / (double)(count - 1);

                var circleOrigin = curve.ComputePoint(fraction); // point on the curve used as the circle's origin.
                var circleNormal = curve.ComputeDerivative(fraction); // trajectory tangent used as circe normal.
                if (circleNormal.Length2 < 10.0e-16)
                {
                    double f1 = fraction;
                    double f2 = fraction;
                    if (j + 1 == count)
                    {
                        f1 = (j - 1) / (double)(count - 1);
                    }
                    else
                    {
                        f2 = (j + 1) / (double)(count - 1);
                    }
                    circleNormal = m_vectorLogic.Subtract(curve.ComputePoint(f2), curve.ComputePoint(f1));
                }
                circleNormal.Normalize();

                if (lastUp.Length2 < 10.0e-16)
                {
                    m_vectorLogic.ComputeSpanVectors(circleNormal, lastUp, out var span1, out _);
                    lastUp.Set(span1);
                }

                var up = m_vectorLogic.ProjectNormalToPlane(circleNormal, lastUp);
                lastUp.Set(up);

                // Note. For points on a straight line, the 'up' vector has zero length. This is not a problem downstream.

                // Add one point, that will not be used (since it is equal to the starting point).
                m_converter.CircleToTrajectory(circleOrigin, circleNormal, radius, up, tubeTrajectory2, kCircleControlPoints + 1);

                if (j == 0)
                {
                    continue;
                }

                var p2 = tubeTrajectory1[0].Position;
                var p4 = tubeTrajectory2[0].Position;

                var n2 = m_vectorLogic.Subtract(p2, circleOriginPrev);
                var n4 = m_vectorLogic.Subtract(p4, circleOrigin);

                n2.Scale(scale); // Normalize
                n4.Scale(scale);

                for (var i = 1; i <= kCircleControlPoints; ++i)
                {
                    var p1 = p2;
                    var p3 = p4;

                    var n1 = n2;
                    var n3 = n4;

                    p2 = tubeTrajectory1[i].Position;
                    p4 = tubeTrajectory2[i].Position;

                    n2 = m_vectorLogic.Subtract(p2, circleOriginPrev);
                    n4 = m_vectorLogic.Subtract(p4, circleOrigin);

                    n2.Scale(scale);
                    n4.Scale(scale);

                    var i1 = m_trimeshCreator.AddVertex(p1, n1);
                    var i2 = m_trimeshCreator.AddVertex(p2, n2);
                    var i3 = m_trimeshCreator.AddVertex(p3, n3);
                    var i4 = m_trimeshCreator.AddVertex(p4, n4);

                    m_trimeshCreator.AddTriangle(i1, i2, i3);
                    m_trimeshCreator.AddTriangle(i3, i2, i4);
                }

                m_trimeshCreator.UpdateIndexCheckForDuplicates();

                circleOriginPrev = circleOrigin;
            }
        }
    }
}
