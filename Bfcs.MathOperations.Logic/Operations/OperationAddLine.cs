// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddLine : Operation
    {
        public OperationAddLine(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"begin", container, out IPoint beginPoint) ||
                !Parameters.Get(@"end", container, out IPoint endPoint))
            {
                return false;
            }

            var line = Parameters.GetIdentifiableOrCreate<ILine3D>(@"out", container);
            line[0].Set(beginPoint);
            line[1].Set(endPoint);
            return true;
        }
    }
}
