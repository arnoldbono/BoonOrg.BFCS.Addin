// (c) 2016, 2023 Roland Boon

using System;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    public class Triangle3D : ITriangle3D
    {
        private IPoint[] m_corners = new IPoint[3];
        private IVector[] m_normals = new IVector[3];

        public Triangle3D(IPoint corner1, IPoint corner2, IPoint corner3, IVector normal1, IVector normal2, IVector normal3)
        {
            m_corners[0] = corner1;
            m_corners[1] = corner2;
            m_corners[2] = corner3;
            m_normals[0] = normal1;
            m_normals[1] = normal2;
            m_normals[2] = normal3;
        }

        public Triangle3D(Func<IPoint> pointFunc, Func<IVector> vectorFunc)
        {
            m_corners[0] = pointFunc();
            m_corners[1] = pointFunc();
            m_corners[2] = pointFunc();
            m_normals[0] = vectorFunc();
            m_normals[1] = vectorFunc();
            m_normals[2] = vectorFunc();
        }

        public void SetCorner(int i, IPoint corner)
        {
            m_corners[i].Set(corner);
        }

        public void SetCorners(IPoint corner1, IPoint corner2, IPoint corner3)
        {
            m_corners[0].Set(corner1);
            m_corners[1].Set(corner2);
            m_corners[2].Set(corner3);
        }

        public void SetNormals(IVector normal1, IVector normal2, IVector normal3)
        {
            m_normals[0].Set(normal1);
            m_normals[1].Set(normal2);
            m_normals[2].Set(normal3);
        }

        public IPoint GetCorner(int i)
        {
            return m_corners[i];
        }

        public void SetNormal(int i, IVector normal)
        {
            m_normals[i].Set(normal);
        }

        public IVector GetNormal(int i)
        {
            return m_normals[i];
        }
    }
}
