// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;
using Bfcs.MathObjects.Services;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// This surface consists of a number of adjacent TrajectoryRibbons. 
    /// Each ribbon references five trajectories.
    /// Neighbouring ribbons (usually) share one trajectory.
    /// Wavefronts are isolines of equal integration steps on the trajectory.
    /// </summary>
    public class TrajectoryRibbonSurface : ITrajectoryRibbonSurface
    {
        private readonly List<IWavefront> m_wavefronts = new();
        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly Func<IPoint> m_pointFunc;
        private readonly Func<ITrajectoryRibbon> m_trajectoryRibbonFunc;
        private readonly Func<ITrajectoryRibbonSurface> m_trajectoryRibbonSurfaceFunc;
        private readonly IWavefrontService m_wavefrontService;
        private ITrajectoryCollection m_trajectories;

        public ITrajectoryRibbon[] Ribbons { get; private set; }

        public IEnumerable<IWavefront> Wavefronts => m_wavefronts;

        public IWavefront FirstWavefront => m_wavefronts.FirstOrDefault();

        public IWavefront LastWavefront => m_wavefronts.LastOrDefault();

        public bool Done => LastWavefront?.Done ?? false;

        public TrajectoryRibbonSurface(IVectorLogic vectorLogic,
            Func<IBezierCurve> bezierCurveFunc,
            Func<IPoint> pointFunc,
            Func<ITrajectoryRibbon> trajectoryRibbonFunc,
            Func<ITrajectoryRibbonSurface> trajectoryRibbonSurfaceFunc,
            IWavefrontService wavefrontService)
        {
            m_vectorLogic = vectorLogic;
            m_bezierCurveFunc = bezierCurveFunc;
            m_pointFunc = pointFunc;
            m_trajectoryRibbonFunc = trajectoryRibbonFunc;
            m_trajectoryRibbonSurfaceFunc = trajectoryRibbonSurfaceFunc;
            m_wavefrontService = wavefrontService;
        }

        public IWavefront Set(IEnumerable<ITrajectoryRibbon> ribbons, ITrajectoryCollection trajectories, int timeStep)
        {
            Ribbons = ribbons.ToArray();
            m_trajectories = trajectories;
            m_wavefronts.Clear();
            if (timeStep < 0)
            {
                return null;
            }

            var wavefront = RibbonsToWavefront(timeStep);
            m_wavefronts.Add(wavefront);
            return wavefront;
        }

        public void Set(IEnumerable<IWavefront> wavefronts)
        {
            m_wavefronts.Clear();
            m_wavefronts.AddRange(wavefronts);
        }

        public ITrajectory3D[] GetTrajectories(int ribbonIndex)
        {
            var ribbon = Ribbons[ribbonIndex];
            return ribbon.GetTrajectories();
        }

        private IWavefront RibbonsToWavefront(int timeStep)
        {
            int wavefrontPointCount = Ribbons.Length * (ITrajectoryRibbon.RibbonTrajectoryCount - 1) + 1;
            var points = new WavefrontPoint[wavefrontPointCount];
            int ribbonIndex = 0;
            int trajectoryIndex = 0;

            for (int i = 0; i < wavefrontPointCount; ++i)
            {
                var trajectoryId = Ribbons[ribbonIndex].TrajectoryIds[trajectoryIndex];
                var trajectory = m_trajectories.GetTrajectory(trajectoryId);

                var trajectoryTimeStep = trajectory.FirstTimeStep;
                var trajectoryPointIndex = 0;
                while (trajectoryTimeStep < timeStep)
                {
                    if (trajectory[++trajectoryPointIndex].HasMarker(Marker.Step))
                    {
                        ++trajectoryTimeStep;
                    }
                }

                points[i] = new WavefrontPoint(trajectoryId, trajectoryPointIndex);

                ++trajectoryIndex;
                if (trajectoryIndex == ITrajectoryRibbon.RibbonTrajectoryCount)
                {
                    ++ribbonIndex;
                    trajectoryIndex = 1; // adjacent ribbons share one trajectory.
                }
            }

            return m_wavefrontService.CreateWavefront(points, timeStep);
        }

        public void AdvanceWavefront()
        {
            foreach (ITrajectoryRibbon ribbon in Ribbons.Where(r => !r.Done))
            {
                // Are all trajectories on the ribbon done?
                bool done = true;

                for (int k = 0; k < ITrajectoryRibbon.RibbonTrajectoryCount; ++k)
                {
                    var trajectory = m_trajectories.GetTrajectory(ribbon.TrajectoryIds[k]);
                    if (trajectory.Done)
                    {
                        trajectory.Properties |= ETrajectoryProperties.StopIntegration;
                    }
                    else
                    {
                        done = false;
                    }
                }

                ribbon.Done = done;
            }

            var wavefront = m_wavefronts.Last();
            Debug.Assert(wavefront != null);

            while (true)
            {
                var nextWavefront = wavefront.AdvanceStep(m_trajectories);
                if (nextWavefront == null)
                {
                    break;
                }

                m_wavefronts.Add(nextWavefront);
                wavefront = nextWavefront;
            }

            wavefront.Done = Ribbons.All(r => r.Done);
        }

        public ITrajectoryRibbonSurface RefineRibbons(IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection surfaceTrajectories,
            double accuracy)
        {
            var crossCurve = m_bezierCurveFunc();
            var accuracyPoint = m_pointFunc();
            var ribbonsToRefine = new Queue<int>();

            // Traverse wavefronts until a refinement is necessary
            foreach (var wavefront in Wavefronts)
            {
                if (wavefront.Done)
                {
                    break;
                }

                // Advanced to a new wavefront. Lets see if it is accurate enough.
                int ribbonLength = Ribbons.Length;

                for (int ribbonIndex = 0; ribbonIndex < ribbonLength; ++ribbonIndex)
                {
                    var trajectoryPoints = wavefront.GetTrajectoryPointsOnRibbon(ribbonIndex, surfaceTrajectories);

                    double gap = ComputeRepresentationAccuracy(crossCurve, accuracyPoint, trajectoryPoints);
                    if (gap > accuracy)
                    {
                        ribbonsToRefine.Enqueue(ribbonIndex);
                    }
                }

                if (!ribbonsToRefine.Any())
                {
                    continue;
                }

                // Since the new wavefront is not accurate enough representation, we need to divide up the one before it.
                var ribbons = new List<ITrajectoryRibbon>();
                int ribbonToRefine = ribbonsToRefine.Dequeue();
                for (int ribbonIndex = 0; ribbonIndex < ribbonLength; ++ribbonIndex)
                {
                    var ribbon = Ribbons[ribbonIndex];

                    if (ribbonIndex == ribbonToRefine)
                    {
                        var trajectoryPoints = wavefront.GetTrajectoryPointsOnRibbon(ribbonIndex, surfaceTrajectories);

                        RibbonToCurve(crossCurve, trajectoryPoints);

                        var ribbon1 = m_trajectoryRibbonFunc();
                        var ribbon2 = m_trajectoryRibbonFunc();

                        ribbon.Subdivide(ribbon1,
                            ribbon2,
                            crossCurve,
                            vectorFieldEvaluator,
                            surfaceTrajectories,
                            wavefront.TimeStep);

                        if (ribbonsToRefine.Any())
                        {
                            ribbonToRefine = ribbonsToRefine.Dequeue();
                        }

                        ribbons.Add(ribbon1);
                        ribbons.Add(ribbon2);
                    }
                    else
                    {
                        ribbons.Add(ribbon);
                    }
                }

                var trajectoryRibbonSurface = m_trajectoryRibbonSurfaceFunc();
                trajectoryRibbonSurface.Set(ribbons, surfaceTrajectories, wavefront.TimeStep);
                wavefront.Done = true; // remainder of wavefronts are ignored
                return trajectoryRibbonSurface;
            }

            return null;
        }

        private double ComputeRepresentationAccuracy(IBezierCurve crossCurve,
            IPoint accuracyPoint,
            ITrajectoryPoint3D[] trajectoryPoints)
        {
            RibbonToCurve(crossCurve, trajectoryPoints);

            crossCurve.ComputePoint(0.5, accuracyPoint);
            return m_vectorLogic.ComputeLength(trajectoryPoints[2].Position, accuracyPoint);
        }

        private void RibbonToCurve(IBezierCurve crossCurve, ITrajectoryPoint3D[] trajectoryPoints)
        {
            crossCurve.SetPointsToControlPoints(trajectoryPoints[0].Position, trajectoryPoints[1].Position, trajectoryPoints[3].Position, trajectoryPoints[4].Position);
        }

        public IBezierCurve GetRibbonPointsAsCurve(ITrajectoryRibbon ribbon, int[] ribbonPointIndices)
        {
            var curve = m_bezierCurveFunc();
            ribbon.SetCurveFromRibbonPoints(curve, ribbonPointIndices);
            return curve;
        }
   }
}
