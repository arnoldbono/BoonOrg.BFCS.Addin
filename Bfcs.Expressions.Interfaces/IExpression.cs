// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.Expressions
{
    public interface IExpression : IIdentifiable
    {
        int Length { get; }

        bool IsCoefficient { get; }

        string ExpressionString { get; set; }

        bool DependsOnPosition(IIdentifiableContainer container);

        void Set(double value);

        void Set(string expression);

        void CopyTo(out string text);

        bool EvaluateAsNumber(int position, out double value, out int updatedPosition);
        
        bool Evaluate(IPoint location, IIdentifiableContainer container, out double value);

        bool SubEvaluate(IIdentifiableContainer container);

        char GetAt(int i);
    }
}
