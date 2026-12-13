#nullable enable

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public sealed record TubeContinuation(int ResumePointIndex, IVector LastUp, IPoint[] LastRing,
        double Radius, int LengthMultiple);
}
