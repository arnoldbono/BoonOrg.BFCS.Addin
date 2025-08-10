// (c) 2023 Roland Boon

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IRectangleToTrimeshConverter
    {
        ITrimesh Transform(IRectangle3D rectangle, string trimeshName);

        ITrimesh Transform(IRectangle3D rectangle, int count, string trimeshName);
    }
}
