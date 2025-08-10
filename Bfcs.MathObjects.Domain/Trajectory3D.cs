// (c) 2016, 2017, 2018 Roland Boon

using System.Collections.Generic;
using System.Collections;

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// Trajectory3D is a collection of ITrajectoryPoint3D.
    /// </summary>
    internal sealed class Trajectory3D : MathObject, ITrajectory3D
    {
        private readonly List<ITrajectoryPoint3D> m_points = new List<ITrajectoryPoint3D>();

        public ETrajectoryProperties Properties { get; set; }

        public double StepSize { get; set; }

        public int FirstTimeStep { get; set; }

        public int LastTimeStep { get; set; }

        public bool Done =>
            (Properties & (ETrajectoryProperties.MaxIntegrationStepsReached |
                             ETrajectoryProperties.SingularityReached |
                             ETrajectoryProperties.OutsideDomain)) != 0;

        public double IntitialLength => (Count != 0) ? m_points[0].TrajectoryLength : 0.0;

        public double Length => (Count != 0) ? m_points[Count - 1].TrajectoryLength : 0.0;

        public bool StopIntegration => (Properties & ETrajectoryProperties.StopIntegration) != 0;

        public ITrajectoryPoint3D Last => Count != 0 ? m_points[Count - 1] : null;

        public Trajectory3D(IIdentity identity) : base(identity)
        {
            Properties = ETrajectoryProperties.None;
            StepSize = 1.0;
            LastTimeStep = -1;
        }

        public void Set(ETrajectoryProperties properties)
        {
            Properties = properties;
        }

        public bool GetNextPointWithMarker(int index, Marker marker, ETrajectoryDirection direction, out int nextIndex)
        {
            nextIndex = index;
            var count = Count;
            while (true)
            {
                if (direction == ETrajectoryDirection.Forward)
                {
                    ++index;
                    if (index == count)
                    {
                        return false; // not found
                    }
                }
                else
                {
                    if (index == 0)
                    {
                        return false; // not found
                    }
                    --index;
                }

                if (m_points[index].HasMarker(marker))
                {
                    nextIndex = index;
                    return true;
                }
            }
        }

        public bool GetNextStep(int index, ETrajectoryDirection direction, out int nextIndex)
        {
            return GetNextPointWithMarker(index, Marker.Step, direction, out nextIndex);
        }

        public double GetStepSize(int pointIndex1, int pointIndex2)
        {
            if (pointIndex1 == pointIndex2 || pointIndex1 > Count || pointIndex2 > Count || pointIndex1 < 0 || pointIndex2 < 0)
            {
                return 0.0;
            }

            double stepSize = 0.0;
            bool forwards = pointIndex1 < pointIndex2;
            int pointIndex = pointIndex1;

            if (forwards)
            {
                while (pointIndex < pointIndex2)
                {
                    stepSize += m_points[pointIndex++].StepSize;
                }
                return stepSize;
            }

            while (pointIndex > pointIndex2)
            {
                stepSize -= m_points[--pointIndex].StepSize;
            }
            return stepSize;
        }

        public void SetCurve(IBezierCurve curve, int pointIndex1, int pointIndex2)
        {
            double stepSize = GetStepSize(pointIndex1, pointIndex2);
            curve.SetPointsToControlPoints(stepSize, m_points[pointIndex1], m_points[pointIndex2]);
        }

         public ITrajectoryPoint3D this[int i]
        {
            get { return m_points[i]; }
            set { m_points[i] = value; }
        }

        public void Add(ITrajectoryPoint3D item)
        {
            m_points.Add(item);
        }

        public void Clear()
        {
            m_points.Clear();
        }

        public bool Contains(ITrajectoryPoint3D item)
        {
            return m_points.Contains(item);
        }

        public void CopyTo(ITrajectoryPoint3D[] array, int arrayIndex)
        {
            m_points.CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return m_points.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool Remove(ITrajectoryPoint3D item)
        {
            return m_points.Remove(item);
        }

        public void RemoveAt(int index)
        {
            m_points.RemoveAt(index);
        }

        public void Insert(int index, ITrajectoryPoint3D item)
        {
            m_points.Insert(index, item);
        }

        public int IndexOf(ITrajectoryPoint3D item)
        {
            return m_points.IndexOf(item);
        }

        public IEnumerator<ITrajectoryPoint3D> GetEnumerator()
        {
            return m_points.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public ITrajectoryPoint3D CreateAndInsert(int index, IPoint point, IVector tangent)
        {
            var trajectoryPoint = new TrajectoryPoint3D(point, tangent);
            Insert(index, trajectoryPoint);
            return trajectoryPoint;
        }

        public ITrajectoryPoint3D CreateAndAdd(IPoint point, IVector tangent)
        {
            var trajectoryPoint = new TrajectoryPoint3D(point, tangent);
            Add(trajectoryPoint);
            return trajectoryPoint;
        }

        public void FinalizeIntegration(int steps)
        {
            // There are other ways in which integration stops,
            // e.g. when the trajectory hits a clipping boundary.

            if (!Done && LastTimeStep >= steps)
            {
                Properties |= ETrajectoryProperties.MaxIntegrationStepsReached;
            }
        }

    }
}
