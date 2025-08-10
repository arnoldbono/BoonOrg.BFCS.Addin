// (c) 2016, 2017, 2018 Roland Boon

using System;
using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    public interface IWavefront
    {
        IWavefrontPoint[] WavefrontPoints { get; }

        int RibbonCount { get; }

        int TimeStep { get; }

        bool Done { get; set; }

        void Set(IEnumerable<IWavefrontPoint> wavefrontPoints, int timeStep);

        void SetAtEnd(ITrajectoryCollection trajectories);

        IWavefront AdvanceStep(ITrajectoryCollection trajectories);

        ITrajectoryPoint3D[] GetTrajectoryPointsOnRibbon(int ribbonIndex, ITrajectoryCollection trajectories);

        int GetPointIndex(Guid trajectoryId);

        void Set(IWavefront wavefront);
    }
}
