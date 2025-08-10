// (c) 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Cube3D : MathObject, ICube3D
    {
        private readonly IPointCreator m_pointCreator;
        private readonly Func<ICube3D> m_cubeFunc;

        public double SideLength { get; set; }

        public IPoint Center { get; }

        public IPoint Minimum =>
            m_pointCreator.Create(Center.X - SideLength / 2.0,
                Center.Y - SideLength / 2.0,
                Center.Z - SideLength / 2.0);

        public IPoint Maximum =>
            m_pointCreator.Create(Center.X + SideLength / 2.0,
                Center.Y + SideLength / 2.0,
                Center.Z + SideLength / 2.0);

        public Cube3D(IIdentity identity, IPointCreator pointCreator, Func<ICube3D> cubeFunc) : base(identity)
        {
            m_pointCreator = pointCreator;
            m_cubeFunc = cubeFunc;

            Center = m_pointCreator.Create();
            SideLength = 1;
        }

        /// <summary>
        /// Check whether this point is inside (Distance > 0.0) or outside (Distance <= 0.0)
        /// </summary>
        public double Distance(IPoint pos)
        {
            double d = 0.0; // outcode
            bool outside = false;
            var point = pos.Clone();

            for (int i = 0; i < 3; ++i)
            {
                double min = Center[i] - SideLength / 2.0;
                double max = Center[i] + SideLength / 2.0;
                double src = pos[i];

                min = src - min;
                max = max - src;

                if (min < 0)
                {
                    d = -min;
                    outside = true;
                    break;
                }

                if (max < 0)
                {
                    d = -max;
                    outside = true;
                    break;
                }

                if (min < max)
                {
                    point[i] = min;
                }
                else
                {
                    point[i] = max;
                }
            }

            if (!outside)
            {
                d = -point.Length2;
            }

            return d;
        }

        public object Clone()
        {
            var cube = m_cubeFunc();
            cube.Center.Set(Center);
            cube.SideLength = SideLength;
            return cube;
        }

        public void SetCenter(IPoint center)
        {
            Center.Set(center);
        }
    }
}
