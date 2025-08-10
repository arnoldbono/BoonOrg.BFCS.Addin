// (c) 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    /// <summary>
    /// IBicubicBezierPatch is an area span by 4 bicubic Bezier curves.
    /// </summary>
    public interface IBicubicBezierPatch
    {
        void CreateFromPatchMesh(IPatchMesh patchMesh, int inlineIndex, int crosslineIndex);

        double InlineLength { get; }

        double CrosslineLength { get; }

        void GetPoint(double fractionInline, double fractionCrossline, out IPoint point, out IVector normal);
    }
}
