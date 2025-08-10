// (c) 2023 Roland Boon

using System;
using System.Linq;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationWavefrontToTrajectory : Operation
    {
        private readonly IWavefrontToTrajectoryConverter m_transformer;

        public OperationWavefrontToTrajectory(IParameterCollection parameters,
            IWavefrontToTrajectoryConverter transformer) : base(parameters)
        {
            m_transformer = transformer;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"surface", container, out ITrajectorySurface3D surface) ||
                !Parameters.Get(@"wavefrontIndex", container, out int wavefrontIndex) ||
                !Parameters.GetString(@"trajectory", out var trajectoryName))
            {
                return false;
            }

            var trajectory = Parameters.GetIdentifiableOrCreate<ITrajectory3D>(trajectoryName, container);

            return WavefrontToTrajectory(surface, wavefrontIndex, trajectory);
        }

        private bool WavefrontToTrajectory(ITrajectorySurface3D surface, int wavefrontIndex, ITrajectory3D trajectory)
        {
            var wavefronts = surface.TrajectoryRibbonSurfaces.First().Wavefronts.ToList();
            int count = wavefronts.Count;

            if (wavefrontIndex < 0)
            {
                wavefrontIndex += count;
            }

            if (wavefrontIndex < 0)
            {
                return false;
            }

            // Leave the last trajectory as is.
            if (wavefrontIndex >= count)
            {
                return false;
            }

            var wavefront = wavefronts[wavefrontIndex];
            m_transformer.Convert(wavefront, surface, trajectory);
            return trajectory.Any();
        }
    }
}
