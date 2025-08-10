// (c) 2016, 2017 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IPoint3D : IMathObject, IToPoint
    {
        double this[int i] { get; set; }

        void Set(IPoint point, string name);

        void Set(double x, double y, double z);
        
        void Set(string name, double x, double y, double z);

        void Set(IPoint3D point);

        void Set(IPoint point);

        void SetAt(int i, double d);

        double GetAt(int i);
    }
}
