// (c) 2016 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    /// <summary>
    /// IBezierCurve is a Bezier curve with four control points.
    /// </summary>
    public interface IBezierCurve
    {
        IPoint[] ControlPoints { get; set; }

        void SetControlPoint(int j, IPoint controlPoint);

        IPoint GetControlPoint(int j);

        /// <summary>
        /// Compute the position at the Bezier curve time t.
        /// 
        /// B\'{e}zier curve:
		/// Q(t) = (1-t)^3 cp[0] + 3 t (1-t)^2 cp[1] + 3 t^2 (1-t) cp[2] + t^3 cp[3].
        ///
        /// PRE: 0.0 <= t <= 1.0.
        /// </summary>
        /// <param name="t">The time t, 0.0 <= t <= 1.0.</param>
        /// <param name="value">The output Q(t)</param>
        void ComputePoint(double t, IPoint value);

        IPoint ComputePoint(double t);

        /// <summary>
        /// Step monitoring of local truncation error to ensure accuracy and adjust step size.
        /// Checks if the point in the middle between point '1' and '2' fits the curve between them.
        /// </summary>
        /// <param name="integrationStepSize">integration step size 'h'</param>
        /// <param name="accuracy2">accuracy (squared)</param>
        /// <param name="middle">next point on streamline after step size '0.5*h'</param>
        /// <returns></returns>
		bool MatchesQualityControl(double integrationStepSize,
            double accuracy2, ITrajectoryPoint3D middle);

        void SetPointsToControlPoints(double stepSize,
            ITrajectoryPoint3D point1, ITrajectoryPoint3D point2);

        void SetPointsToControlPoints(IPoint p1, IPoint p2, IPoint p3, IPoint p4);

        /// <summary>
        /// Compute the derivative vector at time t of the Bezier curve.
        /// 
        /// R(t) = Q'(t) = -3 (1-t)^2 cp[0] + {3 (1-t)^2 - 6 t (1-t)} cp[1]
		///                + {6 t (1-t) - 3 t^2} cp[2] + 3 t^2 cp[3]. 
        /// </summary>
        /// <param name="t">The time t, 0.0 <= t <= 1.0</param>
        /// <returns>The derivate time at time t.</returns>
		IVector ComputeDerivative(double t);

        double ComputeLength();
    }
}
