// (c) 2023 Roland Boon

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ISphereToTrimeshConverter
    {
        ITrimesh Convert(ISphere3D sphere, string name, int depth);
    }
}