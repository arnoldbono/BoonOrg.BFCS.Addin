// (c) 2016, 2017 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
	/// <summary>
	/// A 3D matrix.
	/// </summary>
    internal sealed class Matrix3D : MathObject, IMatrix3D
	{
        private readonly IVector[] m_columns = new IVector[3];
        private readonly IVectorCreator m_vectorCreator;

        public Matrix3D(IIdentity identity, IVectorCreator vectorCreator) : base(identity)
		{
            m_vectorCreator = vectorCreator;

            for (int column = 0; column < 3; ++column)
            {
                m_columns[column] = vectorCreator.Create();
            }
        }

        public void Zero()
		{
			Assign(0);
		}

		public double this[int row, int column]
		{
			get { return GetColumn(column).GetAt(row); }
			set { GetColumn(column).SetAt(row, value); }
		}

        public IVector this[int column]
		{
			get { return GetColumn(column); }
			set { SetColumn(column, value); }
		}

        public void Assign(double d)
		{
            for (int column = 0; column < 3; ++column)
            {
                m_columns[column].Assign(d);
            }
		}

        public void SetColumn(int column, IVector v)
        {
            m_columns[column].Set(v);
        }

        public IVector GetColumn(int column)
		{
			return m_columns[column];
		}

        public void Set(IMatrix3D matrix)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException(nameof(matrix));
            }

            for (int column = 0; column < 3; ++column)
            {
                SetColumn(column, matrix.GetColumn(column));
            }
        }

        public void SetAt(int row, int column, double d)
		{
			GetColumn(column).SetAt(row, d);
		}

		public double GetAt(int row, int column)
		{
			return GetColumn(column).GetAt(row);
		}

		public void Identity() 
		{
			Assign(0.0);
            for (int column = 0; column < 3; ++column)
            {
                SetAt(column, column, 1.0);
            }
		}

        public IVector Multiply(IVector v)
		{
			var retval = m_vectorCreator.Create();
			for (int row = 0; row < 3; ++row)
			{
				for (int column = 0; column < 3; ++column)
				{
					retval[row] += this[row, column] * v[column];
				}
			}
			return retval;
		}

        public static IMatrix3D Rotation(IResolver resolver, int axis, double angle)
        {
            double cosa = Math.Cos(angle);
            double sina = Math.Sin(angle);
            var matrix = resolver.Resolve<IMatrix3D>();
            switch (axis)
            {
                case 0:
                    matrix[0, 0] = 1.0;
                    matrix[0, 1] = 0.0;
                    matrix[0, 2] = 0.0;
                    matrix[1, 0] = 0.0;
                    matrix[1, 1] = cosa;
                    matrix[1, 2] = sina;
                    matrix[2, 0] = 0.0;
                    matrix[2, 1] = -sina;
                    matrix[2, 2] = cosa;
                    break;
                case 1:
                    matrix[0, 0] = cosa;
                    matrix[0, 1] = 0.0;
                    matrix[0, 2] = sina;
                    matrix[1, 0] = 0.0;
                    matrix[1, 1] = 1.0;
                    matrix[1, 2] = 0.0;
                    matrix[2, 0] = -sina;
                    matrix[2, 1] = 0.0;
                    matrix[2, 2] = cosa;
                    break;
                case 2:
                    matrix[0, 0] = cosa;
                    matrix[0, 1] = sina;
                    matrix[0, 2] = 0.0;
                    matrix[1, 0] = -sina;
                    matrix[1, 1] = cosa;
                    matrix[1, 2] = 0.0;
                    matrix[2, 0] = 0.0;
                    matrix[2, 1] = 0.0;
                    matrix[2, 2] = 1.0;
                    break;
            }
            return matrix;
        }

        public static IVector Rotate(IResolver resolver, IVector v, int axis, double angle)
        {
            IVector retval = Rotation(resolver, axis, angle).Multiply(v);
            for (int i = 0; i < 3; ++i)
            {
                if (Math.Abs(retval[i]) < 1.0e-15) retval[i] = 0.0;
            }
            return retval;
        }
    }
}
