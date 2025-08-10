// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddIntegrationPipeline : Operation
    {
        public OperationAddIntegrationPipeline(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"out", out string name))
            {
                return false;
            }

            Parameters.GetIdentifiableOrCreate<IIntegrationPipeline>(name, container);

            return true;
        }
    }
}
