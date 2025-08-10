// (c) 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationRemoveClipSettings : Operation
    {
        public OperationRemoveClipSettings(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name))
            {
                return false;
            }

            if (Parameters.GetIdentifiable(name, container, out IClipSettings clipSettings))
            {
                container.Remove(clipSettings);
            }

            return true;
        }
    }
}
