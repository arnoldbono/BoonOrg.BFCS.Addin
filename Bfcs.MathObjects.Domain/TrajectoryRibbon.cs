// (c) 2016, 2017, 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// A TrajectoryRibbon is a set of five adjacent trajectories. When placed on a BezierCurve,
    /// these points are at t = 0, 1/3, 1/2, 2/3, and 1.
    /// </summary>
    internal sealed class TrajectoryRibbon : ITrajectoryRibbon
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly IIntegrator m_integrator;

        private ITrajectoryCollection m_trajectories;

        private readonly double[] cTime = new double[ITrajectoryRibbon.RibbonTrajectoryCount] { 0.0, 1.0 / 3.0, 0.5, 2.0 / 3.0, 1.0 };

        private readonly Marker[] cMarkers = new Marker[ITrajectoryRibbon.RibbonTrajectoryCount]
        {
            Marker.GuideLine,
            Marker.ControlLine,
            Marker.AccuracyLine,
            Marker.ControlLine,
            Marker.GuideLine
        };

        public Guid[] TrajectoryIds { get; private set; }

        public bool Done { get; set; }

        public TrajectoryRibbon(IIntegrator integrator, IVectorLogic vectorLogic)
        {
            m_integrator = integrator;
            m_vectorLogic = vectorLogic;

            Done = false;
            TrajectoryIds = new Guid[ITrajectoryRibbon.RibbonTrajectoryCount] { Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty };
        }

        public void Set(ITrajectoryCollection trajectories)
        {
            m_trajectories = trajectories;
        }

        // ROBOCOP: Instead of point1 and point2, use an IPointInterpolator
        public void Set(IPoint point1,
            IPoint point2,
            ITrajectoryRibbon adjacentRibbon,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectories)
        {
            var count = ITrajectoryRibbon.RibbonTrajectoryCount;

            Set(trajectories);

            ITrajectory3D trajectory;
            if (adjacentRibbon == null)
            {
                trajectory = m_integrator.StartIntegration(point1, vectorFieldEvaluator);
                m_trajectories.AddTrajectory(trajectory);
                trajectory[0].SetMarker(cMarkers[0], true);
            }
            else
            {
                trajectory = m_trajectories.GetTrajectory(adjacentRibbon.TrajectoryIds[count - 1]);
            }

            TrajectoryIds[0] = trajectory.Identification.Id;

            var direction = m_vectorLogic.Subtract(point2, point1);

            for (int i = 1; i < count; ++i)
            {
                var point = point1.Clone();

                m_vectorLogic.Translate(point, direction, cTime[i]);

                trajectory = m_integrator.StartIntegration(point, vectorFieldEvaluator);
                trajectories.AddTrajectory(trajectory);

                TrajectoryIds[i] = trajectory.Identification.Id;
                trajectory[0].SetMarker(cMarkers[i], true);
            }
        }

        public void Set(IBezierCurve curve,
            ITrajectoryRibbon adjacentRibbon,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectories)
        {
            var count = ITrajectoryRibbon.RibbonTrajectoryCount;

            Set(trajectories);

            ITrajectory3D trajectory;
            if (adjacentRibbon == null)
            {
                trajectory = m_integrator.StartIntegration(curve.ComputePoint(cTime[0]), vectorFieldEvaluator);
                m_trajectories.AddTrajectory(trajectory);
                trajectory[0].SetMarker(cMarkers[0], true);
            }
            else
            {
                trajectory = m_trajectories.GetTrajectory(adjacentRibbon.TrajectoryIds[count - 1]);
            }

            TrajectoryIds[0] = trajectory.Identification.Id;

            for (int i = 1; i < count; ++i)
            {
                trajectory = m_integrator.StartIntegration(curve.ComputePoint(cTime[i]), vectorFieldEvaluator);
                trajectories.AddTrajectory(trajectory);

                TrajectoryIds[i] = trajectory.Identification.Id;
                trajectory[0].SetMarker(cMarkers[i], true);
            }
        }

        public ITrajectory3D[] GetTrajectories()
        {
            var retval = new ITrajectory3D[ITrajectoryRibbon.RibbonTrajectoryCount];

            for (int i = 0; i < ITrajectoryRibbon.RibbonTrajectoryCount; ++i)
            {
                retval[i] = m_trajectories.GetTrajectory(TrajectoryIds[i]);
            }

            return retval;
        }

        public int FirstTimeStep
        {
            get
            {
                var trajectories = GetTrajectories();

                var firstTimeStep = int.MinValue;
                foreach (var trajectory in trajectories)
                {
                    firstTimeStep = Math.Max(firstTimeStep, trajectory.FirstTimeStep);
                }

                return firstTimeStep;
            }
        }


        public void SetCurveFromRibbonPoints(IBezierCurve curve, int[] ribbonPointIndices)
        {
            var trajectories = GetTrajectories();

            curve.SetPointsToControlPoints(
                trajectories[0][ribbonPointIndices[0]].Position,
                trajectories[1][ribbonPointIndices[1]].Position,
                trajectories[3][ribbonPointIndices[3]].Position,
                trajectories[4][ribbonPointIndices[4]].Position);
        }

        public void SetRibbonPointsFromCurve(IBezierCurve curve,
            int[] ribbonPointIndices,
            double offset,
            double factor,
            double length1,
            double length2,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectories,
            int timeStep)
        {
            foreach (int i in ribbonPointIndices)
            {
                var t = offset + cTime[i] / factor;

                var point = curve.ComputePoint(t);
                var length = (1.0 - t) * length1 + t * length2;

                var trajectory = m_integrator.StartIntegration(point, vectorFieldEvaluator);
                trajectory[0].TrajectoryLength = length;
                trajectory[0].SetMarker(cMarkers[i], true);
                trajectory.FirstTimeStep = timeStep;

                trajectories.AddTrajectory(trajectory);

                TrajectoryIds[i] = trajectory.Identification.Id;
            }

            Set(trajectories);
        }

        public void Subdivide(ITrajectoryRibbon ribbon1,
            ITrajectoryRibbon ribbon2,
            IBezierCurve curve,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectoryCollection,
            int timeStep)
        {
            ITrajectory3D[] trajectories = GetTrajectories();
                
            ribbon1.TrajectoryIds[0] = trajectories[0].Identification.Id;
            ribbon1.TrajectoryIds[3] = trajectories[1].Identification.Id;
            ribbon1.TrajectoryIds[4] = trajectories[2].Identification.Id;

            ribbon1.SetRibbonPointsFromCurve(curve, new int[] { 1, 2 },
                0.0, 2.0,
                trajectories[0].Length,
                trajectories[4].Length,
                vectorFieldEvaluator,
                trajectoryCollection,
                timeStep);

            ribbon2.TrajectoryIds[0] = trajectories[2].Identification.Id;
            ribbon2.TrajectoryIds[1] = trajectories[3].Identification.Id;
            ribbon2.TrajectoryIds[4] = trajectories[4].Identification.Id;

            ribbon2.SetRibbonPointsFromCurve(curve, new int[] { 2, 3 },
                0.5, 2.0,
                trajectories[0].Length,
                trajectories[4].Length,
                vectorFieldEvaluator,
                trajectoryCollection,
                timeStep);
        }
    }
}
