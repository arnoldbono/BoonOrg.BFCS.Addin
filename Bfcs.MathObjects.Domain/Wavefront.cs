// (C) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Linq;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Wavefront : IWavefront
    {
        private readonly Func<IWavefrontPoint> m_wavefrontPointFunc;
        private readonly Func<ITrajectoryPoint3D> m_trajectoryPointFunc;

        public IWavefrontPoint[] WavefrontPoints { get; private set; }

        public int RibbonCount => WavefrontPoints == null ? 0 : (WavefrontPoints.Length - 1) / (ITrajectoryRibbon.RibbonTrajectoryCount - 1);

        public int TimeStep { get; private set; }

        public bool Done { get; set; }

        public Wavefront(Func<IWavefrontPoint> wavefrontPointFunc, Func<ITrajectoryPoint3D> trajectoryPointFunc)
        {
            m_wavefrontPointFunc = wavefrontPointFunc;
            m_trajectoryPointFunc = trajectoryPointFunc;
        }

        public void Set(ITrajectoryCollection trajectories)
        {
            var wavefrontPoints = new List<IWavefrontPoint>();

            foreach (var trajectory in trajectories.GetTrajectories())
            {
                var wavefrontPoint = m_wavefrontPointFunc();
                wavefrontPoint.Set(trajectory.Identification.Id, 0);
                wavefrontPoints.Add(wavefrontPoint);
            }

            WavefrontPoints = wavefrontPoints.ToArray();
            Done = false;
        }

        public void Set(IEnumerable<IWavefrontPoint> wavefrontPoints, int timeStep)
        {
            WavefrontPoints = wavefrontPoints.Select(x => x.Clone()).ToArray();
            TimeStep = timeStep;
        }

        public ITrajectoryPoint3D[] GetTrajectoryPointsOnRibbon(int ribbonIndex, ITrajectoryCollection trajectories)
        {
            var trajectoryPoints = new ITrajectoryPoint3D[ITrajectoryRibbon.RibbonTrajectoryCount];
            int startIndex = ribbonIndex * (ITrajectoryRibbon.RibbonTrajectoryCount - 1);
            for (int i = 0; i < ITrajectoryRibbon.RibbonTrajectoryCount; ++i)
            {
                var wavefrontPoint = WavefrontPoints[startIndex + i];
                var trajectory = trajectories.GetTrajectory(wavefrontPoint.TrajectoryId);
                trajectoryPoints[i] = trajectory[wavefrontPoint.PointIndex];
            }
            return trajectoryPoints;
        }

        public IWavefront AdvanceStep(ITrajectoryCollection trajectories)
        {
            var wavefront = new Wavefront(m_wavefrontPointFunc, m_trajectoryPointFunc);
            wavefront.Set(WavefrontPoints, TimeStep + 1);

            foreach (var wavefrontPoint in wavefront.WavefrontPoints)
            {
                var trajectory = trajectories.GetTrajectory(wavefrontPoint.TrajectoryId);
                if (!trajectory.GetNextStep(wavefrontPoint.PointIndex, ETrajectoryDirection.Forward, out var nextPointIndex))
                {
                    return null;
                }

                wavefrontPoint.PointIndex = nextPointIndex;
            }

            return wavefront;
        }

        public void SetAtEnd(ITrajectoryCollection trajectories)
        {
            foreach (var point in WavefrontPoints)
            {
                var trajectory = trajectories.GetTrajectory(point.TrajectoryId);
                point.PointIndex = trajectory.Count - 1; // last point's index
            }
        }

        public int GetPointIndex(Guid trajectoryId)
        {
            return WavefrontPoints.FirstOrDefault(p => p.TrajectoryId == trajectoryId)?.PointIndex ?? 0;
        }

        public void Set(IWavefront wavefront)
        {
            IWavefrontPoint[] points = WavefrontPoints;

            foreach (var point in wavefront.WavefrontPoints)
            {
                var p = points.FirstOrDefault(x => x.TrajectoryId == point.TrajectoryId);
                if (p != null)
                {
                    p.PointIndex = point.PointIndex;
                }
            }
        }
    }
}
