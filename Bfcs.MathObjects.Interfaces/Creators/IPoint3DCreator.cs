// (c) 2017 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Creators
{
    public interface IPoint3DCreator : ICreator<IPoint3D>
    {
        IPoint3D Create(double x, double y, double z);

        IPoint3D Create(string name, double x, double y, double z);

        IPoint3D Create(string name, IPoint point);
    }
}
