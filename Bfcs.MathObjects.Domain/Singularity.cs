// (c) 2017, 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

using Mapack;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Singularity : MathObject, ISingularity
    {
        public const string MatrixName = @"Jacobian";

        private readonly IPointCreator m_pointCreator;
        private readonly IVectorCreator m_vectorCreator;

        private IPoint m_location;
        private IMatrix3D m_jacobian;
        private IVector[] m_eigenVectors;

        public IPoint Location => m_location;

        public IMatrix3D Jacobian => m_jacobian;

        public Singularity(IIdentity identity,
            IPointCreator pointCreator,
            IVectorCreator vectorCreator,
            IResolver resolver) : base(identity)
        {
            m_pointCreator = pointCreator;
            m_vectorCreator = vectorCreator;

            m_location = m_pointCreator.Create();

            m_jacobian = resolver.Resolve<IMatrix3D>();
            m_jacobian.Identification.Rename(MatrixName);
            Identification.Adopt(m_jacobian);

            m_eigenVectors = new IVector[3]
            {
                vectorCreator.Create(),
                vectorCreator.Create(),
                vectorCreator.Create()
            };
        }

        public void SetLocation(IPoint location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location));
            }

            m_location.Set(location);
        }

        public void SetJacobian(IMatrix3D jacobian)
        {
            if (jacobian == null)
            {
                throw new ArgumentNullException(nameof(jacobian));
            }

            m_jacobian.Set(jacobian);
        }

        public IVector GetEigenvector(int index)
        {
            if (index < 0 || index >= m_eigenVectors.Length)
            {
                throw new IndexOutOfRangeException(nameof(index));
            }

            return m_eigenVectors[index];
        }

        public void SetEigenvector(int index, IVector eigenvector)
        {
            if (index < 0 || index >= m_eigenVectors.Length)
            {
                throw new IndexOutOfRangeException(nameof(index));
            }

            if (eigenvector == null)
            {
                throw new InvalidOperationException(nameof(eigenvector));
            }

            m_eigenVectors[index].Set(eigenvector);
        }

        public void EstimateEigenvectors(IVectorField vectorField,
            IPoint location,
            double stepSize,
            IIdentifiableContainer container,
            bool normalize)
        {
            SetLocation(location);

            ComputeJacobian(vectorField, stepSize, location, m_jacobian, container);

            ComputeEigenvectors(m_jacobian, m_eigenVectors, normalize);
        }

        public void ComputeEigenvectors(IMatrix3D jacobian, IPoint location, bool normalize)
        {
            SetLocation(location);

            SetJacobian(jacobian);

            ComputeEigenvectors(m_jacobian, m_eigenVectors, normalize);
        }

        private void ComputeJacobian(IVectorField vectorField,
            double stepSize,
            IPoint location,
            IMatrix3D matrix,
            IIdentifiableContainer container)
        {
            if (stepSize <= 0.0)
            {
                stepSize = 0.001;
            }

            var vectorPosL = m_pointCreator.Create();
            var positions = new IVector[2] { m_vectorCreator.Create(), m_vectorCreator.Create() };

            double stepSize2 = stepSize * 2.0;
            double inverseStepSize2 = 1.0 / stepSize2;
            for (int k = 0; k < 3; ++k)
            {
                double step = -stepSize;
                for (int row = 0; row < 2; ++row)
                {
                    for (int index = 0; index < 3; ++index)
                    {
                        double value = location.GetAt(index);
                        if (index == k)
                        {
                            value += step;
                        }
                        vectorPosL[index] = value;
                    }
                    positions[row].Set(vectorField.Evaluate(vectorPosL, container));
                    step = stepSize;
                }
                for (int theIndex = 0; theIndex < 3; ++theIndex)
                {
                    matrix.GetColumn(theIndex).SetAt(k, (positions[1][theIndex] - positions[0][theIndex]) * inverseStepSize2);
                }
            }
        }

        private void ComputeEigenvectors(IMatrix3D jacobian,
            IVector[] eigenvectors,
            bool normalize)
        {
            Matrix matrix = MapMatrix(jacobian);
            var eigen = new EigenvalueDecomposition(matrix);
            matrix = eigen.EigenvectorMatrix;
            for (int i = 0; i < 3; ++i)
            {
                var eigenVector = m_vectorCreator.Create();
                GetColumn(matrix, i, eigenVector);
                if (normalize)
                {
                    eigenVector.Normalize();
                }
                eigenvectors[i].Set(eigenVector);
            }
        }

        private static Matrix MapMatrix(IMatrix3D matrix)
        {
            var m = new Matrix(3, 3);
            for (int column = 0; column < 3; ++column)
            {
                for (int row = 0; row < 3; ++row)
                {
                    m[row, column] = matrix[row, column];
                }
            }
            return m;
        }

        private static void GetColumn(Matrix matrix, int column, IVector columnVector)
        {
            for (int row = 0; row < 3; ++row)
            {
                columnVector[row] = matrix[row, column];
            }
        }
    }
}