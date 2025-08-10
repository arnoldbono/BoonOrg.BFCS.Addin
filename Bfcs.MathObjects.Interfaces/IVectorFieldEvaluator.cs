// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IVectorFieldEvaluator
    {
        IVector Evaluate(IPoint location);
    }
}
