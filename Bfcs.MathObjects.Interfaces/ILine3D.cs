// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ILine3D : IMathObject
    {
        IPoint this[int i] { get; set; }

        void SetAt(int i, IPoint point);

        IPoint GetAt(int i);
    }
}
