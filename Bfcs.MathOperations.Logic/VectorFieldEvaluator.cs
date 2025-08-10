// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry;
using BoonOrg.Identification;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Logic
{
    internal sealed class VectorFieldEvaluator : IVectorFieldEvaluator
    {
        private readonly IVectorField m_vectorField;
        private readonly IIdentifiableContainer m_container;

        public VectorFieldEvaluator(IVectorField vectorField, IIdentifiableContainer container)
        {
            m_vectorField = vectorField;
            m_container = container;
        }

        public IVector Evaluate(IPoint location)
        {
            return m_vectorField.Evaluate(location, m_container);
        }
    }
}
