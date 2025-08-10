// (c) 2017 Roland Boon

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Registrations.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.Expressions.UnitTests
{
    [TestClass]
    public class EVector3DTests
    {
        private IResolver m_resolver;

        [TestInitialize]
        public void TestInitialize()
        {
            m_resolver = Resolver.Instance();
        }

        [TestMethod]
        public void EVector3DTest_ParseEvaluate1()
        {
            // Arrange
            var vectorfield = m_resolver.Resolve<IEVector3D>();

            string parameters = "[3 * (y - x), -x * z + 26.5 * x - y, x * y - z]";

            var z = 25.5;
            var x = Math.Sqrt(z);
            var y = x;

            var container = m_resolver.Resolve<IIdentifiableContainer>();
            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var point = pointCreator.Create(x, y, z);

            // Act
            bool parsed = vectorfield.Parse(parameters);
            IVector vector = vectorfield.Evaluate(point, container);

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(vector);
            Assert.IsTrue(vector[0].IsAlmostZero());
            Assert.IsTrue(vector[1].IsAlmostZero());
            Assert.IsTrue(vector[2].IsAlmostZero());
        }

        [TestMethod]
        public void EVector3DTest_ParseEvaluate2()
        {
            // Arrange
            var vectorfield = m_resolver.Resolve<IEVector3D>();

            string parameters = "[3 * (y - x), -x * z + 26.5 * x - y, x * y - z]";

            var z = 25.5;
            var x = -Math.Sqrt(z);
            var y = x;

            var container = m_resolver.Resolve<IIdentifiableContainer>();
            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var point = pointCreator.Create(x, y, z);

            // Act
            bool parsed = vectorfield.Parse(parameters);
            IVector vector = vectorfield.Evaluate(point, container);

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(vector);
            Assert.IsTrue(vector[0].IsAlmostZero());
            Assert.IsTrue(vector[1].IsAlmostZero());
            Assert.IsTrue(vector[2].IsAlmostZero());
        }


        [TestMethod]
        public void EVector3DTest_ParseEvaluate3()
        {
            // Arrange
            var vectorfield = m_resolver.Resolve<IEVector3D>();

            string parameters = "[mu1 x + y + x^2, mu2 + z + c x^2, -0.5 mu1 z - x z]";

            var mu1 = m_resolver.Resolve<IExpression>();
            mu1.Identification.Rename("mu1");
            mu1.Set(0.15);

            var mu2 = m_resolver.Resolve<IExpression>();
            mu2.Identification.Rename("mu2");
            mu2.Set(-0.01);

            var c = m_resolver.Resolve<IExpression>();
            c.Identification.Rename("c");
            c.Set(1);

            var container = m_resolver.Resolve<IIdentifiableContainer>();
            container.Add(mu1);
            container.Add(mu2);
            container.Add(c);

            // Singularities
            // z = 0 or x = -0.5 mu1
            // z = 0 => x = +/- sqrt(-mu2 / c) and y = -/+ mu1 sqrt(-mu2 / c) + mu2 / c
            // x = -0.5 mu1 => z = -mu2 - c 0.25 mu1^2 and y = 0.25 mu1^2

            var cp1 = m_resolver.Resolve<IEPoint3D>();
            cp1[0].Set(@"sqrt(-mu2 / c)");
            cp1[1].Set(@"-mu1 sqrt(-mu2 / c) + (mu2 / c)");
            cp1[2].Set(@"0");

            var cp2 = m_resolver.Resolve<IEPoint3D>();
            cp2[0].Set(@"-sqrt(-mu2 / c)");
            cp2[1].Set(@"mu1 sqrt(-mu2 / c) + (mu2 / c)");
            cp2[2].Set(@"0");

            var cp3 = m_resolver.Resolve<IEPoint3D>();
            cp3[0].Set(@"-0.5 mu1");
            cp3[1].Set(@"0.25 mu1^2");
            cp3[2].Set(@"-mu2 - c 0.25 mu1^2");

            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var point1 = pointCreator.Create(cp1.GetValues(container));
            var point2 = pointCreator.Create(cp2.GetValues(container));
            var point3 = pointCreator.Create(cp3.GetValues(container));

            // Act
            bool parsed = vectorfield.Parse(parameters);
            IVector vector1 = vectorfield.Evaluate(point1, container);
            IVector vector2 = vectorfield.Evaluate(point2, container);
            IVector vector3 = vectorfield.Evaluate(point3, container);

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(vector1);
            Assert.IsNotNull(vector2);
            Assert.IsNotNull(vector3);
            Assert.IsTrue(vector1[0].IsAlmostZero());
            Assert.IsTrue(vector1[1].IsAlmostZero());
            Assert.IsTrue(vector1[2].IsAlmostZero());
            Assert.IsTrue(vector2[0].IsAlmostZero());
            Assert.IsTrue(vector2[1].IsAlmostZero());
            Assert.IsTrue(vector2[2].IsAlmostZero());
            Assert.IsTrue(vector3[0].IsAlmostZero());
            Assert.IsTrue(vector3[1].IsAlmostZero());
            Assert.IsTrue(vector3[2].IsAlmostZero());
        }
    }
}
