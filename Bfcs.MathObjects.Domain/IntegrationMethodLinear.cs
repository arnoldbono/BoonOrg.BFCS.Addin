// (c) 2016, 2023 Roland Boon

using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class IntegrationMethodLinear : IIntegrationMethodLinear
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly IPointCreator m_pointCreator;

        public IntegrationMethodLinear(IVectorLogic vectorLogic, IPointCreator pointCreator)
        {
            m_vectorLogic = vectorLogic;
            m_pointCreator = pointCreator;
        }

        public ITrajectoryPoint3D DoOneIntegrationStep(ITrajectoryPoint3D point, IVectorFieldEvaluator vectorFieldEvaluator, double stepSize)
        {
            var posNext = m_pointCreator.Create();
            posNext.Set(point.Position); // don't use shallow copy
            m_vectorLogic.Translate(posNext, point.Tangent, stepSize);
            return new TrajectoryPoint3D(posNext, vectorFieldEvaluator.Evaluate(posNext));
        }

        public IntegrationTechnique Technique { get { return IntegrationTechnique.Linear; } }
    }
}
