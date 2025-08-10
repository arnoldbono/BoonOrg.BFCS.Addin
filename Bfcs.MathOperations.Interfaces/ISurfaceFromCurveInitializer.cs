// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ISurfaceFromCurveInitializer
    {
        bool Initialize(ITrajectorySurface3D surface,
            ITrajectory3D trajectory,
            IVectorFieldEvaluator vectorFieldEvaluator);

        /// <summary>
        /// Create curves representing the line through the <paramref name="points"/>. 
        /// The control points for each curve are found by using two additional points
        /// between the two end points at 1/3 and 2/3.
        /// A point in the middle is used to test the accuracy.
        /// se five points (left, left-control, middle, right-control, and right)
        /// form a Ribbon.
        /// </summary>
        /// <param name="points">List of points to initialize the surface with.</param>
        /// <param name="vectorFieldEvaluator">The vector field for which to compute the trajectories.</param>
        /// <param name="pointsOnRibbon">When true, it indicates the points are part of a ribbon.</param>
        /// <remarks>
        /// The angle between a stream lines and a wave front determines whether a
        /// refinement is necessary.
        /// When no refinement is necessary, we need not store and compute the wave fronts.
        /// </remarks>
        public void Initialize(ITrajectorySurface3D surface,
            IReadOnlyList<IPoint> polylinePoints,
            IVectorFieldEvaluator vectorFieldEvaluator,
            bool pointsOnRibbon);
    }
}
