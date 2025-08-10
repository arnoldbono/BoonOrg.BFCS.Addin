// (c) 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationGetEigenvector : Operation
    {
        public OperationGetEigenvector(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"in", container, out ISingularity singularity) ||
                !Parameters.GetInt(@"nr", out int index))
            {
                return false;
            }
            var eigenvector = Parameters.GetIdentifiableOrCreate<IVector3D>(@"out", container);
            eigenvector.Set(singularity.GetEigenvector(index - 1));
            return true;
        }
    }
}
