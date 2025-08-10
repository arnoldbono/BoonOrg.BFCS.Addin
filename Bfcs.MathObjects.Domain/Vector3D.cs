// (c) 2016 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Vector3D : MathObject, IVector3D
    {
        private readonly IVector m_coordinates;

        public double this[int i]
        {
            get { return GetAt(i); }
            set { SetAt(i, value); }
        }

        public Vector3D(IIdentity identity, IResolver resolver) : base(identity)
        {
            m_coordinates = resolver.Resolve<IVector>();
            for (int i = 0; i < 3; ++i)
            {
                m_coordinates[i] = 0.0;
            }
        }

        public void Set(string name, double x, double y, double z)
        {
            Identification.Rename(name);
            m_coordinates[0] = x;
            m_coordinates[1] = y;
            m_coordinates[2] = z;
        }

        public void Set(double x, double y, double z)
        {
            Set(string.Empty, x, y, z);
        }

        public void Set(IVector3D vector)
        {
            for (int i = 0; i < 3; ++i)
            {
                m_coordinates[i] = vector[i];
            }
        }

        public void Set(IPoint point)
        {
            for (int i = 0; i < 3; ++i)
            {
                m_coordinates[i] = point[i];
            }
        }

        public void SetAt(int i, double d)
        {
            m_coordinates[i] = d;
        }

        public double GetAt(int i)
        {
            return m_coordinates[i];
        }
        
        public IVector ToVector(IIdentifiableContainer container)
        {
            return m_coordinates;
        }

        public IVector ToVector()
        {
            return m_coordinates;
        }
    }
}
