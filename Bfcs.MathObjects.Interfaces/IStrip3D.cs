// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IStrip3D : IMathObject
    {
        IPoint AnchorPoint { get; }

        IVector StripDirection { get; }

        double StripLength { get; }

        int PointCount { get; }

        IPolyline Polyline { get; }

        void ContructLine(IPoint anchorPoint,
            IVector stripDirection,
            double stripLength,
            int pointCount,
            IVectorField vectorField,
            IIdentifiableContainer container);
    }
}
