// (c) 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ITrajectoryToPatchMeshSurfaceConverter
    {
        void TrajectoryToTubularPatchMeshSurface(ITrajectory3D trajectory, double cylinderRadius, IPatchMeshSurface surface);
    }
}
