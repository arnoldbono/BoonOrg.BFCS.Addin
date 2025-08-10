// (c) 2016 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    /// <summary>
    /// ITrajectoryPoint3D is a point on an ITrajectory3D.
	/// </summary>
    public interface ITrajectoryPoint3D
    {
        IPoint Position { get; set; }

        IVector Tangent { get; set; }

        Marker Marker { get; set; }

        double StepSize { get; set; }

        double StepLength { get; set; }

        double TrajectoryLength { get; set; }

        void Set(ITrajectoryPoint3D point);

        ITrajectoryPoint3D Clone();

        void ClearMarkers();

        bool HasMarker(Marker marker);

        void SetMarker(Marker marker, bool enforce);
    }
}
