// (c) 2017 Roland Boon

using System;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ITrajectoryRibbon
    {
        public const int RibbonTrajectoryCount = 5;

        Guid[] TrajectoryIds { get; }

        bool Done { get; set; }

        void Set(ITrajectoryCollection trajectories);

        void Set(IPoint point1,
            IPoint point2,
            ITrajectoryRibbon adjacentRibbon,
            IVectorFieldEvaluator trajectoryPointTangetInitializer,
            ITrajectoryCollection trajectories);

        void Set(IBezierCurve curve,
            ITrajectoryRibbon adjacentRibbon,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectories);

        ITrajectory3D[] GetTrajectories();

        int FirstTimeStep {  get; }

        void SetCurveFromRibbonPoints(IBezierCurve curve, int[] pointIndices);

        void SetRibbonPointsFromCurve(IBezierCurve curve,
            int[] ribbonPointIndices,
            double offset,
            double factor,
            double length1,
            double length2,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectories,
            int firstTimeStep);

        void Subdivide(ITrajectoryRibbon ribbon1,
            ITrajectoryRibbon ribbon2,
            IBezierCurve curve,
            IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection trajectoryCollection,
            int firstTimeStep);
    }
}
