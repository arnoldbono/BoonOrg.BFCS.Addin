// (c) 2016, 2023 Roland Boon

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class IntegrationMethodRK4 : IIntegrationMethodRK4
    {
        private readonly double[] FactorRK4 = { 1.0, 2.0, 2.0, 1.0 };

        private readonly IVectorLogic m_vectorLogic;
        private readonly IPointCreator m_pointCreator;

        public IntegrationMethodRK4(IVectorLogic vectorLogic, IPointCreator pointCreator)
        {
            m_vectorLogic = vectorLogic;
            m_pointCreator = pointCreator;
        }

        // Do one RK4 integration step of size |stepsize| through the vector field |vectorField|.
        public ITrajectoryPoint3D DoOneIntegrationStep(ITrajectoryPoint3D point,
            IVectorFieldEvaluator vectorFieldEvaluator,
            double stepsize)
        {
            var tangents = new IVector[4];

            tangents[0] = point.Tangent; // shallow copy is ok

            var position = m_pointCreator.Create();
            for (int i = 1; i < 4; ++i)
            {
                position.Set(point.Position); // do no use shallow copy
                m_vectorLogic.Translate(position, tangents[i - 1], stepsize / FactorRK4[i]);
                tangents[i] = vectorFieldEvaluator.Evaluate(position);
            }

            // Calculate position of endpoint
            position.Set(point.Position);
            stepsize /= 6.0;
            for (int i = 0; i < 4; ++i)
            {
                m_vectorLogic.Translate(position, tangents[i], stepsize * FactorRK4[i]);
            }

            // calculate tangent at endpoint:
            return new TrajectoryPoint3D(position, vectorFieldEvaluator.Evaluate(position));
        }

        public IntegrationTechnique Technique { get { return IntegrationTechnique.RK4; } }
    }
}
