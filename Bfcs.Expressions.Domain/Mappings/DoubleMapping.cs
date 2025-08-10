// (c) 2017 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class DoubleMapping : IParameterTextMap<double>
    {
        private readonly IExpressionCreator m_expressionCreator;

        public DoubleMapping(IExpressionCreator expressionCreator)
        {
            m_expressionCreator = expressionCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out double variable)
        {
            variable = 0.0;
            return item is IExpression expression && expression.Evaluate(null, container, out variable);
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text) || text.StartsWith("["))
            {
                return false;
            }
            var expression = m_expressionCreator.Create(text);
            if (expression.SubEvaluate(container))
            {
                variable = expression;
                variable.Identification.Rename(Guid.NewGuid().ToString());
            }
            return true;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out double variable)
        {
            variable = 0.0;
            return false;
        }
    }
}
