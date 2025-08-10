// (c) 2016, 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IPlane3D : IMathObject, IDistance
    {
        IPoint Origin { get; set; }

        IVector Base1 { get; set; }

        IVector Base2 { get; set; }

        IVector Normal { get; set; }
    }
}
