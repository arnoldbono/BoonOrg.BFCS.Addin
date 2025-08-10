// (c) 2016, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Plane3D : MathObject, IPlane3D, IDistance
    {
        private readonly IVectorLogic m_vectorLogic;
        private IPoint m_origin;
        private IVector m_base1;
        private IVector m_base2;
        private IVector m_normal;

        public Plane3D(IIdentity identity,
            Func<IVector> vectorFunc,
            Func<IPoint> pointFunc,
            IVectorLogic vectorLogic) : base(identity)
        {
            m_vectorLogic = vectorLogic;

            m_origin = pointFunc();
            m_base1 = vectorFunc();
            m_base2 = vectorFunc();

            m_origin.Set(0, 0, 0);
            m_base1.Set(1, 0, 0);
            m_base2.Set(0, 1, 0);
            Normal = ComputeNormal();
        }

        public IPoint Origin
        {
            get => m_origin;
            set
            {
                if (ReferenceEquals(m_origin, value))
                {
                    return;
                }

                m_origin = value;
            }
        }

        public IVector Base1
        {
            get => m_base1;
            set
            {
                if (ReferenceEquals(m_base1, value))
                {
                    return;
                }

                m_base1 = value;
                m_normal = ComputeNormal();
            }
        }

        public IVector Base2
        {
            get => m_base2;
            set
            {
                if (ReferenceEquals(m_base2, value))
                {
                    return;
                }

                m_base2 = value;
                m_normal = ComputeNormal();
            }
        }

        public IVector Normal
        {
            get => m_normal;
            set
            {
                if (ReferenceEquals(m_normal, value))
                {
                    return;
                }

                m_normal = value;
                
                m_vectorLogic.ComputeSpanVectors(m_normal, Base1, out var span1, out var span2);

                Base1.Set(span1);
                Base2.Set(span2);
            }
        }

        private IVector ComputeNormal()
        {
            return m_vectorLogic.GetCrossProduct(Base1, Base2);
        }

        public double Distance(IPoint position)
        {
            // Boundary: (pos - location) . normal = 0
            double d = 0.0; // outcode
            var normal = Normal;
            var origin = Origin;
            for (int i = 0; i < 3; ++i)
            {
                d += (position[i] - origin[i]) * normal[i];
            }
            return d;
        }
    }
}
