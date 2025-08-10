// (c) 2017, 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationInitializeSurfaceFromCurve : Operation
    {
        private readonly ISurfaceFromCurveInitializer m_surfaceFromCurveInitializer;
        private readonly IVectorFieldEvaluatorFactory m_vectorFieldEvaluatorFactory;

        public OperationInitializeSurfaceFromCurve(IParameterCollection parameters,
            ISurfaceFromCurveInitializer surfaceFromCurveInitializer,
            IVectorFieldEvaluatorFactory vectorFieldEvaluatorFactory) : base(parameters)
        {
            m_surfaceFromCurveInitializer = surfaceFromCurveInitializer;
            m_vectorFieldEvaluatorFactory = vectorFieldEvaluatorFactory;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"curve", container, out ITrajectory3D curve) ||
                !Parameters.GetIdentifiable(@"rhs", container, out IVectorField vectorField) ||
                curve.Count < 2)
            {
                return false;
            }

            var surface = Parameters.GetIdentifiableOrCreate<ITrajectorySurface3D>(@"surface", container);

            var vectorFieldEvaluator = m_vectorFieldEvaluatorFactory.Create(vectorField, container);
            return m_surfaceFromCurveInitializer.Initialize(surface, curve, vectorFieldEvaluator);
        }
    }
}
