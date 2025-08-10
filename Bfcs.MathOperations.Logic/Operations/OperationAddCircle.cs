// (c) 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddCircle : Operation
    {
        public OperationAddCircle(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name) ||
                !Parameters.Get(@"center", container, out IVector3D center) ||
                !Parameters.Get(@"normal", container, out IVector3D normal) ||
                !Parameters.Get(@"radius", container, out double radius))
            {
                return false;
            }

            var circle = Parameters.GetIdentifiableOrCreate<ICircle3D>(name, container);
            circle.Radius = radius;
            circle.Center.Set(center.ToVector());
            circle.Normal.Set(normal.ToVector());
            return true;
        }
    }
}
