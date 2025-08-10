// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Line3D : MathObject, ILine3D
    {
        private readonly IPoint[] m_endPoints;

        public Line3D(IIdentity identity, Func<IPoint> pointFunc) : base(identity)
        {
            m_endPoints = new IPoint[2] { pointFunc(), pointFunc() };
            m_endPoints[1].Set(1.0, 0.0, 0.0);
        }

        public void Set(IPoint point1, IPoint point2)
        {
            m_endPoints[0].Set(point1);
            m_endPoints[1].Set(point2);
        }

        public IPoint this[int i]
        {
            get => GetAt(i);
            set => SetAt(i, value);
        }

        public void SetAt(int i, IPoint point)
        {
            m_endPoints[i].Set(point);
        }

        public IPoint GetAt(int i)
        {
            return m_endPoints[i];
        }
    }
}
