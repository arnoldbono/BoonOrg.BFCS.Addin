// (c) 2023 Roland Boon

using System;
using System.Linq;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class CircleToTrimeshConverter : ICircleToTrimeshConverter
    {
        private const int kCircleControlPoints = 12;

        private readonly IVectorLogic m_vectorLogic;
        private readonly ICircleToPointsConverter m_circleToPointsConverter;
        private readonly ITrimeshCreator m_trimeshCreator;

        public CircleToTrimeshConverter(IVectorLogic vectorLogic,
            ICircleToPointsConverter circleToPointsConverter,
            ITrimeshCreator trimeshCreator)
        {
            m_vectorLogic = vectorLogic;
            m_circleToPointsConverter = circleToPointsConverter;
            m_trimeshCreator = trimeshCreator;
        }

        public ITrimesh CircleToTube(IPoint origin, IVector normal, double circleRadius, int circlePoints, double tubeRadius, int tubePoints, string name)
        {
            if (circlePoints <= kCircleControlPoints)
            {
                circlePoints = kCircleControlPoints;
            }

            if (tubePoints <= kCircleControlPoints)
            {
                tubePoints = kCircleControlPoints;
            }

            if (circleRadius <= 0.0)
            {
                circleRadius = 0.01;
            }

            if (tubeRadius <= 0.0)
            {
                tubeRadius = circleRadius / 10.0;
            }

            var up = m_vectorLogic.FindUpVector(normal);
            var pointsOnCircle = m_circleToPointsConverter.CircleToPoints(origin, normal, circleRadius, up, circlePoints).ToArray();

            var tp = pointsOnCircle[0];
            var center2 = tp.position;
            var tubePoints2 = m_circleToPointsConverter.CircleToPoints(center2, tp.tangent, tubeRadius, normal, tubePoints).ToArray();

            for (int circlePointIndex = 1; circlePointIndex < circlePoints; ++circlePointIndex)
            {
                var tubePoints1 = tubePoints2;
                var center1 = center2;

                tp = pointsOnCircle[circlePointIndex];
                center2 = tp.position;
                tubePoints2 = m_circleToPointsConverter.CircleToPoints(tp.position, tp.tangent, tubeRadius, normal, tubePoints).ToArray();

                var scale = 1.0 / tubeRadius;

                var p2 = tubePoints1[0].position;
                var p4 = tubePoints2[0].position;

                var n2 = m_vectorLogic.Subtract(p2, center1);
                var n4 = m_vectorLogic.Subtract(p4, center2);

                n2.Scale(scale); // Normalize
                n4.Scale(scale);

                for (var tubePointIndex = 1; tubePointIndex < tubePoints; ++tubePointIndex)
                {
                    var p1 = p2;
                    var p3 = p4;

                    var n1 = n2;
                    var n3 = n4;

                    p2 = tubePoints1[tubePointIndex].position;
                    p4 = tubePoints2[tubePointIndex].position;

                    n2 = m_vectorLogic.Subtract(p2, center1);
                    n4 = m_vectorLogic.Subtract(p4, center2);

                    n2.Scale(scale);
                    n4.Scale(scale);

                    var i1 = m_trimeshCreator.AddVertex(p1, n1);
                    var i2 = m_trimeshCreator.AddVertex(p2, n2);
                    var i3 = m_trimeshCreator.AddVertex(p3, n3);
                    var i4 = m_trimeshCreator.AddVertex(p4, n4);

                    m_trimeshCreator.AddTriangle(i1, i2, i3);
                    m_trimeshCreator.AddTriangle(i3, i2, i4);
                }

                m_trimeshCreator.UpdateIndexCheckForDuplicates();
            }

            return m_trimeshCreator.Create(name);
        }

    }
}
