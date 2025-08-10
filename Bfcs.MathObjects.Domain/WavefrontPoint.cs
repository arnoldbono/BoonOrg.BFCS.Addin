// (C) 2016, 2017, 2018 Roland Boon

using System;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// The index of point on the wave front on a trajectory
    /// </summary>
    internal sealed class WavefrontPoint : IWavefrontPoint
    {
        public Guid TrajectoryId { get; private set; }

        public int PointIndex { get; set; }

        public WavefrontPoint() : this(Guid.Empty, 0)
        {
        }

        public WavefrontPoint(Guid trajectoryId, int pointIndex)
        {
            Set(trajectoryId, pointIndex);
        }

        public void Set(Guid trajectoryId, int pointIndex)
        {
            TrajectoryId = trajectoryId;
            PointIndex = pointIndex;
        }

        public void Set(IWavefrontPoint wavefrontPoint)
        {
            Set(wavefrontPoint.TrajectoryId, wavefrontPoint.PointIndex);
        }

        public IWavefrontPoint Clone()
        {
            return new WavefrontPoint(TrajectoryId, PointIndex);
        }
    }
}
