// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddCube : Operation
    {
        public OperationAddCube(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"center", container, out IVector center) ||
                !Parameters.Get(@"sideLength", container, out double sideLength))
            {
                return false;
            }

            var cube = Parameters.GetIdentifiableOrCreate<ICube3D>(@"cube", container);
            cube.SideLength = sideLength;
            cube.Center.Set(center);
            return true;
        }
    }
}
