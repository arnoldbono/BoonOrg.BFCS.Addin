// (c) 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddSurfaceIntegrationTask : Operation
    {
        private readonly Func<ISurfaceIntegrationTask> m_surfaceIntegrationTaskFunc;

        public OperationPipelineAddSurfaceIntegrationTask(IParameterCollection parameters,
            Func<ISurfaceIntegrationTask> surfaceIntegrationTaskFunc) : base(parameters)
        {
            m_surfaceIntegrationTaskFunc = surfaceIntegrationTaskFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline))
            {
                return false;
            }

            var integrationTask = m_surfaceIntegrationTaskFunc();
            integrationPipeline.Add(integrationTask);

            return true;
        }
    }
}
