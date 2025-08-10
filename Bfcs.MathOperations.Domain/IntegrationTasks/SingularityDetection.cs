// (c) 2016, 2018, 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class SingularityDetection : ISingularityDetection
    {
        private double m_threshold2 = 1.0; // Squared

        public void Configure(double threshold)
        {
            m_threshold2 = threshold * threshold;
        }

        public void PostIntegrationStep(IIntegrationItem _, ITrajectory3D trajectory)
        {
            if (trajectory.Done)
            {
                return;
            }

            var point = trajectory.Last;
            if (point.Tangent.Length2 < m_threshold2)
            {
                trajectory.Properties |= ETrajectoryProperties.SingularityReached;
                point.SetMarker(Marker.SingularityReached, true);
            }
        }
    }
}

