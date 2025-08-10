// (c) 2017, 2018, 2019, 2023 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Functions;

using Bfcs.MathObjects;

using Bfcs.MathOperations.Operations.Logic;
using Bfcs.MathOperations.Logic.Drawing;
using Bfcs.MathOperations.Logic.Operations;

namespace Bfcs.MathOperations.Logic
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<OperationCompressTrajectory>();
            registrar.RegisterType<OperationAddIntegrationSettings>();
            registrar.RegisterType<OperationAddIntegrationPipeline>();
            registrar.RegisterType<OperationRunIntegrationPipeline>();
            registrar.RegisterType<OperationPipelineAddClipIntegrationTask>();
            registrar.RegisterType<OperationPipelineAddFindIsolines>();
            registrar.RegisterType<OperationPipelineAddIntegrationItem>();
            registrar.RegisterType<OperationPipelineAddPointIntegrationTask>();
            registrar.RegisterType<OperationPipelineAddSingularityDectection>();
            registrar.RegisterType<OperationPipelineAddSurfaceIntegrationTask>();

            registrar.RegisterType<PipelineAddExtendClippedTrajectorySurface>();
            registrar.RegisterType<PipelineAddRefineTrajectorySurface>();

            registrar.RegisterType<OperationAddCircle>();
            registrar.RegisterType<OperationAddCube>();
            registrar.RegisterType<OperationAddDisk>();
            registrar.RegisterType<OperationAddClipSettings>();
            registrar.RegisterType<OperationAddMaterial>();
            registrar.RegisterType<OperationLoadTexture>();
            registrar.RegisterType<OperationImportTexture>();
            registrar.RegisterType<OperationEnsureVectorPointsUpwards>();
            registrar.RegisterType<OperationSetSingularity>();
            registrar.RegisterType<OperationGetSingularityAsPoint>();
            registrar.RegisterType<OperationGetEigenvector>();
            registrar.RegisterType<OperationSubstractTwoVectors>();
            registrar.RegisterType<OperationShiftVector>();
            registrar.RegisterType<OperationComputeTangent>();
            registrar.RegisterType<OperationAddSphere>();
            registrar.RegisterType<OperationAddLine>();
            registrar.RegisterType<OperationAddPolyline>();
            registrar.RegisterType<OperationAddPointToPolyline>();
            registrar.RegisterType<OperationCandyStripedTrimeshes>();
            registrar.RegisterType<OperationConvertLineToTrajectory>();
            registrar.RegisterType<OperationCircleToTrajectory>();
            registrar.RegisterType<OperationCircleToTrimesh>();
            registrar.RegisterType<OperationCopyObjectOnTrajectory>();
            registrar.RegisterType<OperationDiskToTrajectory>();
            registrar.RegisterType<OperationInitializeSurfaceFromCurve>();
            registrar.RegisterType<OperationInitializeSurfaceFromPolyline>();
            registrar.RegisterType<OperationInitializeTrajectoryFromPoint>();
            registrar.RegisterType<OperationJoinTrimesh>();
            registrar.RegisterType<OperationOptimizeTrimesh>();
            registrar.RegisterType<OperationPatchMeshSurfaceToTrimesh>();
            registrar.RegisterType<OperationRectangleToTrimesh>();
            registrar.RegisterType<OperationRemoveClipSettings>();
            registrar.RegisterType<OperationSphereToPatchMeshSurface>();
            registrar.RegisterType<OperationSphereToTrimesh>();
            registrar.RegisterType<OperationStreamSurfaceToTrimesh>();
            registrar.RegisterType<OperationTrajectoryToPatchMeshSurface>();
            registrar.RegisterType<OperationTrajectoryToTrimesh>();
            registrar.RegisterType<OperationWavefrontsToTrimesh>();
            registrar.RegisterType<OperationWavefrontToTrajectory>();

            registrar.RegisterType<OperationExecute>();

            registrar.RegisterType<OperationDrawLine>();
            registrar.RegisterType<OperationDrawTrajectory>();

            registrar.RegisterType<OperationDrawSphere>();
            registrar.RegisterType<OperationAddSquare>();
            registrar.RegisterType<OperationDrawSquare>();
            registrar.RegisterType<OperationAddColorCollection>();

            registrar.RegisterType<VectorFieldEvaluatorFactory, IVectorFieldEvaluatorFactory>();
            registrar.RegisterType<OperationAddVectorFieldArrows>();
        }

        public static void FunctionRegistration(IFunctionCallRegistrar registrar)
        {
            registrar.Add<OperationAddCircle>(@"AddCircle");
            registrar.Add<OperationAddCube>(@"AddCube");
            registrar.Add<OperationAddClipSettings>(@"AddClip");
            registrar.Add<OperationAddDisk>(@"AddDisk");
            registrar.Add<OperationAddSquare>(@"AddSquare");
            registrar.Add<OperationAddSphere>(@"AddSphere");
            registrar.Add<OperationAddLine>(@"AddLine");
            registrar.Add<OperationAddMaterial>(@"AddMaterial");
            registrar.Add<OperationAddPolyline>(@"AddPolyline");
            registrar.Add<OperationAddPointToPolyline>(@"AddPointToPolyline");
            registrar.Add<OperationLoadTexture>(@"LoadTexture");
            registrar.Add<OperationImportTexture>(@"ImportTexture");
            registrar.Add<OperationAddVectorFieldArrows>(@"AddVectorFieldArrows");
            registrar.Add<OperationEnsureVectorPointsUpwards>(@"EnsureVectorPointsUpwards");
            registrar.Add<OperationSetSingularity>(@"SetSingularity");
            registrar.Add<OperationGetSingularityAsPoint>(@"GetSingularityAsPoint");
            registrar.Add<OperationGetEigenvector>(@"GetEigenvector");
            registrar.Add<OperationSubstractTwoVectors>(@"SubstractTwoVectors");
            registrar.Add<OperationSubstractTwoVectors>(@"DirectionVector");
            registrar.Add<OperationShiftVector>(@"ShiftVector");
            registrar.Add<OperationCandyStripedTrimeshes>(@"CandyStripedTrimeshes");
            registrar.Add<OperationComputeTangent>(@"ComputeTangent");
            registrar.Add<OperationConvertLineToTrajectory>(@"LineToTrajectory");
            registrar.Add<OperationCircleToTrajectory>(@"CircleToTrajectory");
            registrar.Add<OperationCircleToTrimesh>(@"CircleToTrimesh");
            registrar.Add<OperationDiskToTrajectory>(@"DiskToTrajectory");
            registrar.Add<OperationInitializeSurfaceFromCurve>(@"InitializeSurfaceFromCurve");
            registrar.Add<OperationInitializeSurfaceFromPolyline>(@"InitializeSurfaceFromPolyline");
            registrar.Add<OperationInitializeTrajectoryFromPoint>(@"InitializeTrajectoryFromPoint");
            registrar.Add<OperationJoinTrimesh>(@"JoinTrimesh");
            registrar.Add<OperationAddColorCollection>(@"AddColorCollection");
            registrar.Add<OperationCopyObjectOnTrajectory>(@"CopyObjectOnTrajectory");
            registrar.Add<OperationOptimizeTrimesh>(@"OptimizeTrimesh");
            registrar.Add<OperationPatchMeshSurfaceToTrimesh>(@"PatchMeshSurfaceToTrimesh");
            registrar.Add<OperationRectangleToTrimesh>(@"RectangleToTrimesh");
            registrar.Add<OperationRemoveClipSettings>(@"RemoveClip");
            registrar.Add<OperationSphereToPatchMeshSurface>(@"SphereToPatchMeshSurface");
            registrar.Add<OperationSphereToTrimesh>(@"SphereToTrimesh");
            registrar.Add<OperationStreamSurfaceToTrimesh>(@"StreamSurfaceToTrimesh");
            registrar.Add<OperationTrajectoryToPatchMeshSurface>(@"TrajectoryToPatchMeshSurface");
            registrar.Add<OperationTrajectoryToTrimesh>(@"TrajectoryToTrimesh");
            registrar.Add<OperationWavefrontsToTrimesh>(@"WavefrontsToTrimesh");
            registrar.Add<OperationWavefrontToTrajectory>(@"WavefrontToTrajectory");

            registrar.Add<OperationExecute>(@"Execute");
            registrar.Add<OperationDrawLine>(@"DrawLine");
            registrar.Add<OperationDrawSphere>(@"DrawSphere");
            registrar.Add<OperationDrawSquare>(@"DrawSquare");

            registrar.Add<OperationDrawTrajectory>(@"DrawTrajectory");

            registrar.Add<OperationAddIntegrationSettings>(@"AddIntegrationSettings");
            registrar.Add<OperationAddIntegrationPipeline>(@"AddIntegrationPipeline");
            registrar.Add<OperationRunIntegrationPipeline>(@"RunIntegrationPipeline");
            registrar.Add<OperationPipelineAddClipIntegrationTask>(@"PipelineAddClipIntegrationTask");
            registrar.Add<OperationPipelineAddFindIsolines>(@"PipelineAddFindIsolines");
            registrar.Add<OperationPipelineAddIntegrationItem>(@"PipelineAddItem");
            registrar.Add<OperationPipelineAddPointIntegrationTask>(@"PipelineAddPointIntegrationTask");
            registrar.Add<OperationPipelineAddSingularityDectection>(@"PipelineAddSingularityDectection");
            registrar.Add<OperationPipelineAddSurfaceIntegrationTask>(@"PipelineAddSurfaceIntegrationTask");

            registrar.Add<PipelineAddExtendClippedTrajectorySurface>(@"PipelineAddExtendClippedTrajectorySurface");
            registrar.Add<PipelineAddRefineTrajectorySurface>(@"PipelineAddRefineTrajectorySurface");

            registrar.Add<OperationCompressTrajectory>(@"CompressTrajectory");
        }
    }
}
