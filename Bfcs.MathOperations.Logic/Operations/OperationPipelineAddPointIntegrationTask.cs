// (c) 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddPointIntegrationTask : Operation
    {
        private readonly Func<IPointIntegrationTask> m_pointIntegrationTaskFunc;

        public OperationPipelineAddPointIntegrationTask(IParameterCollection parameters,
            Func<IPointIntegrationTask> pointIntegrationTaskFunc) : base(parameters)
        {
            m_pointIntegrationTaskFunc = pointIntegrationTaskFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline))
            {
                return false;
            }

            var pointIntegrationTask = m_pointIntegrationTaskFunc();
            integrationPipeline.Add(pointIntegrationTask);

            return true;
        }
    }
}
