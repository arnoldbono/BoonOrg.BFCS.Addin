// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ICircle3D : IMathObject
    {
        IPoint Center { get; }

        IVector Normal { get; }

        double Radius { get; set; }

        bool Disk { get; set; }

        void Initialize(IPoint origin, IVector normal, double radius, bool disk = false);
    }
}
