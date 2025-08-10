// (c) 2023 Roland Boon

using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Commands;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationTrajectoryToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly ITrajectoryToTrimeshConverter m_converter;
        private readonly IDocumentServer m_documentServer;

        public OperationTrajectoryToTrimesh(IParameterCollection parameters,
            ITrajectoryToTrimeshConverter converter,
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
            if (!Parameters.GetIdentifiable(@"trajectory", container, out ITrajectory3D trajectory) ||
                !Parameters.Get(@"radius", container, out double cylinderRadius) ||
                !Parameters.GetString(@"trimesh", out var name))
            {
                return false;
            }

            if (!Parameters.GetInt(@"multiple", out var lengthMultiple))
            {
                lengthMultiple = 2;
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            var geometry = geometryContainer.Get(name);
            if (geometry != null)
            {
                geometryContainer.RemoveGeometry(geometry);
            }

            var trimesh = m_converter.TrajectoryToTubularTrimesh(trajectory, cylinderRadius, lengthMultiple, name);

            geometryContainer.AddGeometry(trimesh);

            return true;
        }
    }
}
