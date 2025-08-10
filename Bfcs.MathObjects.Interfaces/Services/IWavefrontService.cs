// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

namespace Bfcs.MathObjects.Services
{
    public interface IWavefrontService
    {
        IWavefrontPoint CreateWavefrontPoint(Guid trajectoryId, int index);

        IWavefrontPoint CreateWavefrontPoint(ITrajectory3D trajectory, int index);

        IWavefront CreateWavefront(IEnumerable<IWavefrontPoint> wavefrontPoints, int timeStep);
    }
}
