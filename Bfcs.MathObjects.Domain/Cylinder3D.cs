// (c) 2016, 2017 Roland Boon

using System.Diagnostics;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Cylinder3D : MathObject, IDistance
    {
        private readonly INumberDouble m_radius;

        public Cylinder3D(IIdentity identity, IResolver resolver) : base(identity)
        {
            Origin = resolver.Resolve<IPoint3D>();
            Normal = resolver.Resolve<IVector3D>();
            m_radius = resolver.Resolve<INumberDouble>();

            Origin.Set(@"Origin", 0.0, 0.0, 0.0);

            Normal.Set(@"Normal", 0.0, 0.0, 1.0);

            m_radius.Set(@"Radius", 1.0);
        }

        public IPoint3D Origin { get; set; }

        public IVector3D Normal { get; set; }

        public double Radius
        {
            get { return m_radius.Value; }
            set { m_radius.Value = value; }
        }

        /// <summary>
        /// Check whether this point is inside (Distance > 0.0) or outside (Distance <= 0.0)
        /// </summary>
        public double Distance(IPoint pos)
        {
            double d = 0.0; // outcode
            double lambda = 0.0;
            for (int i = 0; i < 3; ++i)
            {
                double origin = Origin[i];
                double normal = Normal[i];
                double src = pos[i];
                // translation with 'origin':
                double tmp = src - origin;
                // inner product with 'normal':
                d += tmp * normal;
                // inner product 'normal.normal':
                lambda += normal * normal;
            }
            Debug.Assert(lambda > 0.0);
            lambda = d / lambda;
            d = 0.0;
            for (int i = 0; i < 3; ++i)
            {
                double origin = Origin[i];
                double normal = Normal[i];
                double src = pos[i];
                double tmp = origin + lambda * normal;
                d += src - tmp;
            }
            d = m_radius.Value * m_radius.Value - d;
            // d *= sign(radius)
            d *= m_radius.Value;
            return d;
        }
    }
}
