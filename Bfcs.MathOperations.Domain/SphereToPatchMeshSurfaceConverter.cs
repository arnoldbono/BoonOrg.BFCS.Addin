// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;
using BoonOrg.Geometry.Creators;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class SphereToPatchMeshSurfaceConverter : ISphereToPatchMeshSurfaceConverter
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly IVectorCreator m_vectorCreator;
        private readonly IPointCreator m_pointCreator;
        private readonly Func<IRectangle3D> m_rectangeFunc;
        private readonly Func<IPatchMesh> m_patchMeshFunc;
        private readonly IBezierCurve m_bezierCurve;

        public SphereToPatchMeshSurfaceConverter(IVectorLogic vectorLogic,
            IVectorCreator vectorCreator,
            IPointCreator pointCreator,
            Func<IRectangle3D> rectangeFunc,
            Func<IPatchMesh> patchMeshFunc,
            IBezierCurve bezierCurve)
        {
            m_vectorLogic = vectorLogic;
            m_vectorCreator = vectorCreator;
            m_pointCreator = pointCreator;
            m_rectangeFunc = rectangeFunc;
            m_patchMeshFunc = patchMeshFunc;
            m_bezierCurve = bezierCurve;
        }

        public void Convert(ISphere3D sphere, IPatchMeshSurface surface)
        {
            var radius = sphere.Radius;
            var origin = sphere.Origin;
            var length = Math.Sqrt(0.5) * radius;

            var corners = new IPoint[8];
            for (int i = 0; i < 8; ++i)
            {
                corners[i] = m_pointCreator.Create();
            }

            corners[0].Set(length, length, length);
            corners[1].Set(length, -length, length);
            corners[2].Set(length, -length, -length);
            corners[3].Set(length, length, -length);
            corners[4].Set(-length, length, length);
            corners[5].Set(-length, -length, length);
            corners[6].Set(-length, -length, -length);
            corners[7].Set(-length, length, -length);

            var translation = m_vectorCreator.Create(origin.X, origin.Y, origin.Z);
            for (int i = 0; i < 8; ++i)
            {
                m_vectorLogic.Translate(corners[i], translation, radius);
            }

            var faces = new IRectangle3D[6];
            for (int i = 0; i < 6; ++i)
            {
                faces[i] = m_rectangeFunc();
            }

            faces[0].Initialize(corners[0], corners[1], corners[2], corners[3]);
            faces[1].Initialize(corners[5], corners[1], corners[2], corners[6]);
            faces[2].Initialize(corners[4], corners[5], corners[6], corners[7]);
            faces[3].Initialize(corners[0], corners[4], corners[7], corners[3]);
            faces[4].Initialize(corners[0], corners[1], corners[5], corners[4]);
            faces[5].Initialize(corners[7], corners[6], corners[2], corners[3]);

            foreach (var face in faces)
            {
                surface.Add(FaceToPatchMesh(face, radius, origin));
            }
        }

        private IPatchMesh FaceToPatchMesh(IRectangle3D face, double radius, IPoint origin)
        {
            var corner0 = face.GetCornerPoint(0);
            var corner1 = face.GetCornerPoint(1);
            var corner2 = face.GetCornerPoint(2);
            var corner3 = face.GetCornerPoint(3);

            var fractions = new double[4] { 0.0, 1.0 / 3.0, 2.0 / 3.0, 1.0 };

            var patchMesh = m_patchMeshFunc();
            patchMesh.Initialize();

            var points = new IPoint[4];
            for (int j = 0; j < 4; ++j)
            {
                points[j] = m_pointCreator.Create();
            }

            var normal = m_vectorCreator.Create();

            var translation = m_vectorCreator.Create(origin.X, origin.Y, origin.Z);

            for (int i = 0; i < 4; ++i)
            {
                var fractionI = fractions[i];

                for (int j = 0; j < 4; ++j)
                {
                    var fractionJ = fractions[j];

                    for (var k = 0; k < 3; ++k)
                    {
                        var p1 = corner0.GetAt(k) + fractionI * (corner1.GetAt(k) - corner0.GetAt(k));
                        var p2 = corner3.GetAt(k) + fractionI * (corner2.GetAt(k) - corner3.GetAt(k));
                        normal.SetAt(k, p1 + fractionJ * (p2 - p1));
                    }

                    m_vectorLogic.Translate(normal, translation, -1);
                    normal.Normalize();

                    points[j].Set(translation);
                    m_vectorLogic.Translate(points[j], normal, radius);
                }

                m_bezierCurve.SetPointsToControlPoints(points[0], points[1], points[2], points[3]);

                for (int j = 0; j < 4; ++j)
                {
                    patchMesh.GetControlPoint(j, i).Set(m_bezierCurve.GetControlPoint(j));
                }
            }

            return patchMesh;
        }
    }
}
