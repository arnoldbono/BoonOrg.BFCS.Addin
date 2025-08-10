// (c) 2016 Roland Boon

namespace Bfcs.Expressions
{
    public enum Status
    {
        Initialized = 0, // Has to be 0 and he first
        Evaluating,
        Evaluated,
        Count            // Has to be the last
    };

    public enum Priority
    {
        Lowest = 0,
        Plus = 2,
        Minus = 2,
        Negate = 3,
        Times = 4,
        Div = 4,
        Function = 6
    };

    public enum Term
    {
        Open = 0, // Has to be 0 and he first
        Close,
        Power,
        Div,
        Times,
        Plus,
        Minus,
        Neg,
        Const,
        Var,
        Vector,
        X,
        Y,
        Z,
        Pi,
        E,
        Exp,
        Ln,
        Abs,
        Sqrt,
        Sin,
        Cos,
        Tan,
        Asin,
        Acos,
        Atan,
        Count     // has to the last
    };

}
