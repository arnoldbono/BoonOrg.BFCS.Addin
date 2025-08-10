// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddPolyline : Operation
    {
        public OperationAddPolyline(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"out", out string name))
            {
                return false;
            }

            var polyline = Parameters.GetIdentifiableOrCreate<IPolyline3D>(name, container);
            polyline.Clear();

            return true;
        }
    }
}
