// (c) 2023 Roland Boon

using Bfcs.MathObjects;

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ITrajectoryToTrimeshConverter
    {
        ITrimesh TrajectoryToTubularTrimesh(ITrajectory3D trajectory, double cylinderRadius, int lengthMultiple, string name);
    }
}
