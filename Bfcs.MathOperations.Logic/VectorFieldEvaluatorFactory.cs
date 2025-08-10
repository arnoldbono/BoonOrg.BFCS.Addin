// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Identification;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic
{
    internal sealed class VectorFieldEvaluatorFactory : IVectorFieldEvaluatorFactory
    {
        public IVectorFieldEvaluator Create(IVectorField vectorField, IIdentifiableContainer container)
        {
            return new VectorFieldEvaluator(vectorField, container);
        }
    }
}
