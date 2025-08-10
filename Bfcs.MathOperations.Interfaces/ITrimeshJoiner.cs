// (c) 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ITrimeshJoiner
    {
        ITrimesh Join(ITrimesh trimesh1, ITrimesh trimesh2, string name);
    }
}
