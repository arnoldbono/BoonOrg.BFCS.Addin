// (c) 2016, 2017 Roland Boon

using System;
using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    public interface ITrajectoryCollection : IMathObject
    {
        void ClearAllTrajectories();

        ITrajectoryPoint3D GetTrajectoryPoint(Guid trajectoryId, int pointIndex);

        void AddTrajectory(ITrajectory3D trajectory);

        ITrajectory3D GetTrajectory(Guid trajectoryId);

        ICollection<ITrajectory3D> GetTrajectories();
    }
}
