// (c) 2016, 2023 Roland Boon

namespace Bfcs.MathObjects
{
    public interface IIntegrationMethod
    {
        ITrajectoryPoint3D DoOneIntegrationStep(ITrajectoryPoint3D point, IVectorFieldEvaluator vectorFieldEvaluator, double stepSize);

        IntegrationTechnique Technique { get; }
    }

    public interface IIntegrationMethodLinear : IIntegrationMethod
    {
    }

    public interface IIntegrationMethodRK4 : IIntegrationMethod
    {
    }
}
