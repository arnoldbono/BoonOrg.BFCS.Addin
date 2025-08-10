// (c) 2017, 2018, 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class CircleToTrajectoryConverter : ICircleToTrajectoryConverter
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly ICircleToPointsConverter m_circleToPointsConverter;

        public CircleToTrajectoryConverter(IVectorLogic vectorLogic,
            ICircleToPointsConverter circleToPointsConverter)
        {
            m_vectorLogic = vectorLogic;
            m_circleToPointsConverter = circleToPointsConverter;
        }

        // Drawing a circle with Bézier Curves
        // by G. Adam Stanislav
        // http://www.whizkidtech.redprince.net/bezier/circle/
        public void CircleToControlPoints(ICircle3D circle, IVector up, IPoint[] points)
        {
            CircleToControlPoints(circle.Center, circle.Normal, circle.Radius, up, points);
        }

        public void CircleToControlPoints(IPoint origin, IVector normal, double radius, IVector up, IPoint[] points)
        {
            m_vectorLogic.ComputeSpanVectors(normal, up, out var span1, out var span2);

            var kKappa = 4.0 * (Math.Sqrt(2.0) - 1.0) / 3.0;

            var sp1 = span1.ToPoint();
            var sp2 = span2.ToPoint();

            points[0].Set(m_vectorLogic.Span(1.0, radius, origin, sp1));
            points[3].Set(m_vectorLogic.Span(1.0, radius, origin, sp2));
            points[6].Set(m_vectorLogic.Span(1.0, -radius, origin, sp1));
            points[9].Set(m_vectorLogic.Span(1.0, -radius, origin, sp2));

            var length = radius * kKappa;

            points[1].Set(m_vectorLogic.Span(1.0, length, points[0], sp2));
            points[2].Set(m_vectorLogic.Span(1.0, length, points[3], sp1));
            points[4].Set(m_vectorLogic.Span(1.0, -length, points[3], sp1));
            points[5].Set(m_vectorLogic.Span(1.0, length, points[6], sp2));
            points[7].Set(m_vectorLogic.Span(1.0, -length, points[6], sp2));
            points[8].Set(m_vectorLogic.Span(1.0, -length, points[9], sp1));
            points[10].Set(m_vectorLogic.Span(1.0, length, points[9], sp1));
            points[11].Set(m_vectorLogic.Span(1.0, -length, points[0], sp2));
        }

        public void CircleToTrajectory(ICircle3D circle, ITrajectory3D trajectory, int points)
        {
            CircleToTrajectory(circle.Center, circle.Normal, circle.Radius, trajectory, points);
        }

        public void CircleToTrajectory(IPoint origin, IVector normal, double radius, ITrajectory3D trajectory, int points)
        {
            var up = m_vectorLogic.FindUpVector(normal);
            CircleToTrajectory(origin, normal, radius, up, trajectory, points);
        }

        public void CircleToTrajectory(IPoint origin, IVector normal, double radius, IVector up, ITrajectory3D trajectory, int points)
        {
            trajectory.Clear();

            var arcLength = m_circleToPointsConverter.ComputeArcLength(radius, points);
            var circlePoints = m_circleToPointsConverter.CircleToPoints(origin, normal, radius, up, points);

            int i = 0;
            foreach (var circlePoint in circlePoints)
            {
                var point = trajectory.CreateAndAdd(circlePoint.position, circlePoint.tangent);
                point.StepSize = arcLength; // Since the tangent is normalized, the step size is not 1, but arc length.
                point.SetMarker(Marker.Isoline, true);
                point.SetMarker(Marker.Step, true);
                point.TrajectoryLength = i * arcLength;
            }
        }
    }
}
