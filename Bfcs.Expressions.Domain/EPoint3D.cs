// (c) 2016, 2017, 2018 Roland Boon

using System.Linq;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Domain;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain
{
    /// <summary>
    /// A point with entries that are expressions, *not* dependent on a location [X, Y, Z].
    /// </summary>
	public sealed class EPoint3D : IEPoint3D
    {
        private static readonly string[] Names = new string[3] { "x", "y", "z" };

        private IExpression[] m_expressions = new IExpression[3] { null, null, null };
        private readonly IIdentity m_identity;

        public IIdentity Identification => m_identity;

        public IExpression this[int index]
        {
            get
            {
                return GetExpression(index);
            }
            set
            {
                SetExpression(index, value);
            }
        }

        public EPoint3D(IIdentity identity, IExpressionCreator expressionCreator)
		{
			for (int i = 0; i < 3; ++i)
			{
				SetExpression(i, expressionCreator.Create());
			}

            m_identity = identity;
        }

        public void Set(string x, string y, string z)
        {
            GetExpression(0).Set(x);
            GetExpression(1).Set(y);
            GetExpression(2).Set(z);
        }

        public void Set(IExpression x, IExpression y, IExpression z)
        {
            SetExpression(0, x);
            SetExpression(1, y);
            SetExpression(2, z);
        }

        public void Set(IPoint point)
        {
            for (int i = 0; i < 3; ++i)
            {
                GetExpression(i).Set(point[i]);
            }
        }

        public void Set(IVector vector)
        {
			for (int i = 0; i < 3; ++i)
            {
                GetExpression(i).Set(vector[i]);
            }
        }

        public void Set(IEPoint3D point)
        {
			for (int i = 0; i < 3; ++i)
            {
                SetExpression(i, point[i]);
			}
		}

        public IExpression GetExpression(int i)
		{
			return m_expressions[i];
		}

        public void SetExpression(int index, IExpression expression)
		{
            expression.Identification.Rename(Names[index]);
            m_expressions[index] = expression;
        }

        public double[] GetValues(IIdentifiableContainer container)
		{
            double[] retval = new double[3];
            for (int i = 0; i < 3; ++i)
			{
                if (!m_expressions[i].Evaluate(null, container, out double value))
                {
                    return null;
                }
                retval[i] = value;
            }
            return retval;
		}

        public void SetValues(double[] d)
		{
            m_expressions = new Expression[3];
            for (int i = 0; i < 3; ++i)
			{
				GetExpression(i).Set(d[i]);
			}
		}

        public double GetValue(IIdentifiableContainer container, int i)
		{
            GetExpression(i).Evaluate(null, container, out double value);
            return value;
		}

        public void SetValue(int i, double d)
		{
			GetExpression(i).Set(d);
		}

        public static bool GetParameters(string parametersIn, out string parametersOut, out string remainder)
        {
            parametersOut = string.Empty;
            remainder = parametersOut;

            int indexOpen = parametersIn.IndexOf('[');
            if (indexOpen < 0)
            {
                return false;
            }

            int indexClose = parametersIn.IndexOf(']');
            if (indexClose < indexOpen)
            {
                return false;
            }

            parametersOut = parametersIn.Substring(indexOpen + 1, indexClose - indexOpen - 1).Trim();
            if (parametersOut.IndexOf('[') >= 0 || parametersOut.Count(c => c == ',') != 2)
            {
                return false;
            }

            remainder = parametersIn.Substring(indexClose + 1).TrimStart();
            int indexComma = remainder.IndexOf(',');
            if (indexComma < 0)
            {
                return true;
            }
            remainder = remainder.Substring(indexComma + 1).TrimStart();
            return true;
        }

        public bool Parse(string parameters)
        {
            if (!GetParameters(parameters, out string pointParameters, out string dummy))
            {
                return false;
            }
            string[] expressions = pointParameters.Split(',');

            int vectorIndex = 0;
            foreach (string expression in expressions)
            {
                if (vectorIndex >= 3)
                {
                    return false;
                }
                GetExpression(vectorIndex).Set(expression.Trim());
                ++vectorIndex;
            }
            return true;
        }


        public IPoint ToPoint(IIdentifiableContainer container)
        {
            double[] point = GetValues(container);
            return point != null ? new Point(point) : null;
        }

        public IPoint ToPoint()
        {
            return ToPoint(null);
        }

        public override string ToString()
        {
            return $@"[{this[0].ExpressionString}, {this[1].ExpressionString}, {this[2].ExpressionString}]";
        }
    }
}
