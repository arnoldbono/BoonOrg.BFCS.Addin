// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class ExtendClippedTrajectorySurface : IExtendClippedTrajectorySurface
    {
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly Func<ITrajectoryRibbon> m_trajectoryRibbonFunc;
        private readonly Func<ITrajectoryRibbonSurface> m_trajectoryRibbonSurfaceFunc;

        private IVectorFieldEvaluator m_vectorFieldEvaluator;

        private struct ClipResult
        {
            internal int index;
            internal int timeStep;
            internal bool clipped;
            internal int indexOnRibbon;

            public ClipResult()
            {
                index = 0;
                timeStep = int.MaxValue;
                clipped = false;
                indexOnRibbon = ITrajectoryRibbon.RibbonTrajectoryCount;
            }

            public ClipResult(int index, int stepIndex, bool clipped, int indexOnRibbon)
            {
                this.index = index;
                this.timeStep = stepIndex;
                this.clipped = clipped;
                this.indexOnRibbon = indexOnRibbon;
            }

            public void Replace(ClipResult clipResult)
            {
                index = clipResult.index;
                timeStep = clipResult.timeStep;
                clipped = clipResult.clipped;
                indexOnRibbon = clipResult.indexOnRibbon;
            }

            public override string ToString() =>
                $@"index: {index}, stepIndex: {timeStep}, clipped: {clipped}, indexOnRibbon: {indexOnRibbon}";
        }

        public ExtendClippedTrajectorySurface(Func<IBezierCurve> bezierCurveFunc,
            Func<ITrajectoryRibbon> trajectoryRibbonFunc,
            Func<ITrajectoryRibbonSurface> trajectoryRibbonSurfaceFunc)
        {
            m_bezierCurveFunc = bezierCurveFunc;
            m_trajectoryRibbonFunc = trajectoryRibbonFunc;
            m_trajectoryRibbonSurfaceFunc = trajectoryRibbonSurfaceFunc;
        }

        public void Configure(IVectorFieldEvaluator vectorFieldEvaluator)
        {
            m_vectorFieldEvaluator = vectorFieldEvaluator;
        }

        public void CollectTrajectories(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is not ITrajectorySurface3D surface)
            {
                return;
            }

            List<(ITrajectoryRibbon ribbon, int timeStep)> ribbons = new();

            // If a ribbon surface needs extending, set it to done and create a new ribbon surface.
            foreach (var ribbonSurface in surface.TrajectoryRibbonSurfaces)
            {
                var wavefront = ribbonSurface.LastWavefront;
                Debug.Assert(wavefront != null);

                var timeStep = wavefront.TimeStep;
                if (timeStep == 0)
                {
                    continue;
                }

                var ribbonIndex = 0;

                foreach (var ribbon in ribbonSurface.Ribbons)
                {
                    Debug.Assert(ribbon.FirstTimeStep <= timeStep);

                    var indexOfFirstRibbonTrajectoryInWavefront = ribbonIndex * 4; // adjecent ribbons share a trajectory

                    var trajectories = ribbon.GetTrajectories();

                    ClipResult result = new();
                    List<ClipResult> results = new();

                    var ribbonPosition = 0;
                    foreach (var trajectory in trajectories)
                    {
                        var pointIndex = wavefront.GetPointIndex(trajectory.Identification.Id);

                        var clipResult = FindClipOnTrajectory(trajectory, wavefront.TimeStep, pointIndex, ribbonPosition);
                        results.Add(clipResult);

                        // ignore trajectory 1 and 3
                        if (ribbonPosition % 2 == 0 && clipResult.clipped && clipResult.timeStep < result.timeStep)
                        {
                            result = clipResult;
                        }

                        ++ribbonPosition;
                    }

                    if (!result.clipped || trajectories.Any(x => x.LastTimeStep < result.timeStep))
                    {
                        // TODO Each ribbon that do not need to be extended need to be copied to the new ribbon surface
                        continue;
                    }

                    // Do we need to extend left side (right side is clipped),
                    // middle (left is clipped and right is clipped),
                    // or right side (left side is clipped)
                    var clipStepIndex = result.timeStep;

                    var extendLeft = results[0].timeStep > clipStepIndex && results[4].timeStep == clipStepIndex && results[2].timeStep > clipStepIndex;
                    var extendMiddle = results[2].timeStep > clipStepIndex && results[0].timeStep == clipStepIndex && results[4].timeStep == clipStepIndex;
                    var extendRight = results[4].timeStep > clipStepIndex && results[0].timeStep == clipStepIndex && results[2].timeStep > clipStepIndex;

                    var trajectory0 = trajectories[0];
                    var trajectory1 = trajectories[1];
                    var trajectory2 = trajectories[2];
                    var trajectory3 = trajectories[3];
                    var trajectory4 = trajectories[4];

                    // Find the index that belongs to the clipStepIndex
                    var clipStepIndex0 = FindStepIndex(trajectory0, clipStepIndex);
                    var clipStepIndex1 = FindStepIndex(trajectory1, clipStepIndex);
                    var clipStepIndex2 = FindStepIndex(trajectory2, clipStepIndex);
                    var clipStepIndex3 = FindStepIndex(trajectory3, clipStepIndex);
                    var clipStepIndex4 = FindStepIndex(trajectory4, clipStepIndex);

                    var curve = m_bezierCurveFunc();
                    curve.SetPointsToControlPoints(trajectory0[clipStepIndex0].Position,
                        trajectory1[clipStepIndex1].Position,
                        trajectory3[clipStepIndex3].Position,
                        trajectory4[clipStepIndex4].Position);

                    if (extendLeft)
                    {
                        var newRibbon = m_trajectoryRibbonFunc();
                        newRibbon.TrajectoryIds[0] = trajectory0.Identification.Id;
                        newRibbon.TrajectoryIds[3] = trajectory1.Identification.Id;
                        newRibbon.TrajectoryIds[4] = trajectory2.Identification.Id;
                        newRibbon.SetRibbonPointsFromCurve(curve, new int[] { 1, 2 }, 0.0, 2.0, // Divide by 2.0 to get the range from 0.0 to 0.5
                            trajectory0[clipStepIndex0].TrajectoryLength,
                            trajectory4[clipStepIndex2].TrajectoryLength,
                            m_vectorFieldEvaluator, surface, clipStepIndex);
                        ribbons.Add((newRibbon, clipStepIndex));
                    }

                    // TODO middle and right
                }
            }

            foreach (var ribbon in ribbons)
            {
                var trajectoryRibbonSurface = m_trajectoryRibbonSurfaceFunc();
                trajectoryRibbonSurface.Set(new ITrajectoryRibbon[] { ribbon.ribbon }, surface, ribbon.timeStep);
                surface.Add(trajectoryRibbonSurface);
            }

            integrationItem.AddTrajectories(surface.GetTrajectories().Where(x => !x.Done));
        }

        private static ClipResult FindClipOnTrajectory(ITrajectory3D trajectory, int timeStep, int pointIndex, int ribbonPosition)
        {
            ClipResult retval = new(0, int.MaxValue, false, ribbonPosition);

            var count = trajectory.Count;

            for (var index = pointIndex; index < count; ++index)
            {
                if (trajectory[index].HasMarker(Marker.Clip))
                {
                    retval.index = index;
                    retval.timeStep = timeStep;
                    retval.clipped = true;
                    break;
                }

                if (trajectory[index].HasMarker(Marker.Step))
                {
                    ++timeStep;
                }
            }
            
            return retval;
        }

        private static int FindStepIndex(ITrajectory3D trajectory, int stepIndexToFind)
        {
            var stepIndex = trajectory.FirstTimeStep;
            var count = trajectory.Count;

            for (var index = 0; index < count; ++index)
            {
                if (stepIndex == stepIndexToFind)
                {
                    return index;
                }

                if (trajectory[index].HasMarker(Marker.Step))
                {
                    ++stepIndex;
                }
            }

            return -1;
        }
    }
}
