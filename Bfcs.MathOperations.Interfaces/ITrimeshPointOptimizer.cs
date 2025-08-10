// (c) 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ITrimeshPointOptimizer
    {
        void Optimize(ITrimesh trimesh);
    }
}
