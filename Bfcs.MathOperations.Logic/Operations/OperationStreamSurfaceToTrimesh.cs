// (c) 2023 Roland Boon

using System;

using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Commands;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationStreamSurfaceToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IStreamSurfaceToTrimeshConverter m_converter;
        private readonly IDocumentServer m_documentServer;

        public OperationStreamSurfaceToTrimesh(IParameterCollection parameters,
            IStreamSurfaceToTrimeshConverter converter,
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
            if (!Parameters.GetIdentifiable(@"surface", container, out ITrajectorySurface3D surfaceName) ||
                !Parameters.GetString(@"trimesh", out var trimeshName))
            {
                return false;
            }

            // Optional parameters
            if (!Parameters.GetInt(@"pointsOnCurve", out var pointsOnCurve) || pointsOnCurve < 4)
            {
                pointsOnCurve = 4;
            }

            if (!Parameters.GetString(@"material", out var materialName) || string.IsNullOrEmpty(materialName))
            {
                materialName = @"gold";
            }

            if (!Parameters.GetBool(@"reverseOrientation", out var reverseOrientation))
            {
                reverseOrientation = false;
            }

            var trimesh = m_converter.SurfaceToTrimesh(surfaceName, trimeshName, pointsOnCurve, reverseOrientation);
            if (trimesh == null)
            {
                return false;
            }

            trimesh.Material = materialName;

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
