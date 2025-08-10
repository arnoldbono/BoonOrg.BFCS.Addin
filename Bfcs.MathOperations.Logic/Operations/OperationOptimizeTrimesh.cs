// (c) 2023 Roland Boon

using System;

using BoonOrg.Commands;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Identification;
using BoonOrg.Storage;

namespace Bfcs.MathOperations.Logic.Operations
{
    internal sealed class OperationOptimizeTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly ITrimeshPointOptimizer m_optimizer;
        private readonly IDocumentServer m_documentServer;

        public OperationOptimizeTrimesh(IParameterCollection parameters,
            ITrimeshPointOptimizer optimizer,
            IDocumentServer documentServer) : base(parameters)
        {
            m_optimizer = optimizer;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            // Mandatory parameters
            if (!Parameters.GetString(@"trimesh", out var trimeshName))
            {
                return false;
            }

            var document = m_documentServer.Document;
            var geometryContainer = document.Get<IGeometryContainer>();
            if (geometryContainer.Get(trimeshName) is ITrimesh trimesh)
            {
                m_optimizer.Optimize(trimesh);
            }

            return true;
        }
    }
}
