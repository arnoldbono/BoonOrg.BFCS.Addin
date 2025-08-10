// (c) 2016 Roland Boon

using System.Diagnostics;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Domain;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain
{
	/// <summary>
	/// A vector field, i.e. a vector that is dependent on a location [X,Y,Z]
	/// </summary>
	internal sealed class EVector3D : IEVector3D
	{
        private readonly string[] m_names = new string[3] { "dx/dt", "dy/dt", "dz/dt" };

        private readonly IExpression[] m_expressions = new IExpression[3] { null, null, null };

        public IIdentity Identification { get; }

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

        // "mu1 x + y + x^2", "mu2 + z + c x^2", "-0.5 mu1 z - x z"
        // mu1 = 0.15
        // mu2 = 
        // c = 1

        public EVector3D(IIdentity identity, IExpressionCreator expressionCreator)
        {
            for (int i = 0; i < 3; ++i)
            {
                SetExpression(i, expressionCreator.Create());
            }

            Identification = identity;
        }

        public void Set(string x, string y, string z)
        {
            GetExpression(0).Set(x);
            GetExpression(1).Set(y);
            GetExpression(2).Set(z);
        }

        public void Set(IExpression x, IExpression y, IExpression z)
        {
            GetExpression(0).Set(x.ExpressionString);
            GetExpression(1).Set(y.ExpressionString);
            GetExpression(2).Set(z.ExpressionString);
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

		public void Set(IEVector3D vector)
        {
            for (int i = 0; i < 3; ++i)
			{
                GetExpression(i).Set(vector.GetExpression(i).ExpressionString);
            }
        }

        public IVector Evaluate(IPoint point, IIdentifiableContainer container)
		{
            return GetValues(point, container, out double[] vector) ? new Vector(vector) : null;
		}

        public bool GetValues(IPoint point, IIdentifiableContainer container, out double[] vector)
		{
            vector = new double[3];
            for (int i = 0; i < 3; ++i)
			{
                if (!GetValue(point, container, i, out vector[i]))
                {
                    return false;
                }
			}
            return true;
		}

        public bool GetValue(IPoint point, IIdentifiableContainer container, int index, out double value)
        {
            IExpression expression = m_expressions[index];
            return expression.Evaluate(point, container, out value);
        }

        public void SetValues(double[] values)
		{
            Debug.Assert(values.Length == 3);
            for (int i = 0; i < 3; ++i)
			{
                SetValue(i, values[i]);
			}
		}

        public void SetValue(int index, double value)
		{
            GetExpression(index).Set(value);
		}

        public IExpression GetExpression(int i)
		{
			return m_expressions[i];
		}

        public void SetExpression(int index, IExpression expression)
		{
            expression.Identification.Rename(m_names[index]);
            m_expressions[index] = expression;
		}

        public bool Parse(string parameters)
        {
            if (!EPoint3D.GetParameters(parameters, out string vectorParameters, out string dummy))
            {
                return false;
            }
            string[] expressions = vectorParameters.Split(',');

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

        public IVector ToVector(IIdentifiableContainer container)
        {
            return Evaluate(null, container);
        }

        public IVector ToVector()
        {
            return ToVector(null);
        }
    }
}
