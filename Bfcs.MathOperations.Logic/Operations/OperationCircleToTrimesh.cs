// (c) 2023 Roland Boon

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationCircleToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly ICircleToTrimeshConverter m_converter;
        private readonly IDocumentServer m_documentServer;

        public OperationCircleToTrimesh(IParameterCollection parameters,
            ICircleToTrimeshConverter converter,
            IDocumentServer documentServer) : base(parameters)
        {
            m_converter = converter;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            if (!Parameters.GetIdentifiable(@"circle", container, out ICircle3D circle) ||
                !Parameters.GetInt(@"circlePoints", out var circlePoints) ||
                !Parameters.Get(@"tubeRadius", container, out double tubeRadius) ||
                !Parameters.GetInt(@"tubePoints", out var tubePoints) ||
                !Parameters.GetString(@"trimesh", out var trimeshName))
            {
                return false;
            }

            if (circlePoints <= 1)
            {
                circlePoints = 12;
            }

            if (tubePoints <= 1)
            {
                tubePoints = 12;
            }

            var trimesh = m_converter.CircleToTube(circle.Center, circle.Normal, circle.Radius, circlePoints, tubeRadius, tubePoints, trimeshName);

            var geometryContainer = document.Get<IGeometryContainer>();
            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
