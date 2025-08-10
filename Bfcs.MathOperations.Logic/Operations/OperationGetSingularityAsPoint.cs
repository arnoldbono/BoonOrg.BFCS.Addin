// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationGetSingularityAsPoint : Operation
    {
        public OperationGetSingularityAsPoint(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"singularity", container, out ISingularity singularity) ||
                !Parameters.GetString(@"name", out string name))
            {
                return false;
            }

            var point = Parameters.GetIdentifiableOrCreate<IPoint3D>(name, container);
            point.Set(singularity.Location);
            return true;
        }
    }
}
