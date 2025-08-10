// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;

namespace Bfcs.Expressions
{
    public interface IExpressionTerm
    {
        /// <summary>
        /// The type of term in the expression.
        /// </summary>
        Term Term { get; set; }

        /// <summary>
        /// If the expression was evaluated, that the value is set.
        /// </summary>
        double Value { get; set; }

        /// <summary>
        /// Is this term depending on the position?
        /// </summary>
        bool DependsOnPosition { get; }

        /// <summary>
        /// The term can be an expression.
        /// </summary>
        IIdentifiable Expression { get; set; }

        /// <summary>
        /// The term can be an IParameter.
        /// </summary>
        IParameter Parameter { get; set; }
    }
}
