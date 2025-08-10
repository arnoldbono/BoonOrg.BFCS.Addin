// (c) 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IRectangle3D : IMathObject
    {
        IPoint GetCornerPoint(int i);

        void Initialize(IPoint cornerPoint1, IPoint cornerPoint2, IPoint cornerPoint3, IPoint cornerPoint4);
    }
}
