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
    internal sealed class OperationPatchMeshSurfaceToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IPatchMeshSurfaceToTrimeshConverter m_transformer;
        private readonly IDocumentServer m_documentServer;

        public OperationPatchMeshSurfaceToTrimesh(IParameterCollection parameters,
            IPatchMeshSurfaceToTrimeshConverter transformer,
            IDocumentServer documentServer) : base(parameters)
        {
            m_transformer = transformer;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetIdentifiable(@"surface", container, out IPatchMeshSurface sourceSurface) ||
                !Parameters.GetString(@"target", out var targetName))
            {
                return false;
            }

            if (!Parameters.GetBool(@"periodic", out var periodic))
            {
                periodic = false;
            }

            if (!Parameters.GetInt(@"maxDepth", out var maxDepth) ||
                maxDepth < 1 ||
                maxDepth > 10)
            {
                maxDepth = 5;
            }

            if (!Parameters.GetValue(@"threshold", out double tresholdFraction) ||
                tresholdFraction <= 0.0 ||
                tresholdFraction > 1.0 )
            {
                tresholdFraction = 0.01;
            }

            var sourceName = sourceSurface.Identification.Name;
            bool targetNameEmpty = string.IsNullOrEmpty(targetName);
            bool replace = !targetNameEmpty && string.Compare(sourceName, targetName, true) == 0;
            if (replace)
            {
                targetName = sourceName;
            }
            else if (targetNameEmpty)
            {
                targetName = $@"{sourceName} - Trimesh";
            }

            var trimesh = m_transformer.Transform(sourceSurface, targetName, maxDepth, tresholdFraction, periodic);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
