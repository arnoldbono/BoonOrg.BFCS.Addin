// (c) 2017, 2018, 2023 Roland Boon

using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    public interface ITrajectoryRibbonSurface
    {
        ITrajectoryRibbon[] Ribbons { get; }

        IEnumerable<IWavefront> Wavefronts { get; }

        IWavefront FirstWavefront { get; }

        IWavefront LastWavefront { get; }

        bool Done { get; }

        IWavefront Set(IEnumerable<ITrajectoryRibbon> ribbons, ITrajectoryCollection trajectories, int timeStep);

        void Set(IEnumerable<IWavefront> wavefronts);

        ITrajectory3D[] GetTrajectories(int ribbon);

        /// <summary>
        /// Check if all trajectories on the ribbon reached end of integration and update done status. 
        /// </summary>
        void AdvanceWavefront();

        /// <summary>
        /// By subdividing ribbons, the accuracy line fits the surface, resulting in a good enough surface representation. 
        /// </summary>
        /// <returns>The refined surface, or null if no refinement is needed or possible.</returns>
        ITrajectoryRibbonSurface RefineRibbons(IVectorFieldEvaluator vectorFieldEvaluator,
            ITrajectoryCollection surfaceTrajectories,
            double accuracy);

        IBezierCurve GetRibbonPointsAsCurve(ITrajectoryRibbon ribbon, int[] ribbonPointIndices);
    }
}
