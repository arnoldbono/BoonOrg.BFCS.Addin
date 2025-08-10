// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationSphereToPatchMeshSurface : Operation
    {
        private readonly ISphereToPatchMeshSurfaceConverter m_converter;

        public OperationSphereToPatchMeshSurface(IParameterCollection parameters,
            ISphereToPatchMeshSurfaceConverter converter) : base(parameters)
        {
            m_converter = converter;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            // Mandatory parameters
            if (!Parameters.GetIdentifiable(@"sphere", container, out ISphere3D sphere))
            {
                return false;
            }

            var surface = Parameters.GetIdentifiableOrCreate<IPatchMeshSurface>(@"surface", container);
            if (surface == null || surface.Count != 0)
            {
                return false;
            }

            m_converter.Convert(sphere, surface);
            return surface.Count != 0;
        }
    }
}
