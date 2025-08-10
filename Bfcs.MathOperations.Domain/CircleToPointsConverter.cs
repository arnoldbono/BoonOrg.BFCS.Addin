// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class CircleToPointsConverter : ICircleToPointsConverter
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<IVector> m_vectorFunc;
        private readonly Func<IPoint> m_pointFunc;

        public CircleToPointsConverter(IVectorLogic vectorLogic,
            Func<IVector> vectorFunc,
            Func<IPoint> pointFunc)
        {
            m_vectorLogic = vectorLogic;
            m_vectorFunc = vectorFunc;
            m_pointFunc = pointFunc;
        }

        public double ComputeArcAngle(int points)
        {
            var twoPi = Math.PI * 2.0;
            return twoPi / (points - 1); // number of segments is one less than the number of points
        }

        public double ComputeArcLength(double radius, int points)
        {
            return radius * ComputeArcAngle(points); // 2 π r, for length of circle, divided by number of segments
        }

        public IEnumerable<(IPoint position, IVector tangent)> CircleToPoints(IPoint origin, IVector normal, double radius, int points)
        {
            var up = m_vectorLogic.FindUpVector(normal);
            return CircleToPoints(origin, normal, radius, up, points);
        }

        public IEnumerable<(IPoint position, IVector tangent)> CircleToPoints(IPoint origin, IVector normal, double radius, IVector up, int points)
        {
            m_vectorLogic.ComputeSpanVectors(normal, up, out var span1, out var span2);

            var arcAngle = ComputeArcAngle(points);

            var pointsOnCircle = new List<(IPoint point, IVector tangent)>();

            for (var i = 0; i < points; ++i)
            {
                var position = m_pointFunc();
                var tangent = m_vectorFunc();

                var angle = i * arcAngle;
                var sin = Math.Sin(angle);
                var cos = Math.Cos(angle);

                for (int j = 0; j < 3; ++j)
                {
                    position[j] = origin[j] + (span1[j] * cos + span2[j] * sin) * radius;
                    tangent[j] = span2[j] * cos - span1[j] * sin; // Already normalized!
                }

                pointsOnCircle.Add(new (position, tangent));
            }

            return pointsOnCircle;
        }
    }
}
