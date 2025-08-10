// (c) 2016 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Point3D : MathObject, IPoint3D
    {
        private readonly IPoint m_coordinates;

        public double this[int i]
        {
            get { return GetAt(i); }
            set { SetAt(i, value); }
        }

        public Point3D(IIdentity identity, IResolver resolver) : base(identity)
        {
            m_coordinates = resolver.Resolve<IPoint>();
        }

        public void Set(IPoint point, string name)
        {
            Identification.Rename(name);
            for (int i = 0; i < 3; ++i)
            {
                m_coordinates[i] = point[i];
            }
        }

        public void Set(double x, double y, double z)
        {
            m_coordinates[0] = x;
            m_coordinates[1] = y;
            m_coordinates[2] = z;
        }

        public void Set(string name, double x, double y, double z)
        {
            Identification.Rename(name);
            m_coordinates[0] = x;
            m_coordinates[1] = y;
            m_coordinates[2] = z;
        }

        public void Set(IPoint3D point)
        {
            for (int i = 0; i < 3; ++i)
            {
                m_coordinates[i] = point[i];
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

        public IPoint ToPoint(IIdentifiableContainer container)
        {
            return m_coordinates;
        }

        public IPoint ToPoint()
        {
            return m_coordinates;
        }
    }
}
