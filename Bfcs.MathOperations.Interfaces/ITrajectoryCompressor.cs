// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ITrajectoryCompressor
    {
        ITrajectory3D CompressTrajectory(ITrajectory3D trajectory, IVectorField vectorField,
            double length, double accuracy, IIdentifiableContainer container);

        /// <summary>
        /// Produce a new trajectory that fits this <paramref name="trajectory"/> within the given accuracy <paramref name="accuracy"/>.
        /// If <paramref name="useOnlyStepMarkers"/> only use integration points at whole intervals.
        /// </summary>
        ITrajectory3D FitToCurves(ITrajectory3D trajectory, double originalStepSize,
           double accuracy, bool useOnlyStepMarkers);
    }
}
