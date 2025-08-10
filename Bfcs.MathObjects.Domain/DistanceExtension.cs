// (c) 2017 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal static class DistanceExtension
    {
        public static double Distance(this IMathObject mathObject, IPoint point)
        {
            if (mathObject is IDistance distance)
            {
                return distance.Distance(point);
            }
            return 0.0;
        }
    }
}
