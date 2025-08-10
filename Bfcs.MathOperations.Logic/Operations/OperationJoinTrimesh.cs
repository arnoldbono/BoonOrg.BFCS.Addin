// (c) 2023 Roland Boon

using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Commands;
using BoonOrg.Geometry;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationJoinTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly ITrimeshJoiner m_joiner;
        private readonly IDocumentServer m_documentServer;

        public OperationJoinTrimesh(IParameterCollection parameters,
            ITrimeshJoiner joiner,
            IDocumentServer documentServer) : base(parameters)
        {
            m_joiner = joiner;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh1", out var trimeshName1) ||
                !Parameters.GetString(@"trimesh2", out var trimeshName2) ||
                !Parameters.GetString(@"name", out var joinName))
            {
                return false;
            }

            var document = m_documentServer.Document;
            var geometryContainer = document.Get<IGeometryContainer>();
            var trimesh1 = geometryContainer.Get(trimeshName1) as ITrimesh;
            var trimesh2 = geometryContainer.Get(trimeshName2) as ITrimesh;
            if (trimesh1 == null || trimesh2 == null)
            {
                return false;
            }

            var trimesh = m_joiner.Join(trimesh1, trimesh2, joinName);

            geometryContainer.AddOrReplaceGeometry(trimesh);

            return true;
        }
    }
}
