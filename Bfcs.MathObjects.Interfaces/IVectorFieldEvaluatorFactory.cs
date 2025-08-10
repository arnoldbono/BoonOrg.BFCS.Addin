// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Identification;

namespace Bfcs.MathObjects
{
    public interface IVectorFieldEvaluatorFactory
    {
        IVectorFieldEvaluator Create(IVectorField vectorField, IIdentifiableContainer container);
    }
}
