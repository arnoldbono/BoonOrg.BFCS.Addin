// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// Rectangle3D is a rectangle in three-dimensions.
    /// It has for corner points.
    /// </summary>
    internal sealed class Rectangle3D : MathObject, IRectangle3D
    {
        private readonly IPoint[] m_cornerPoints = new IPoint[4];

        public IPoint GetCornerPoint(int i) => m_cornerPoints[i];

        public Rectangle3D(IIdentity identity, IPointCreator pointCreator) : base(identity)
		{
            for (int i = 0; i < 4; ++i)
            {
                m_cornerPoints[i] = pointCreator.Create();
            }
        }

        public void Initialize(IPoint cornerPoint1, IPoint cornerPoint2, IPoint cornerPoint3, IPoint cornerPoint4)
        {
            m_cornerPoints[0].Set(cornerPoint1);
            m_cornerPoints[1].Set(cornerPoint2);
            m_cornerPoints[2].Set(cornerPoint3);
            m_cornerPoints[3].Set(cornerPoint4);
        }

        public override string ToString()
        {
            return $@"{Identification.Name}[{m_cornerPoints[0]},{m_cornerPoints[1]},{m_cornerPoints[2]},{m_cornerPoints[3]}]";
        }
    }
}
