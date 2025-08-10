// (c) 2016, 2018, 2023 Roland Boon

using System;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class FindIsolines : IFindIsolines
    {
        private readonly Func<IBezierCurve> m_bezierCurveFunc;

        private double m_length = 1.0;

        public FindIsolines(Func<IBezierCurve> bezierCurveFunc)
        {
            m_bezierCurveFunc = bezierCurveFunc;
        }

        public void Configure(double length)
        {
            m_length = length;
        }

        public void PostIntegrationStep(IIntegrationItem _, ITrajectory3D trajectory)
        {
            // ROBOCOP Since I removed wavefronts, this implementation is broken.

            // Starting from the end of the trajectories on the wave fronts, find the point with the last
            // length mark. From that point onwards, mark points after each length step.

            // All the points on the ends of the trajectories on a wave front have the same integration step.
            if (trajectory.Done)
            {
                return;
            }

            var trajectoryPoint = trajectory.Last;
            var pointIndex = trajectory.Count;

            while (pointIndex != 0)
            {
                --pointIndex;
                trajectoryPoint = trajectory[pointIndex];
                if (trajectoryPoint.HasMarker(Marker.Isoline))
                {
                    break;
                }
            }

            if (trajectoryPoint == null) // ROBOCOP: Is this a possibility?
            {
                pointIndex = 0;
            }

            SetIsolineMarkers(trajectory, pointIndex, m_length);
        }

        /// <summary>
        /// Create points whose length is a multiple of the isoline length.
        /// </summary>
        /// <param name="pointIndex"></param>
        /// <param name="isolineLength"></param>
        private void SetIsolineMarkers(ITrajectory3D trajectory, int pointIndex, double isolineLength)
        {
            int count = trajectory.Count;
            ITrajectoryPoint3D trajectoryPoint = trajectory[pointIndex];

            double trajectoryLength = trajectoryPoint.TrajectoryLength;
            while (trajectoryLength > isolineLength)
            {
                trajectoryLength -= isolineLength;
            }

            var bezierCurve = m_bezierCurveFunc();

            while (true)
            {
                ++pointIndex;
                if (pointIndex >= count)
                {
                    break;
                }
                trajectoryPoint = trajectory[pointIndex];
                trajectoryLength = trajectoryPoint.TrajectoryLength;
                if (trajectoryLength < isolineLength)
                {
                    continue;
                }
                double stepLength = trajectoryPoint.StepLength;
                while (trajectoryLength > isolineLength)
                {
                    double l1 = trajectoryPoint.TrajectoryLength - stepLength;
                    double l2 = isolineLength - l1;
                    double t = l2 / stepLength;

                    double stepSize = trajectoryPoint.StepSize;

                    bezierCurve.SetPointsToControlPoints(stepSize, trajectoryPoint, trajectory[pointIndex + 1]);

                    trajectoryPoint.StepSize = t * stepSize;

                    var pointNew = trajectory.CreateAndInsert(pointIndex, 
                        bezierCurve.ComputePoint(t),
                        bezierCurve.ComputeDerivative(t));
                    pointNew.StepSize = (1.0 - t) * stepSize;
                    pointNew.SetMarker(Marker.Isoline, true);
                    pointNew.TrajectoryLength = trajectoryLength; // ROBOCOP Is this correct?

                    stepLength -= l2;
                    trajectoryLength -= isolineLength;

                    ++pointIndex;
                    ++count;
                }
            }
        }
    }
}
