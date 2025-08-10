// (c) 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IWavefrontToTrajectoryConverter
    {
        // A TrajectoryRibbonSurface has wavefronts which is a polyline of ribbon points of equal time step.
        // The points on one ribben form a Bezier curve.
        // That Bezier curve can be turned into a trajectory.
        bool Convert(IWavefront wavefront, ITrajectoryCollection surface, out ITrajectory3D trajectory);

        void Convert(IWavefront wavefront, ITrajectoryCollection surface, ITrajectory3D trajectory);
    }
}
