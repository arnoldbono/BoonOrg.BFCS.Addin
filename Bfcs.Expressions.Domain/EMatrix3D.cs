// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.Expressions.Domain
{
    /// <summary>
    /// A matrix with entries that are expressions which can depent on the location [X, Y, Z].
    /// </summary>
    internal sealed class EMatrix3D : IEMatrix3D
	{
        private readonly Func<IMatrix3D> m_matrixFunc;

        private readonly IEVector3D[] m_columns = new IEVector3D[3];
        private readonly IIdentity m_identity;

        public IIdentity Identification => m_identity;

        public EMatrix3D(Func<IEVector3D> vectorFunc,
            Func<IMatrix3D> matrixFunc,
            IIdentity identity)
		{
            m_matrixFunc = matrixFunc;

            for (int column = 0; column < 3; ++column)
			{
                m_columns[column] = vectorFunc();
			}

            m_identity = identity;
        }

        public IMatrix3D GetMatrix(IPoint location, IIdentifiableContainer container)
        {
            var matrix = m_matrixFunc();

            for (int column = 0; column < 3; ++column)
            {
                IEVector3D vector = m_columns[column];

                for (int row = 0; row < 3; ++row)
                {
                    if (!vector.GetValue(location, container, row, out double value))
                    {
                        return null;
                    }

                    matrix[row, column] = value;
                }
            }
            return matrix;
        }

        public IEVector3D GetColumn(int column)
		{
			return m_columns[column];
		}

        public void SetColumn(int column, IEVector3D vector)
		{
            m_columns[column] = vector;
		}

        private static int[] FindBrackets(string text, char ch)
        {
            var indices = new List<int>();
            int index = 0;
            while ((index = text.IndexOf(ch, index)) >= 0)
            {
                indices.Add(index);
                ++index;
            }
            return indices.ToArray();
        }

        public bool Parse(string matrixParameters)
        {
            // [[,,],[,,],[,,]]
            int[] openBrackets = FindBrackets(matrixParameters, '[');
            int[] closeBrackets = FindBrackets(matrixParameters, ']');
            if (openBrackets.Length != 4 ||
                closeBrackets.Length != 4 ||
                openBrackets[1] > closeBrackets[0] ||
                openBrackets[3] > closeBrackets[2])
            {
                return false;
            }
            for (int i = 0; i < 4; ++i)
            {
                if (openBrackets[i] > closeBrackets[i])
                {
                    return false;
                }
            }
            matrixParameters = matrixParameters.Replace("[", "").Replace("]", "");
            string[] args = matrixParameters.Split(',');

            if (args.Length != 9)
            {
                return false;
            }

            int row = 0;
            int column = 0;
            foreach (string arg in args)
            {
                string expression = arg.Trim();
                if (column >= 3)
                {
                    return false;
                }
                IEVector3D columnVector = GetColumn(column);
                columnVector.GetExpression(row).Set(expression);
                if (++row == 3)
                {
                    row = 0;
                    ++column;
                }
            }
            return (row == 0 && column == 3);
        }
    }
}
