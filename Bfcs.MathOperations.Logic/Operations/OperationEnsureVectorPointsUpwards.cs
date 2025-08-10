// (c) 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationEnsureVectorPointsUpwards : Operation
    {
        public OperationEnsureVectorPointsUpwards(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable<IVector3D>(@"vector", container, out var vector))
            {
                return false;
            }

            var z = vector.GetAt(2);
            if (z  < 0.0)
            {
                vector.SetAt(2, -z);
            }

            return true;
        }
    }
}
