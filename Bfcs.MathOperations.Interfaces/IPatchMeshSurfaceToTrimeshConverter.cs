// (c) 2023 Roland Boon

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IPatchMeshSurfaceToTrimeshConverter
    {
        ITrimesh Transform(IPatchMeshSurface surface, string trimeshName, int maxDepth, double thresholdFraction, bool periodic);
    }
}
