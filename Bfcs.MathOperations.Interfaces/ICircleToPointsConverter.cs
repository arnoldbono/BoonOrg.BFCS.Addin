// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ICircleToPointsConverter
    {
        double ComputeArcAngle(int points);

        double ComputeArcLength(double radius, int points);

        IEnumerable<(IPoint position, IVector tangent)> CircleToPoints(IPoint origin, IVector normal, double radius, int points);

        IEnumerable<(IPoint position, IVector tangent)> CircleToPoints(IPoint origin, IVector normal, double radius, IVector up, int points);
    }
}
