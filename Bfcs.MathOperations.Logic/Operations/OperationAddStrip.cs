// (c) 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    // ROBOCOP Unused
    internal sealed class OperationAddStrip : Operation
    {
        public const string AnchorPointParameterName = @"Anchor Point";
        public const string StripDirectionParameterName = @"Direction";
        public const string StripLengthParameterName = @"Length";
        public const string PointCountParameterName = @"Count";
        public const string VectorFieldParameterName = @"Vector Field";

        public OperationAddStrip(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(AnchorPointParameterName, container, out IPoint anchorPoint) ||
                !Parameters.Get(StripDirectionParameterName, container, out IVector stripDirection) ||
                !Parameters.Get(StripLengthParameterName, container, out double stripLength) ||
                !Parameters.Get(PointCountParameterName, container, out int pointCount) ||
                !Parameters.Get(VectorFieldParameterName, container, out IVectorField vectorField))
            {
                return false;
            }

            var strip = Parameters.GetIdentifiableOrCreate<IStrip3D>(@"out", container);
            strip.ContructLine(anchorPoint, stripDirection, stripLength, pointCount, vectorField, container);
            return true;
        }
    }
}
