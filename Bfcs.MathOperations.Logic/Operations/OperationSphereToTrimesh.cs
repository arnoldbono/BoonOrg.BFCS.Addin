// (c) 2023 Roland Boon

using System;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationSphereToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly ISphereToTrimeshConverter m_converter;
        private readonly IDocumentServer m_documentServer;

        public OperationSphereToTrimesh(IParameterCollection parameters,
            ISphereToTrimeshConverter converter,
            IDocumentServer documentServer) : base(parameters)
        {
            m_converter = converter;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetIdentifiable(@"sphere", container, out ISphere3D sphere) ||
                !Parameters.GetString(@"name", out var name))
            {
                return false;
            }

            if (!Parameters.GetInt(@"depth", out var depth) || depth < 1)
            {
                depth = 1;
            }

            var trimesh = m_converter.Convert(sphere, name, depth);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
