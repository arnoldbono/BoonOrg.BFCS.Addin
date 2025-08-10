// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationTrajectoryToPatchMeshSurface : Operation
    {
        private readonly ITrajectoryToPatchMeshSurfaceConverter m_converter;

        public OperationTrajectoryToPatchMeshSurface(IParameterCollection parameters,
            ITrajectoryToPatchMeshSurfaceConverter converter) : base(parameters)
        {
            m_converter = converter;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            // Mandatory parameters
            if (!Parameters.Get(@"radius", container, out double cylinderRadius) || 
                !Parameters.GetIdentifiable(@"trajectory", container, out ITrajectory3D trajectory))
            {
                return false;
            }

            var surface = Parameters.GetIdentifiableOrCreate<IPatchMeshSurface>(@"surface", container);
            if (surface == null || surface.Count != 0)
            {
                return false;
            }

            m_converter.TrajectoryToTubularPatchMeshSurface(trajectory, cylinderRadius, surface);
            return surface.Count != 0;
        }
    }
}
