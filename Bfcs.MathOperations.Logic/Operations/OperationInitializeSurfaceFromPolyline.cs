// (c) 2018, 2023 Roland Boon

using System.Linq;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationInitializeSurfaceFromPolyline : Operation
    {
        private readonly ISurfaceFromCurveInitializer m_surfaceFromCurveInitializer;
        private readonly IVectorFieldEvaluatorFactory m_vectorFieldEvaluatorFactory;

        public const string VectorFieldParameterName = @"rhs";
        public const string PolylineParameterName = @"polyline";
        public const string SurfaceParameterName = @"surface";

        public OperationInitializeSurfaceFromPolyline(IParameterCollection parameters,
            ISurfaceFromCurveInitializer surfaceFromCurveInitializer,
            IVectorFieldEvaluatorFactory vectorFieldEvaluatorFactory) : base(parameters)
        {
            m_surfaceFromCurveInitializer = surfaceFromCurveInitializer;
            m_vectorFieldEvaluatorFactory = vectorFieldEvaluatorFactory;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(PolylineParameterName, container, out IPolyline3D startingPoints) ||
                !Parameters.GetIdentifiable(VectorFieldParameterName, container, out IVectorField vectorField) ||
                startingPoints.Count < 2)
            {
                return false;
            }

            var surface = Parameters.GetIdentifiableOrCreate<ITrajectorySurface3D>(SurfaceParameterName, container);
            if (surface == null)
            {
                return false;
            }

            var vectorFieldEvaluator = m_vectorFieldEvaluatorFactory.Create(vectorField, container);
            m_surfaceFromCurveInitializer.Initialize(surface, startingPoints.ToList(), vectorFieldEvaluator, false);

            return true;
        }
    }
}
