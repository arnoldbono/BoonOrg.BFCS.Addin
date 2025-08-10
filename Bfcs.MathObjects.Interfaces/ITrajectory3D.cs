// (c) 2016, 2017 Roland Boon

using System.Collections.Generic;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
	/// <summary>
	/// Trajectory3D is a collection of TrajectoryPoint3D.
	/// </summary>
	public interface ITrajectory3D : IMathObject, IList<ITrajectoryPoint3D>
	{
        ETrajectoryProperties Properties { get; set; }

        double StepSize { get; set; }

        int FirstTimeStep { get; set; }

        int LastTimeStep { get; set; }

        bool Done { get; }

        double IntitialLength { get; }

        double Length { get; }

        bool StopIntegration { get; }

        ITrajectoryPoint3D Last { get; }

        bool GetNextPointWithMarker(int index, Marker marker, ETrajectoryDirection direction, out int nextIndex);

        bool GetNextStep(int index, ETrajectoryDirection direction, out int nextIndex);

        double GetStepSize(int index1, int index2);

        void SetCurve(IBezierCurve bezierCurve, int index1, int index2);

        ITrajectoryPoint3D CreateAndInsert(int index, IPoint point, IVector tangent);

        ITrajectoryPoint3D CreateAndAdd(IPoint point, IVector tangent);

        void FinalizeIntegration(int steps);
    }
}
