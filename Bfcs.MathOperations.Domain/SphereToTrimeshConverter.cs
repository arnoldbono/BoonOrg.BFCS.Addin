// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class SphereToTrimeshConverter : ISphereToTrimeshConverter
    {
        private readonly IVectorCreator m_vectorCreator;
        private readonly IPointCreator m_pointCreator;
        private readonly Func<IRectangle3D> m_rectangeFunc;
        private readonly ITrimeshCreator m_trimeshCreator;

        public SphereToTrimeshConverter(IVectorCreator vectorCreator,
            IPointCreator pointCreator,
            Func<IRectangle3D> rectangeFunc,
            ITrimeshCreator trimeshCreator)
        {
            m_vectorCreator = vectorCreator;
            m_pointCreator = pointCreator;
            m_rectangeFunc = rectangeFunc;
            m_trimeshCreator = trimeshCreator;
        }

        public ITrimesh Convert(ISphere3D sphere, string name, int depth)
        {
            var radius = sphere.Radius;
            var origin = sphere.Origin;

            var corners = new IPoint[8];
            for (int i = 0; i < 8; ++i)
            {
                corners[i] = m_pointCreator.Create();
            }

            corners[0].Set( 1.0,  1.0,  1.0);
            corners[1].Set( 1.0, -1.0,  1.0);
            corners[2].Set( 1.0, -1.0, -1.0);
            corners[3].Set( 1.0,  1.0, -1.0);
            corners[4].Set(-1.0,  1.0,  1.0);
            corners[5].Set(-1.0, -1.0,  1.0);
            corners[6].Set(-1.0, -1.0, -1.0);
            corners[7].Set(-1.0,  1.0, -1.0);

            var faces = new IRectangle3D[6];
            for (int i = 0; i < 6; ++i)
            {
                faces[i] = m_rectangeFunc();
            }

            faces[0].Initialize(corners[0], corners[1], corners[2], corners[3]);
            faces[1].Initialize(corners[1], corners[5], corners[6], corners[2]);
            faces[2].Initialize(corners[5], corners[4], corners[7], corners[6]);
            faces[3].Initialize(corners[4], corners[0], corners[3], corners[7]);
            faces[4].Initialize(corners[1], corners[0], corners[4], corners[5]);
            faces[5].Initialize(corners[6], corners[7], corners[3], corners[2]);

            foreach (var face in faces)
            {
                SubdivideFace(face, radius, origin, 1, depth);
            }
  
            return m_trimeshCreator.Create(name);
        }

        private void SubdivideFace(IRectangle3D face, double radius, IPoint origin, int depth, int maxDepth)
        {
            var p1 = face.GetCornerPoint(0);
            var p2 = face.GetCornerPoint(1);
            var p3 = face.GetCornerPoint(2);
            var p4 = face.GetCornerPoint(3);

            SubdivideSquare(p1, p2, p3, p4, radius, origin, depth, maxDepth);
        }

        private void SubdivideSquare(IPoint p1, IPoint p2, IPoint p3, IPoint p4, double radius, IPoint origin, int depth, int maxDepth)
        {
            var n1 = m_vectorCreator.Create(p1.X, p1.Y, p1.Z);
            var n2 = m_vectorCreator.Create(p2.X, p2.Y, p2.Z);
            var n3 = m_vectorCreator.Create(p3.X, p3.Y, p3.Z);
            var n4 = m_vectorCreator.Create(p4.X, p4.Y, p4.Z);

            n1.Normalize();
            n2.Normalize();
            n3.Normalize();
            n4.Normalize();

            var pt1 = n1.Translate(origin, radius);
            var pt2 = n2.Translate(origin, radius);
            var pt3 = n3.Translate(origin, radius);
            var pt4 = n4.Translate(origin, radius);

            var i1 = m_trimeshCreator.AddVertex(pt1, n1);
            var i2 = m_trimeshCreator.AddVertex(pt2, n2);
            var i3 = m_trimeshCreator.AddVertex(pt3, n3);
            var i4 = m_trimeshCreator.AddVertex(pt4, n4);

            if (depth >= maxDepth)
            {
                m_trimeshCreator.AddTriangle(i1, i2, i3);
                m_trimeshCreator.AddTriangle(i1, i3, i4);
                return;
            }

            var p12 = m_pointCreator.Create(0.5 * (p1.X + p2.X), 0.5 * (p1.Y + p2.Y), 0.5 * (p1.Z + p2.Z));
            var p23 = m_pointCreator.Create(0.5 * (p2.X + p3.X), 0.5 * (p2.Y + p3.Y), 0.5 * (p2.Z + p3.Z));
            var p34 = m_pointCreator.Create(0.5 * (p3.X + p4.X), 0.5 * (p3.Y + p4.Y), 0.5 * (p3.Z + p4.Z));
            var p41 = m_pointCreator.Create(0.5 * (p4.X + p1.X), 0.5 * (p4.Y + p1.Y), 0.5 * (p4.Z + p1.Z));
            var pc = m_pointCreator.Create(0.25 * (p1.X + p2.X + p3.X + p4.X), 0.25 * (p1.Y + p2.Y + p3.Y + p4.Y), 0.25 * (p1.Z + p2.Z + p3.Z + p4.Z));

            SubdivideSquare(p1, p12, pc, p41, radius, origin, depth + 1, maxDepth);
            SubdivideSquare(p12, p2, p23, pc, radius, origin, depth + 1, maxDepth);
            SubdivideSquare(p41, pc, p34, p4, radius, origin, depth + 1, maxDepth);
            SubdivideSquare(pc, p23, p3, p34, radius, origin, depth + 1, maxDepth);
        }
    }
}
