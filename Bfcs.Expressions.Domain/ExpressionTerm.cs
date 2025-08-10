// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;

namespace Bfcs.Expressions.Domain
{
    /// <summary>
	/// A term in an expression.
	/// </summary>
	internal sealed class ExpressionTerm : IExpressionTerm
	{
        public Term Term { get; set; }

        public double Value { get; set; }

        public bool DependsOnPosition =>
            Term == Term.X || Term == Term.Y || Term == Term.Y;

        public IIdentifiable Expression { get; set; }

        public IParameter Parameter
        {
            get
            {
                return Expression as IParameter;
            }
            set
            {
                Expression = value;
            }
        }

        public ExpressionTerm()
		{
            Term = Term.Count; // Invalid
        }

        public ExpressionTerm(Term t)
		{
			Term = t;
		}

        public ExpressionTerm(double d)
		{
			Term = Term.Const;
			Value = d;
		}

        public ExpressionTerm(IExpressionTerm t)
		{
			Term = t.Term;
            Value = t.Value;
            Expression = t.Expression ?? t.Parameter;
        }
    }
}
