// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddPointToPolyline : Operation
    {
        public OperationAddPointToPolyline(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"polyline", container, out IPolyline3D polyline) ||
                !Parameters.Get(@"point", container, out IPoint point))
            {
                return false;
            }

            polyline.Add(point);

            return true;
        }
    }
}
