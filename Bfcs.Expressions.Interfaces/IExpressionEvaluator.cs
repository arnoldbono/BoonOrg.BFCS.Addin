// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.Expressions
{
    public interface IExpressionEvaluator
    {
        bool DependsOnPosition { get; }

        bool Evaluate(IExpression expression, IPoint location, IIdentifiableContainer container, out double value);

        bool SubEvaluate(IExpression expression, IIdentifiableContainer container);
    }
}
