// (c) 2017, 2023 Roland Boon

using System;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Creators
{
    internal sealed class ExpressionCreator : IExpressionCreator
    {
        private readonly Func<IExpression> m_expressionFunc;

        public ExpressionCreator(Func<IExpression> expressionFunc)
        {
            m_expressionFunc = expressionFunc;
        }

        public IExpression Create()
        {
            return m_expressionFunc();
        }

        public IExpression Create(string formula)
        {
            var expression = m_expressionFunc();
            expression.Set(formula);
            return expression;
        }
    }
}
