// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Sphere3D : MathObject, ISphere3D
    {
        public IPoint Origin { get; set; }

        public double Radius { get; set; } = 1.0;

        public double MinZ { get; set; } = -1.0;

        public double MaxZ { get; set; } = 1.0;

        public double ThetaMax { get; set; } = 360.0;

        public Sphere3D(IIdentity identity, IPoint origin) : base(identity)
        {
            Origin = origin;
        }

        public double Distance(IPoint pos)
        {
            double d = 0.0; // outcode
            for (int i = 0; i < 3; ++i)
            {
                // translation with 'origin':
                double origin = Origin[i];
                double src = pos[i];
                double tmp = src - origin;
                d += tmp * tmp;
            }
            d = d - Radius * Radius; // < 0 means inside
            if (Radius < 0.0)
            {
                d *= -1.0;
            }
            return d;
        }
    }
}
