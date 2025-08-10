// (c) 2017, 2023 Roland Boon

using System;

using BoonOrg.Geometry;

using Bfcs.MathObjects.Creators;

namespace Bfcs.MathObjects.Domain.Creators
{
    internal sealed class Point3DCreator : IPoint3DCreator
    {
        private readonly Func<IPoint3D> m_pointFunc;

        public Point3DCreator(Func<IPoint3D> pointFunc)
        {
            m_pointFunc = pointFunc;
        }

        public IPoint3D Create()
        {
            return m_pointFunc();
        }

        public IPoint3D Create(double x, double y, double z)
        {
            var point = m_pointFunc();
            point.Set(x, y, z);
            return point;
        }

        public IPoint3D Create(string name, double x, double y, double z)
        {
            var point = m_pointFunc();
            point.Set(name, x, y, z);
            return point;
        }

        public IPoint3D Create(string name, IPoint point)
        {
            var retval = m_pointFunc();
            retval.Set(point, name);
            return retval;
        }
    }
}
