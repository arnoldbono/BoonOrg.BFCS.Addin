// (c) 2017, 2018, 2023 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IIntegrator
    {
        void DoOneIntegrationStep(ITrajectory3D trajectory,
            IVectorFieldEvaluator vectorFieldEvaluator,
            IIntegrationSettings integrationSettings);

        bool DoOneIntegrationStep(ITrajectory3D trajectory, IVectorFieldEvaluator vectorFieldEvaluator,
            IIntegrationSettings integrationSettings, int step);

        ITrajectory3D StartIntegration(IPoint startingPoint, IVectorFieldEvaluator vectorFieldEvaluator);
    }
}
