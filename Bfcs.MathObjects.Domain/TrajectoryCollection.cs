// (c) 1993, 2011, 2016, 2017, 2018 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal class TrajectoryCollection : MathObject, ITrajectoryCollection
    {
        private Dictionary<Guid, ITrajectory3D> m_trajectoryLookup = new Dictionary<Guid, ITrajectory3D>();

        public TrajectoryCollection(IIdentity identity) : base(identity)
        {
        }

        public void ClearAllTrajectories()
        {
            m_trajectoryLookup.Clear();
        }

        public ITrajectoryPoint3D GetTrajectoryPoint(Guid trajectoryId, int pointIndex)
        {
            ITrajectory3D trajectory = m_trajectoryLookup[trajectoryId];
            return trajectory[pointIndex];
        }

        public void AddTrajectory(ITrajectory3D trajectory)
        {
            m_trajectoryLookup.Add(trajectory.Identification.Id, trajectory);
        }

        public ITrajectory3D GetTrajectory(Guid trajectoryId)
        {
            return m_trajectoryLookup[trajectoryId];
        }

        public ICollection<ITrajectory3D> GetTrajectories()
        {
            return m_trajectoryLookup.Values;
        }
    }
}
