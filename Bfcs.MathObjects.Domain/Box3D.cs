// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Box3D : MathObject, IBox3D
    {
        private readonly IPointCreator m_creator;

        public IPoint Minimum { get; }

        public IPoint Maximum { get; }

        public IPoint Center =>
            m_creator.Create((Maximum.X + Minimum.X) / 2.0,
                (Maximum.Y + Minimum.Y) / 2.0,
                (Maximum.Z + Minimum.Z) / 2.0);

        public Box3D(IIdentity identity, IPointCreator creator) : base(identity)
        {
            m_creator = creator;

            Minimum = m_creator.Create(-1, -1, -1);
            Maximum = m_creator.Create(1, 1, 1);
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
                double min = Minimum[i];
                double max = Maximum[i];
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
    }
}
