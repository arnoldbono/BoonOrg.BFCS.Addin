#nullable enable

// (c) 2023 Roland Boon

using Bfcs.MathObjects;

using BoonOrg.Geometry;

namespace Bfcs.MathOperations
{
    public interface ITrajectoryToTrimeshConverter
    {
        /// <summary>Creates a tubular mesh for the entire trajectory.</summary>
        /// <param name="trajectory">The trajectory to mesh.</param>
        /// <param name="cylinderRadius">The tube radius; values less than or equal to zero use 0.01.</param>
        /// <param name="lengthMultiple">
        /// Controls longitudinal sampling: each section's length is compared with the radius
        /// multiplied by this value to determine its ring count. Values less than or equal to one use 5.
        /// </param>
        /// <param name="name">The name of the returned mesh.</param>
        /// <returns>
        /// <see langword="null"/> if the trajectory has fewer than two points; otherwise, the
        /// mesh, which may be empty if there are no sections ending at a step marker. Unlike this
        /// overload, the continuation overload returns an empty mesh rather than
        /// <see langword="null"/> when there are no sections to mesh.
        /// </returns>
        ITrimesh? TrajectoryToTubularTrimesh(ITrajectory3D trajectory, double cylinderRadius, int lengthMultiple, string name);

        /// <summary>
        /// Creates a tubular mesh for the trajectory sections not yet processed by the continuation.
        /// </summary>
        /// <param name="trajectory">
        /// The trajectory to mesh. When resuming, previously processed points must remain unchanged
        /// and new points must be appended.
        /// </param>
        /// <param name="cylinderRadius">The tube radius; values less than or equal to zero use 0.01.</param>
        /// <param name="lengthMultiple">
        /// Controls longitudinal sampling: each section's length is compared with the radius
        /// multiplied by this value to determine its ring count. Values less than or equal to one use 5.
        /// </param>
        /// <param name="name">The name of the returned mesh.</param>
        /// <param name="continuation">
        /// Initialize to <see langword="null"/> to start a new mesh. For later calls, pass the
        /// unchanged continuation returned by the previous call with the same effective radius and
        /// length multiple. After sections are successfully meshed, this reference is replaced with
        /// new state without mutating the supplied state; if no new sections are meshed or the call
        /// fails, it remains unchanged.
        /// </param>
        /// <returns>
        /// A mesh containing only newly generated sections, with local vertex indices. The first
        /// ring of a resumed mesh duplicates the previous mesh's last ring. An empty mesh, never
        /// <see langword="null"/>, is returned when there are no new sections, including when a
        /// new trajectory has fewer than two points.
        /// </returns>
        /// <exception cref="System.ArgumentException">
        /// The continuation has incompatible parameters, an invalid resume point, or an invalid tube frame.
        /// </exception>
        ITrimesh TrajectoryToTubularTrimesh(ITrajectory3D trajectory, double cylinderRadius, int lengthMultiple,
            string name, ref TubeContinuation? continuation);
    }
}
