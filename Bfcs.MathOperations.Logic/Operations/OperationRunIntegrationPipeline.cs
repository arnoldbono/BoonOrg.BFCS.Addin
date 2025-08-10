// (c) 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationRunIntegrationPipeline : Operation
    {
        public OperationRunIntegrationPipeline(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"pipeline", container, out IIntegrationPipeline pipeline))
            {
                return false;
            }

            return pipeline.Execute();
        }
    }
}
