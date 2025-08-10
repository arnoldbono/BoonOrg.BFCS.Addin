// (c) 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class IntMapping : IParameterTextMap<int>
    {
        private readonly IExpressionCreator m_expressionCreator;

        public IntMapping(IExpressionCreator expressionCreator)
        {
            m_expressionCreator = expressionCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out int variable)
        {
            variable = 0;
            if (item is IExpression expression && expression.Evaluate(null, container, out double value))
            {
                variable = (int)value;
                return true;
            }
            return false;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text) ||
                text.StartsWith("[") ||
                text.Contains(".") ||
                text.IndexOf("E", StringComparison.InvariantCultureIgnoreCase) < 0)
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

        public bool TryMap(string text, IIdentifiableContainer container, out int variable)
        {
            variable = 0;
            return false;
        }
    }
}
