// (c) 2017, 2023 Roland Boon

using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ICircleToTrajectoryConverter
    {
        void CircleToControlPoints(ICircle3D circle, IVector up, IPoint[] points);

        void CircleToControlPoints(IPoint origin, IVector normal, double radius, IVector up, IPoint[] points);

        void CircleToTrajectory(ICircle3D circle, ITrajectory3D trajectory, int points);

        void CircleToTrajectory(IPoint origin, IVector normal, double radius, ITrajectory3D trajectory, int points);

        void CircleToTrajectory(IPoint origin, IVector normal, double radius, IVector up, ITrajectory3D trajectory, int points);
    }
}
