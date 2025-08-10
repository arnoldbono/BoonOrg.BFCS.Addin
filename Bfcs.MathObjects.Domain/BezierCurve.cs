// (c) 2016, 2018 Roland Boon

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
	/// <summary>
	/// BezierCurve is a Bezier curve with four control points.
	/// </summary>
	internal sealed class BezierCurve : IBezierCurve
	{
		public const int NumberOfControlPoints = 4;

		private readonly IPointCreator m_pointCreator;
		private readonly IVectorCreator m_vectorCreator;

		public BezierCurve(IPointCreator pointCreator, IVectorCreator vectorCreator)
		{
			m_pointCreator = pointCreator;
			m_vectorCreator = vectorCreator;

			ControlPoints = new IPoint[NumberOfControlPoints];
			for (int i = 0; i < NumberOfControlPoints; ++i)
			{
				ControlPoints[i] = m_pointCreator.Create();
			}
		}

		public IPoint[] ControlPoints { get; set; }

		public void SetControlPoint(int j, IPoint controlPoint)
		{
			ControlPoints[j] = controlPoint;
		}

		public IPoint GetControlPoint(int j)
		{
			return ControlPoints[j];
		}

		/// <inheritsdoc/>
		public void ComputePoint(double t, IPoint point)
		{
			double t2 = t * t;                         // t^2
			double oneMinusT = 1.0 - t;                // (1 - t)
			double oneMinusT2 = oneMinusT * oneMinusT; // (1 - t)^2

			// Calculate Q(t):
			double[] weights = new double[NumberOfControlPoints]
			{
				oneMinusT2 * oneMinusT, // (1 - t)^3
				3.0 * t * oneMinusT2,   // 3 t (1 - t)^2
				3.0 * t2 * oneMinusT,   // 3 t^2 (1 - t)
				t * t2                  // t^3
			};

			for (int i = 0; i < 3; ++i)
			{
				double temp = 0.0;
				for (int j = 0; j < NumberOfControlPoints; ++j)
				{
					temp += weights[j] * ControlPoints[j].GetAt(i);
				}

				point[i] = temp;
			}
		}

		public IPoint ComputePoint(double t)
		{
			IPoint point = m_pointCreator.Create();
			ComputePoint(t, point);
			return point;
		}

		/// <inheritsdoc/>
		public bool MatchesQualityControl(double integrationStepSize,
			double accuracy2, ITrajectoryPoint3D middle)
		{
			IPoint midPoint = ComputePoint(0.5);

			// check accuracy:
			IPoint pos = middle.Position;
			IVector rhs = middle.Tangent;

			double dt = 0.0;
			double dn = 0.0;
			for (int i = 0; i < 3; ++i)
			{
				double tmp = midPoint.GetAt(i) - pos.GetAt(i);
				dt += tmp * tmp; 
				tmp = integrationStepSize * rhs.GetAt(i);
				dn += tmp * tmp;
			}

			return (dt <= accuracy2 * dn);
		}

		public void SetPointsToControlPoints(double stepSize, ITrajectoryPoint3D point1, ITrajectoryPoint3D point2)
		{
			stepSize /= 3.0;

			var p1 = point1.Position;
			var p2 = point2.Position;

			var t1 = point1.Tangent;
			var t2 = point2.Tangent;

			for (int i = 0; i < 3; ++i)
			{
				ControlPoints[0].SetAt(i, p1[i]);
				ControlPoints[1].SetAt(i, p1[i] + stepSize * t1[i]);
				ControlPoints[2].SetAt(i, p2[i] - stepSize * t2[i]);
				ControlPoints[3].SetAt(i, p2[i]);
			}
		}

		public void SetPointsToControlPoints(IPoint p1, IPoint p2, IPoint p3, IPoint p4)
		{
			for (int i = 0; i < 3; ++i)
			{
				ControlPoints[0].SetAt(i, p1[i]);
				ControlPoints[1].SetAt(i, (-5.0 * p1[i] + 18.0 * p2[i] - 9.0 * p3[i] + 2.0 * p4[i]) / 6.0);
				ControlPoints[2].SetAt(i, (2.0 * p1[i] - 9.0 * p2[i] + 18.0 * p3[i] - 5.0 * p4[i]) / 6.0);
				ControlPoints[3].SetAt(i, p4[i]);
			}
		}

		/// <inheritsdoc/>
		public IVector ComputeDerivative(double t)
		{
			IVector vector = m_vectorCreator.Create();

			double t2 = t * t;							// t^2
			double oneMinusT = 1.0 - t;					// (1 - t)
			double oneMinusT2 = oneMinusT * oneMinusT;	// (1 - t)^2

			// Calculate Q'(t):
			double[] weights = new double[NumberOfControlPoints]
			{
				-3.0 * oneMinusT2,
				3.0 * oneMinusT2 - 6.0 * t * oneMinusT,
				6.0 * t * oneMinusT - 3.0 * t2,
				3.0 * t2
			};

			for (int i = 0; i < 3; ++i)
			{
				double weightedSum = 0.0;
				for (int j = 0; j < NumberOfControlPoints; ++j)
				{
					weightedSum += weights[j] * ControlPoints[j].GetAt(i);
				}

				vector.SetAt(i, weightedSum);
			}

			return vector;
		}

		public double ComputeLength()
		{
			double l1 = ComputeDerivative(0.0).Length;
			double l2 = ComputeDerivative(0.5).Length;
			double l3 = ComputeDerivative(1.0).Length;

			return (l1 + 4.0 * l2 + l3) / 6.0;
		}
	}
}
