// (c) 2016, 2017 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IVector3D : IMathObject, IToVector
    {
        double this[int i] { get; set; }

        void Set(string name, double x, double y, double z);
        
        void Set(double x, double y, double z);

        void Set(IVector3D vector);

        void Set(IPoint point);

        void SetAt(int i, double d);

        double GetAt(int i);
    }
}
