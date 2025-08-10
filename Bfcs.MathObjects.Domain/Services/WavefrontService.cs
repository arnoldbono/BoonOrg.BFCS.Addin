// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using Bfcs.MathObjects.Services;

namespace Bfcs.MathObjects.Domain.Services
{
    internal sealed class WavefrontService : IWavefrontService
    {
        private readonly Func<IWavefront> m_wavefrontFunc;
        private readonly Func<IWavefrontPoint> m_wavefrontPointFunc;

        public WavefrontService(Func<IWavefront> wavefrontFunc,
            Func<IWavefrontPoint> wavefrontPointFunc)
        {
            m_wavefrontFunc = wavefrontFunc;
            m_wavefrontPointFunc = wavefrontPointFunc;
        }

        public IWavefrontPoint CreateWavefrontPoint(Guid trajectoryId, int pointIndex)
        {
            var wavefrontPoint = m_wavefrontPointFunc();
            wavefrontPoint.Set(trajectoryId, pointIndex);
            return wavefrontPoint;
        }

        public IWavefrontPoint CreateWavefrontPoint(ITrajectory3D trajectory, int pointIndex)
        {
            return CreateWavefrontPoint(trajectory.Identification.Id, pointIndex);
        }

        public IWavefront CreateWavefront(IEnumerable<IWavefrontPoint> wavefrontPoints, int timeStep)
        {
            var wavefront = m_wavefrontFunc();
            wavefront.Set(wavefrontPoints, timeStep);
            return wavefront;
        }
    }
}
