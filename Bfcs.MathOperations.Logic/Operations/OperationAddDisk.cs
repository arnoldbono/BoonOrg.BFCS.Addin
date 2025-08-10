// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddDisk : Operation
    {
        public OperationAddDisk(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name) ||
                !Parameters.Get(@"center", container, out IVector center) ||
                !Parameters.Get(@"radius", container, out double radius))
            {
                return false;
            }

            Parameters.Get(@"normal", container, out IVector normal);
            if (normal == null)
            {
                if (!Parameters.GetIdentifiable(@"vectorField", container, out IVectorField vectorField))
                {
                    return false;
                }
                normal = vectorField.Evaluate(center, container);
            }

            var circle = Parameters.GetIdentifiableOrCreate<ICircle3D>(@name, container);
            circle.Radius = radius;
            circle.Center.Set(center);
            circle.Normal.Set(normal);
            circle.Disk = true;
            return true;
        }
    }
}
