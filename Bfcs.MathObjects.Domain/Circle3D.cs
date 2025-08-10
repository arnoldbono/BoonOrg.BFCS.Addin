// (c) 2016, 2017, 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// Circle3D is a circle in three-dimensions.
    /// It has an origin, normal, and radius.
    /// </summary>
    internal sealed class Circle3D : MathObject, ICircle3D
	{
        private readonly IPoint m_origin;
        private readonly IVector m_normal;

        public IPoint Center => m_origin;

        public IVector Normal => m_normal;

        public double Radius { get; set; }

        public bool Disk { get; set; }

        public double Circumference => ComputeCircumference(Radius);

        public Circle3D(IIdentity identity, IPointCreator pointCreator, IVectorCreator vectorCreator) : base(identity)
		{
            m_origin = pointCreator.Create();
            m_normal = vectorCreator.Create();
            Radius = 1.0;
		}

        public void Initialize(IPoint origin, IVector normal, double radius, bool disk = false)
        {
            m_origin.Set(origin);
            m_normal.Set(normal);
            Radius = radius;
        }

        /// <summary>
        /// Compute the circumference.
        /// </summary>
        /// <param name="radius">The radius of the circle.</param>
        /// <returns>The circumference.</returns>
        public static double ComputeCircumference(double radius)
        {
            return 2.0 * Math.PI * radius;
        }

        public override string ToString()
        {
            return $@"{Identification.Name}({m_origin},{m_normal},Radius({Radius}))";
        }
    }
}
