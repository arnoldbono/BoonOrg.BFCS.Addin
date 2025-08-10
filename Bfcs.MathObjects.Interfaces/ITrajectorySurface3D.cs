// (c) 2017, 2023 Roland Boon

using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    public interface ITrajectorySurface3D : ITrajectoryCollection
    {
        IEnumerable<ITrajectoryRibbonSurface> TrajectoryRibbonSurfaces { get; }

        IEnumerable<IWavefront> Wavefronts { get; }

        void Set(IEnumerable<ITrajectoryRibbonSurface> trajectoryRibbonSurfaces);

        /// <summary>
        /// Check all trajectories on each ribbon on each surface patch.
        /// </summary>
        void AdvanceWavefronts();

        void Refine(IVectorFieldEvaluator vectorFieldEvaluator,
            double accuracy);

        void Add(ITrajectoryRibbonSurface trajectoryRibbonSurface);
    }
}
