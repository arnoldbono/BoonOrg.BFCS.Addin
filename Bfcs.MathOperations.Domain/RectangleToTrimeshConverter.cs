// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class RectangleToTrimeshConverter : IRectangleToTrimeshConverter
    {
        private readonly Func<ITrimeshCreator> m_trimeshCreatorFunc;
        private readonly ITriangleCreator m_triangleCreator;
        private readonly IVectorLogic m_vectorLogic;

        public RectangleToTrimeshConverter(Func<ITrimeshCreator> trimeshCreatorFunc,
            ITriangleCreator triangleCreator,
            IVectorLogic vectorLogic)
        {
            m_trimeshCreatorFunc = trimeshCreatorFunc;
            m_triangleCreator = triangleCreator;
            m_vectorLogic = vectorLogic;
        }

        public ITrimesh Transform(IRectangle3D rectangle, string name)
        {
            var triangles = new List<ITriangle>();

            var p1 = rectangle.GetCornerPoint(0);
            var p2 = rectangle.GetCornerPoint(1);
            var p3 = rectangle.GetCornerPoint(2);
            var p4 = rectangle.GetCornerPoint(3);

            triangles.Add(m_triangleCreator.Create(p1, p2, p3));
            triangles.Add(m_triangleCreator.Create(p3, p2, p4));

            return m_trimeshCreatorFunc().Create(triangles, name);
        }

        public ITrimesh Transform(IRectangle3D rectangle, int count, string name)
        {
            var cp1 = rectangle.GetCornerPoint(0);
            var cp2 = rectangle.GetCornerPoint(1);
            var cp3 = rectangle.GetCornerPoint(3);

            var span1 = m_vectorLogic.Subtract(cp2, cp1);
            var span2 = m_vectorLogic.Subtract(cp3, cp1);

            var trimeshCreator = m_trimeshCreatorFunc();

            for (int i = 0; i < count; ++i)
            {
                for (int j = 0; j < count; ++j)
                {
                    trimeshCreator.AddVertex(m_vectorLogic.Span(cp1, i / (double)(count - 1), j / (double)(count - 1), span1, span2));
                }
            }

            for (int i = 1; i < count; ++i)
            {
                for (int j = 1; j < count; ++j)
                {
                    var p1 = i - 1 + (j - 1) * count;
                    var p2 = p1 + 1;
                    var p3 = p1 + count;
                    var p4 = p3 + 1;

                    trimeshCreator.AddTriangle(p1, p2, p3);
                    trimeshCreator.AddTriangle(p3, p2, p4);
                }
            }

            return trimeshCreator.Create(name);
        }
    }
}
