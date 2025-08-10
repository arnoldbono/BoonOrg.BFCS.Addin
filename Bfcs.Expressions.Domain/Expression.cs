// (c) 2016, 2018 Roland Boon

using System.Collections.Concurrent;

using BoonOrg.Identification;
using BoonOrg.Identification.Domain;
using BoonOrg.Geometry;
using BoonOrg.Functions.Creators;

namespace Bfcs.Expressions.Domain
{
    internal class Expression : IdentifiableCollection<IIdentifiable>, IExpression
    {
        private readonly IParameterCreator m_parameterCreator;
        private readonly ConcurrentQueue<IExpressionEvaluator> m_evaluators = new ConcurrentQueue<IExpressionEvaluator>();

        private string m_expressionString;
        private double m_coefficientValue;

        public Expression(IIdentity identity, IParameterCreator parameterCreator) : base(identity)
        {
            m_parameterCreator = parameterCreator;

            Set(0.0);
        }

        public int Length => m_expressionString.Length;

        public bool IsCoefficient { get; private set; }

        public string ExpressionString
        {
            get => string.IsNullOrEmpty(m_expressionString) ? string.Empty : m_expressionString;
            set => Set(value);
        }

        public bool DependsOnPosition(IIdentifiableContainer container)
        {
            if (IsCoefficient)
            {
                return false;
            }
            var evaluator = GetEvaluator();
            bool result = evaluator.SubEvaluate(this, container) && evaluator.DependsOnPosition;
            m_evaluators.Enqueue(evaluator);
            return result;
        }

        public void Set(double value)
        {
            m_coefficientValue = value;
            m_expressionString = m_coefficientValue.ToString();
            ResetEvaluators();
            IsCoefficient = true;
        }

        public void Set(string expression)
        {
            m_expressionString = expression;
            ResetEvaluators();
            IsCoefficient = EvaluateAsNumber(0, out m_coefficientValue, out int updatedPosition) &&
                string.IsNullOrEmpty(m_expressionString.Substring(updatedPosition).Trim());
        }

        private void ResetEvaluators()
        {
            while (!m_evaluators.IsEmpty)
            {
                m_evaluators.TryDequeue(out IExpressionEvaluator _);
            }
        }

        public void CopyTo(out string text)
        {
            text = (string)m_expressionString.Clone();
        }

        public char GetAt(int i) => m_expressionString[i];

        private IExpressionEvaluator GetEvaluator()
        {
            if (m_evaluators.TryDequeue(out IExpressionEvaluator evaluator))
            {
                return evaluator;
            }
            return new ExpressionEvaluator(m_parameterCreator);
        }

        public bool EvaluateAsNumber(int position, out double value, out int updatedPosition)
        {
            updatedPosition = position;
            if (Conversion.StringToDouble(m_expressionString.Substring(position), out value, out uint pos))
            {
                updatedPosition += (int)pos;
                return true;
            }
            return false;
        }

        public bool Evaluate(IPoint location, IIdentifiableContainer container, out double value)
        {
            if (IsCoefficient)
            {
                value = m_coefficientValue;
                return true;
            }
            var evaluator = GetEvaluator();
            bool result = evaluator.Evaluate(this, location, container, out value);
            m_evaluators.Enqueue(evaluator);
            return result;
        }

        public bool SubEvaluate(IIdentifiableContainer container)
        {
            if (IsCoefficient)
            {
                return true;
            }
            var evaluator = GetEvaluator();
            bool result = evaluator.SubEvaluate(this, container);
            m_evaluators.Enqueue(evaluator);
            return result;
        }

        public override string ToString()
        {
            return Identification.Name + " = " + ExpressionString;
        }
    }
}
