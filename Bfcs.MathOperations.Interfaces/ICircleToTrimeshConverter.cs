// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ICircleToTrimeshConverter
    {
        ITrimesh CircleToTube(IPoint origin, IVector normal, double circleRadius, int circlePoints, double tubeRadius, int tubePoints, string name);
    }
}
