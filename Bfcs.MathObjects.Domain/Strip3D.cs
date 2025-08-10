// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Strip3D : MathObject, IStrip3D
    {
        private readonly IVectorLogic m_vectorLogic;

        public IPoint AnchorPoint { get; set; }

        public IVector StripDirection { get; set; }

        public double StripLength { get; set; }

        public int PointCount { get; set; }

        public IPolyline Polyline { get; set; }

        public Strip3D(IIdentity identity,
            IPolyline polyline,
            IVectorLogic vectorLogic) : base(identity)
        {
            Polyline = polyline;
            m_vectorLogic = vectorLogic;
        }

        public void ContructLine(IPoint anchorPoint,
            IVector stripDirection,
            double stripLength,
            int pointCount,
            IVectorField vectorField,
            IIdentifiableContainer container)
        {
            AnchorPoint = anchorPoint;
            StripDirection = stripDirection;
            StripLength = stripLength;
            PointCount = pointCount;

            if (stripLength < 2 || stripLength <= 0.0 || stripDirection.Length2 == 0.0)
            {
                return;
            }

            IVector tangent = vectorField.Evaluate(anchorPoint, container);
            IVector normal1 = m_vectorLogic.GetCrossProduct(stripDirection, tangent);
            IVector normal2 = m_vectorLogic.GetCrossProduct(tangent, normal1);
            normal2.Normalize();

            Polyline.Clear();

            double segmentLength = stripLength / (pointCount - 1);

            for (int i = 0; i < pointCount; ++i)
            {
                double factor = i * segmentLength;

                IPoint point = anchorPoint.Clone();
                m_vectorLogic.Translate(point, normal2, factor);

                Polyline.Append(point);
            }
        }
    }
}
