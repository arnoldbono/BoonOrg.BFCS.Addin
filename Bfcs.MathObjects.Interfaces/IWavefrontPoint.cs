// (c) 2016, 2017 Roland Boon

using System;

namespace Bfcs.MathObjects
{
    public interface IWavefrontPoint
    {
        // Identifier in a list of trajectory
        Guid TrajectoryId { get; }

        // Index on the trajectory
        int PointIndex { get; set; }

        void Set(Guid trajectoryId, int pointIndex);

        void Set(IWavefrontPoint wavefrontPoint);

        IWavefrontPoint Clone();
    }
}
