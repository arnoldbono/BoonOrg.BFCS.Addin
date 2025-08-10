// (c) 2017 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IBox3D : IMathObject, IDistance
    {
        IPoint Minimum { get; }

        IPoint Maximum { get; }
    }
}
