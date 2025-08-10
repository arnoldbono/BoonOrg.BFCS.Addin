// (c) 2016 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// TrajectoryPoint3D is a point on a Trajectory3D.
	/// </summary>
    internal sealed class TrajectoryPoint3D : ITrajectoryPoint3D
    {
        public IPoint Position { get; set; }

        public IVector Tangent { get; set; }

        public Marker Marker { get; set; }

        public double StepSize { get; set; }

        public double StepLength { get; set; }

        public double TrajectoryLength { get; set; }

        public TrajectoryPoint3D(IPoint position, IVector tangent)
        {
            Position = position;
            Tangent = tangent;
			StepSize = 0.0;
			Marker = Marker.None;
            TrajectoryLength = 0.0;
            StepLength = 0.0;
        }

        public void Set(ITrajectoryPoint3D point)
        {
            Position.Set(point.Position);
            Tangent.Set(point.Tangent);
            StepSize = point.StepSize;
            Marker = point.Marker;
            TrajectoryLength = point.TrajectoryLength;
            StepLength = point.StepLength;
        }

        public ITrajectoryPoint3D Clone()
        {
            var point = new TrajectoryPoint3D(Position.Clone(), Tangent.Clone())
            {
                StepSize = StepSize,
                Marker = Marker,
                TrajectoryLength = TrajectoryLength,
                StepLength = StepLength
            };
            return point;
        }

        public void ClearMarkers()
        {
            Marker = Marker.None;
        }

        public bool HasMarker(Marker marker)
        {
            return (Marker & marker) == marker;
        }

        public void SetMarker(Marker marker, bool enforce)
        {
            if (enforce)
            {
                Marker |= marker;
            }
            else
            {
                Marker &= ~marker;
            }
        }
    }
}
