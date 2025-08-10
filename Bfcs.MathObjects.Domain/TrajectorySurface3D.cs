// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Linq;

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class TrajectorySurface3D : TrajectoryCollection, ITrajectorySurface3D
    {
        private readonly List<ITrajectoryRibbonSurface> m_trajectoryRibbonSurfaces = new();

        public IEnumerable<ITrajectoryRibbonSurface> TrajectoryRibbonSurfaces => m_trajectoryRibbonSurfaces;

        public IEnumerable<IWavefront> Wavefronts
        {
            get
            {
                List<IWavefront> wavefronts = new();
                
                foreach (var trajectoryRibbonSurface in m_trajectoryRibbonSurfaces)
                {
                    wavefronts.AddRange(trajectoryRibbonSurface.Wavefronts);
                }

                return wavefronts;
            }
        }

        public TrajectorySurface3D(IIdentity identity) : base(identity)
        {
        }

        public void Set(IEnumerable<ITrajectoryRibbonSurface> trajectoryRibbonSurfaces)
        {
            m_trajectoryRibbonSurfaces.Clear();
            m_trajectoryRibbonSurfaces.AddRange(trajectoryRibbonSurfaces);
        }

        public void AdvanceWavefronts()
        {
            foreach (var trajectoryRibbonSurface in m_trajectoryRibbonSurfaces.Where(s => !s.Done))
            {
                trajectoryRibbonSurface.AdvanceWavefront();
            }
        }

        public void Refine(IVectorFieldEvaluator vectorFieldEvaluator, double accuracy)
        {
            var refinedSurfaces = new List<ITrajectoryRibbonSurface>();

            foreach (var trajectoryRibbonSurface in m_trajectoryRibbonSurfaces.Where(s => !s.Done))
            {
                var refinedTrajectoryRibbonSurface = trajectoryRibbonSurface.RefineRibbons(vectorFieldEvaluator, this, accuracy);
                if (refinedTrajectoryRibbonSurface != null)
                {
                    refinedSurfaces.Add(refinedTrajectoryRibbonSurface);
                }
            }

            m_trajectoryRibbonSurfaces.AddRange(refinedSurfaces);
        }

        public void Add(ITrajectoryRibbonSurface trajectoryRibbonSurface)
        {
            m_trajectoryRibbonSurfaces.Add(trajectoryRibbonSurface);
        }
    }
}