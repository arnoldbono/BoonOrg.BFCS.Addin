// (c) 2017 Roland Boon

using Microsoft.VisualStudio.TestTools.UnitTesting;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Registrations.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.Expressions.UnitTests
{
    [TestClass]
    public class EigenvectorTests
    {
        private IResolver m_resolver;

        [TestInitialize]
        public void TestInitialize()
        {
            m_resolver = Resolver.Instance();
        }

        [TestMethod]
        public void EigenvectorTest_ComputeEigenvectorsForFocusOnWall_Success()
        {
            // Arrange
            var jacobian = m_resolver.Resolve<IEMatrix3D>();

            string parameters = "[ [ mu1 + 2 x, 2 c x, -z], [1, 0, 0], [ 0, 1, -.5 mu1 - x] ]";

            var focusOnWall = m_resolver.Resolve<IEPoint3D>();
            focusOnWall[0].Set(@"-sqrt(-mu2 / c)");
            focusOnWall[1].Set(@"mu1 sqrt(-mu2 / c) + (mu2 / c)");
            focusOnWall[2].Set(@"0");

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

            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var pointFocusOnWall = pointCreator.Create(focusOnWall.GetValues(container));

            var singularity = m_resolver.Resolve<ISingularity>();

            // Act
            bool parsed = jacobian.Parse(parameters);
            singularity.ComputeEigenvectors(jacobian.GetMatrix(pointFocusOnWall, container), pointFocusOnWall);

            IVector eigenvector0 = singularity.GetEigenvector(0);
            IVector eigenvector1 = singularity.GetEigenvector(1);
            IVector eigenvector2 = singularity.GetEigenvector(2);

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(eigenvector0);
            Assert.IsNotNull(eigenvector1);
            Assert.IsNotNull(eigenvector2);
        }

        [TestMethod]
        public void EigenvectorTest_ComputeEigenvectorsForSimpleMatrix_Success()
        {
            // Arrange
            var matrix = m_resolver.Resolve<IEMatrix3D>();

            string parameters = "[ [ 1, 0, 0], [0, 1, 0], [ 0, 0, 1] ]";

            var container = m_resolver.Resolve<IIdentifiableContainer>();

            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var pointOrigin = pointCreator.Create(0, 0, 0);

            var singularity = m_resolver.Resolve<ISingularity>();

            // Act
            bool parsed = matrix.Parse(parameters);
            singularity.ComputeEigenvectors(matrix.GetMatrix(pointOrigin, container), pointOrigin);

            IVector eigenvector0 = singularity.GetEigenvector(0);
            IVector eigenvector1 = singularity.GetEigenvector(1);
            IVector eigenvector2 = singularity.GetEigenvector(2);

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(eigenvector0);
            Assert.IsNotNull(eigenvector1);
            Assert.IsNotNull(eigenvector2);
            Assert.IsTrue((1 - eigenvector0[0]).IsAlmostZero());
            Assert.IsTrue(eigenvector0[1].IsAlmostZero());
            Assert.IsTrue(eigenvector0[2].IsAlmostZero());
            Assert.IsTrue(eigenvector1[0].IsAlmostZero());
            Assert.IsTrue((1 - eigenvector1[1]).IsAlmostZero());
            Assert.IsTrue(eigenvector1[2].IsAlmostZero());
            Assert.IsTrue(eigenvector2[0].IsAlmostZero());
            Assert.IsTrue(eigenvector2[1].IsAlmostZero());
            Assert.IsTrue((1 - eigenvector2[2]).IsAlmostZero());
        }

        [TestMethod]
        public void EigenvectorTest_ComputeEigenvectorsForMatrix_Success()
        {
            // Arrange
            var matrix = m_resolver.Resolve<IEMatrix3D>();

            string parameters = "[ [ 1, 6, -1], [2, -1, -2], [ 1, 0, -1] ]";

            var container = m_resolver.Resolve<IIdentifiableContainer>();

            var pointCreator = m_resolver.Resolve<IPointCreator>();
            var vectorCreator = m_resolver.Resolve<IVectorCreator>();
            var pointOrigin = pointCreator.Create(0, 0, 0);

            var singularity = m_resolver.Resolve<ISingularity>();

            var vectorLogic = m_resolver.Resolve<IVectorLogic>();

            // Act
            bool parsed = matrix.Parse(parameters);
            IMatrix3D m = matrix.GetMatrix(null, container);
            singularity.ComputeEigenvectors(m, pointOrigin, false);

            IVector eigenvector0 = singularity.GetEigenvector(0);
            IVector eigenvector1 = singularity.GetEigenvector(1);
            IVector eigenvector2 = singularity.GetEigenvector(2);

            IVector vector0 = vectorCreator.Create(-2, -3, 2);
            IVector vector1 = vectorCreator.Create(-1, -6, 13);
            IVector vector2 = vectorCreator.Create(-1, 2, 1);

            IVector[] vectors = new IVector[3] { vector0, vector1, vector2 };

            // Assert
            Assert.IsTrue(parsed);
            Assert.IsNotNull(eigenvector0);
            Assert.IsNotNull(eigenvector1);
            Assert.IsNotNull(eigenvector2);

            Assert.IsTrue(HasParallelVector(eigenvector0, vectors, vectorLogic));
            Assert.IsTrue(HasParallelVector(eigenvector1, vectors, vectorLogic));
            Assert.IsTrue(HasParallelVector(eigenvector2, vectors, vectorLogic));
        }

        private bool HasParallelVector(IVector vector, IVector[] vectors, IVectorLogic vectorLogic)
        {
            double minimum = double.MaxValue;
            foreach (IVector v in vectors)
            {
                double l2 = vectorLogic.GetCrossProduct(v, vector).Length2;
                if (l2 < minimum)
                {
                    minimum = l2;
                }
            }
            return minimum.IsAlmostZero();
        }
    }
}