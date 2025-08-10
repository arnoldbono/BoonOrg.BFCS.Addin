// (c) 2017, 2018, 2019, 2023 Roland Boon

using BoonOrg.Registrations;

using Bfcs.MathOperations.Domain.IntegrationTasks;
using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<IntegrationItem, IIntegrationItem>();
            registrar.RegisterType<IntegrationPipeline, IIntegrationPipeline>();

            registrar.RegisterType<ClipIntegrationTask, IClipIntegrationTask>();
            registrar.RegisterType<ExtendClippedTrajectorySurface, IExtendClippedTrajectorySurface>();
            registrar.RegisterType<FindIsolines, IFindIsolines>();
            registrar.RegisterType<PointIntegrationTask, IPointIntegrationTask>();
            registrar.RegisterType<RefineTrajectorySurface, IRefineTrajectorySurface>();
            registrar.RegisterType<SingularityDetection, ISingularityDetection>();
            registrar.RegisterType<SurfaceIntegrationTask, ISurfaceIntegrationTask>();

            registrar.RegisterType<CircleToPointsConverter, ICircleToPointsConverter>();
            registrar.RegisterType<CircleToTrajectoryConverter, ICircleToTrajectoryConverter>();
            registrar.RegisterType<CircleToTrimeshConverter, ICircleToTrimeshConverter>();
            registrar.RegisterType<PatchMeshSurfaceToTrimeshConverter, IPatchMeshSurfaceToTrimeshConverter>();
            registrar.RegisterType<RectangleToTrimeshConverter, IRectangleToTrimeshConverter>();
            registrar.RegisterType<SphereToPatchMeshSurfaceConverter, ISphereToPatchMeshSurfaceConverter>();
            registrar.RegisterType<SphereToTrimeshConverter, ISphereToTrimeshConverter>();
            registrar.RegisterType<SurfaceFromCurveInitializer, ISurfaceFromCurveInitializer>();
            registrar.RegisterType<StreamSurfaceToTrimeshConverter, IStreamSurfaceToTrimeshConverter>();
            registrar.RegisterType<TrajectoryCompressor, ITrajectoryCompressor>();
            registrar.RegisterType<TrajectoryToPatchMeshSurfaceConverter, ITrajectoryToPatchMeshSurfaceConverter>();
            registrar.RegisterType<TrajectoryToTrimeshConverter, ITrajectoryToTrimeshConverter>();
            registrar.RegisterType<TrimeshJoiner, ITrimeshJoiner>();
            registrar.RegisterType<TrimeshPointOptimizer, ITrimeshPointOptimizer>();
            registrar.RegisterType<WavefrontToTrajectoryConverter, IWavefrontToTrajectoryConverter>();
        }
    }
}
