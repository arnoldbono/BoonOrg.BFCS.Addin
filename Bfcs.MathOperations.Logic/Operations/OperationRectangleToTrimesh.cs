// (c) 2023 Roland Boon

using System;

using BoonOrg.Commands;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationRectangleToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IRectangleToTrimeshConverter m_transformer;
        private readonly IDocumentServer m_documentServer;

        public OperationRectangleToTrimesh(IParameterCollection parameters,
            IRectangleToTrimeshConverter transformer,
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
            if (!Parameters.GetIdentifiable(@"surface", container, out IRectangle3D sourceSurface) ||
                !Parameters.GetString(@"target", out var targetName))
            {
                return false;
            }

            if (!Parameters.GetValue(@"points", out int points))
            {
                points = 0;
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

            var trimesh = (points <= 2) ?
                m_transformer.Transform(sourceSurface, targetName) :
                m_transformer.Transform(sourceSurface, points, targetName);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddGeometry(trimesh);

            return true;
        }
    }
}
