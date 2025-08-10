// (c) 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    /// <summary>
    /// IPatchMesh is a bicubic patch mesh periodic in I direction and nonperiodic in J direction.
    /// </summary>
    public interface IPatchMesh
    {
        int InlineControlPoints { get; set; }

        int CrosslineControlPoints { get; set; }

        /// <summary>
        /// Create the control-point table.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Make a copy of <paramref name="patchMesh"/>.
        /// </summary>
        /// <param name="patchMesh">The patch mesh to copy.</param>
        void Copy(IPatchMesh patchMesh);

        /// <summary>
        /// Get the control point at the given indices.
        /// </summary>
        /// <param name="inlineIndex">The index in the inline direction.</param>
        /// <param name="crosslineIndex">The index in the crossline direction.</param>
        /// <returns>The entry at the given location in the control-point table.</returns>
        IPoint GetControlPoint(int inlineIndex, int crosslineIndex);
    }
}
