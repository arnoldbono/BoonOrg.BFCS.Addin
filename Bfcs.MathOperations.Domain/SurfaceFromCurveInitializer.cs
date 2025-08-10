// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class SurfaceFromCurveInitializer : ISurfaceFromCurveInitializer
    {
        private readonly Func<ITrajectoryRibbon> m_trajectoryRibbonFunc;
        private readonly Func<ITrajectoryRibbonSurface> m_trajectoryRibbonSurfaceFunc;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;

        public SurfaceFromCurveInitializer(Func<ITrajectoryRibbon> trajectoryRibbonFunc,
            Func<ITrajectoryRibbonSurface> trajectoryRibbonSurfaceFunc,
            Func<IBezierCurve> bezierCurveFunc)
        {
            m_trajectoryRibbonFunc = trajectoryRibbonFunc;
            m_trajectoryRibbonSurfaceFunc = trajectoryRibbonSurfaceFunc;
            m_bezierCurveFunc = bezierCurveFunc;
        }

        public bool Initialize(ITrajectorySurface3D surface,
            ITrajectory3D trajectory,
            IVectorFieldEvaluator vectorFieldEvaluator)
        {
            int count = trajectory.Count;
            if (count < 2 || surface == null)
            {
                return false;
            }

            var curve = m_bezierCurveFunc();

            var point1 = trajectory[0];

            var points = new List<IPoint>()
            {
                point1.Position
            };

            for (int i = 1; i < count; ++i)
            {
                var point0 = point1;
                point1 = trajectory[i];

                curve.SetPointsToControlPoints(point0.StepSize, point0, point1);

                points.Add(curve.ComputePoint(1.0 / 3.0));
                points.Add(curve.ComputePoint(1.0 / 2.0));
                points.Add(curve.ComputePoint(2.0 / 3.0));

                points.Add(point1.Position);
            }

            Initialize(surface, points, vectorFieldEvaluator, true);
            return true;
        }

        public void Initialize(ITrajectorySurface3D surface,
            IReadOnlyList<IPoint> polylinePoints,
            IVectorFieldEvaluator vectorFieldEvaluator,
            bool pointsOnRibbon)
        {
            if (polylinePoints == null)
            {
                throw new ArgumentNullException(nameof(polylinePoints));
            }

            surface.ClearAllTrajectories();

            int count = polylinePoints.Count;
            var ribbons = new List<ITrajectoryRibbon>();
            ITrajectoryRibbon prevRibbon = null;

            if (pointsOnRibbon)
            {
                var curve = m_bezierCurveFunc();
                count = (count - 1) / 4;
                for (int i = 0; i < count; ++i)
                {
                    int index = i * 4;
                    // Skip the accuracy line at index 2:
                    curve.SetPointsToControlPoints(polylinePoints[index],
                        polylinePoints[index + 1],
                        polylinePoints[index + 3],
                        polylinePoints[index + 4]);

                    var ribbon = m_trajectoryRibbonFunc();
                    ribbon.Set(curve, prevRibbon, vectorFieldEvaluator, surface);

                    ribbons.Add(ribbon);
                    prevRibbon = ribbon;
                }
            }
            else
            {
                for (int i = 1; i < count; ++i)
                {
                    var ribbon = m_trajectoryRibbonFunc();
                    ribbon.Set(polylinePoints[i - 1], polylinePoints[i], prevRibbon, vectorFieldEvaluator, surface);

                    ribbons.Add(ribbon);
                    prevRibbon = ribbon;
                }
            }

            var trajectoryRibbonSurface = m_trajectoryRibbonSurfaceFunc();
            trajectoryRibbonSurface.Set(ribbons, surface, 0);

            surface.Set(new List<ITrajectoryRibbonSurface> { trajectoryRibbonSurface });
        }
    }
}
