// (c) 2023 Roland Boon

using System;
using System.Linq;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class WavefrontToTrajectoryConverter : IWavefrontToTrajectoryConverter
    {
        private readonly Func<ITrajectory3D> m_trajectoryFunc;
        private readonly Func<IBezierCurve> m_curveFunc;

        public WavefrontToTrajectoryConverter(Func<ITrajectory3D> trajectoryFunc,
            Func<IBezierCurve> curveFunc)
        {
            m_trajectoryFunc = trajectoryFunc;
            m_curveFunc = curveFunc;
        }

        public bool Convert(IWavefront wavefront, ITrajectoryCollection surface, out ITrajectory3D trajectory)
        {
            trajectory = m_trajectoryFunc();
            Convert(wavefront, surface, trajectory);
            return trajectory.Any();
        }

        public void Convert(IWavefront wavefront, ITrajectoryCollection surface, ITrajectory3D trajectory)
        {
            var curve = m_curveFunc();
            WavefrontToTrajectory(wavefront, curve, surface, trajectory);
        }

        private void WavefrontToTrajectory(IWavefront wavefront, IBezierCurve curve, ITrajectoryCollection surface, ITrajectory3D trajectory)
        {
            trajectory.Clear();
            trajectory.StepSize = 1.0;

            int ribbonCount = (wavefront.WavefrontPoints.Length - 1) / 4;
            for (int ribbonIndex = 0; ribbonIndex < ribbonCount; ++ribbonIndex)
            {
                var trajectoryPoints = wavefront.GetTrajectoryPointsOnRibbon(ribbonIndex, surface);

                curve.SetPointsToControlPoints(
                    trajectoryPoints[0].Position,
                    trajectoryPoints[1].Position,
                    trajectoryPoints[3].Position,
                    trajectoryPoints[4].Position);
                double length = curve.ComputeLength();

                if (ribbonIndex == 0)
                {
                    var t0 = curve.ComputeDerivative(0.0);
                    t0.Normalize();
                    var point0 = trajectory.CreateAndAdd(curve.GetControlPoint(0).Clone(), t0);
                    point0.StepSize = length;
                    point0.SetMarker(Marker.Step, true);
                }

                var t1 = curve.ComputeDerivative(1.0);
                t1.Normalize();
                var point1 = trajectory.CreateAndAdd(curve.GetControlPoint(3).Clone(), t1);
                point1.SetMarker(Marker.Step, true);
                point1.StepSize = length;
                point1.StepLength = length;
            }
        }
    }
}
