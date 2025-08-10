// (c) 2017 Roland Boon

using BoonOrg.Registrations;

namespace Bfcs.MathObjects.Creators
{
    public interface IVector3DCreator : ICreator<IVector3D>
    {
        IVector3D Create(double x, double y, double z);

        IVector3D Create(string name, double x, double y, double z);
    }
}
