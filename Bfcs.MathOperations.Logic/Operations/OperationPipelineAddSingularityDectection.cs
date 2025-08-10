// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddSingularityDectection : Operation
    {
        private readonly Func<ISingularityDetection> m_singularityDetectionFunc;

        public OperationPipelineAddSingularityDectection(IParameterCollection parameters,
            Func<ISingularityDetection> singularityDetectionFunc) : base(parameters)
        {
            m_singularityDetectionFunc = singularityDetectionFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline) ||
                !Parameters.GetValue(@"threshold", out double threshold) ||
                threshold <= 0.0)
            {
                return false;
            }

            var integrationTask = m_singularityDetectionFunc();
            integrationTask.Configure(threshold);
            integrationPipeline.Add(integrationTask);

            return true;
        }
    }
}
