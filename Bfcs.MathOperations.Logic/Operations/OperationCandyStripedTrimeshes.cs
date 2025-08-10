// (c) 2023 Roland Boon

using System;
using System.Linq;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationCandyStripedTrimeshes : Operation, IExecuteWithCommandExecuter
    {
        private readonly IStreamSurfaceToTrimeshConverter m_streamSurfaceToTrimeshConverter;
        private readonly IDocumentServer m_documentServer;

        public OperationCandyStripedTrimeshes(IParameterCollection parameters,
            IStreamSurfaceToTrimeshConverter streamSurfaceToTrimeshConverter,
            IDocumentServer documentServer) : base(parameters)
        {
            m_streamSurfaceToTrimeshConverter = streamSurfaceToTrimeshConverter;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            // Mandatory parameters
            if (!Parameters.GetIdentifiable(@"surface", container, out ITrajectorySurface3D surface) ||
                !Parameters.Get(@"materials", container, out string[] materialNames) ||
                materialNames.Any(x => string.IsNullOrEmpty(x)) ||
                !Parameters.GetString(@"trimesh", out var name))
            {
                return false;
            }

            // Optional parameters
            if (!Parameters.GetInt(@"stride", out var stride) || stride <= 0)
            {
                stride = 1;
            }

            if (!Parameters.GetInt(@"pointsOnCurve", out var pointsOnCurve) || pointsOnCurve < 4)
            {
                pointsOnCurve = 4;
            }

            if (!Parameters.GetBool(@"reverseOrientation", out var reverseOrientation))
            {
                reverseOrientation = false;
            }

            var trimeshes = m_streamSurfaceToTrimeshConverter.SurfaceToTrimeshes(surface, name, materialNames, stride, pointsOnCurve, reverseOrientation);
            if (!trimeshes.Any())
            {
                return false;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            foreach (var trimesh in trimeshes)
            {
                geometryContainer.AddOrReplaceGeometry(trimesh);
            }

            return true;
        }
    }
}
