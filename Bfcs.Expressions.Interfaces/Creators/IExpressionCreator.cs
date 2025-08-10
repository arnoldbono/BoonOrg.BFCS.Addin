// (c) 2017 Roland Boon

using BoonOrg.Registrations;

namespace Bfcs.Expressions.Creators
{
    public interface IExpressionCreator : ICreator<IExpression>
    {
        IExpression Create(string expression);
    }
}
