// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationComputeTangent : Operation
    {
        public OperationComputeTangent(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"position", container, out IVector location) ||
                !Parameters.GetIdentifiable(@"rhs", container, out IVectorField vectorField))
            {
                return false;
            }

            var tangent = Parameters.GetIdentifiableOrCreate<IVector3D>(@"tangent", container);
            tangent.Set(vectorField.Evaluate(location.ToPoint(), container));
            return true;
        }
    }
}
