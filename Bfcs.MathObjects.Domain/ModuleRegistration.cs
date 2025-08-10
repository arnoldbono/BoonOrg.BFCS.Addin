// (c) 2017, 2018, 2019, 2023 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Functions;
using BoonOrg.Scripting;

using Bfcs.MathObjects.Creators;
using Bfcs.MathObjects.Domain.Creators;
using Bfcs.MathObjects.Domain.Operations;
using Bfcs.MathObjects.Operations;
using Bfcs.MathObjects.Domain.Services;
using Bfcs.MathObjects.Services;

namespace Bfcs.MathObjects.Domain
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<Point3DCreator, IPoint3DCreator>();
            registrar.RegisterType<Vector3DCreator, IVector3DCreator>();

            registrar.RegisterType<BezierCurve, IBezierCurve>();
            registrar.RegisterType<BicubicBezierPatch, IBicubicBezierPatch>();
            registrar.RegisterType<Box3D, IBox3D>();
            registrar.RegisterType<Circle3D, ICircle3D>();
            registrar.RegisterType<Cube3D, ICube3D>();
            registrar.RegisterType<ColorCollection, IColorCollection>();
            registrar.RegisterType<ClipSettings, IClipSettings>();
            registrar.RegisterType<IntegrationSettings, IIntegrationSettings>();
            registrar.RegisterType<Line3D, ILine3D>();
            registrar.RegisterType<Matrix3D, IMatrix3D>();
            registrar.RegisterType<NumberDouble, INumberDouble>();
            registrar.RegisterType<NumberInteger, INumberInteger>();
            registrar.RegisterType<PatchMesh, IPatchMesh>();
            registrar.RegisterType<PatchMeshSurface, IPatchMeshSurface>();
            registrar.RegisterType<Plane3D, IPlane3D>();
            registrar.RegisterType<Point3D, IPoint3D>();
            registrar.RegisterType<Polyline3D, IPolyline3D>();
            registrar.RegisterType<Rectangle3D, IRectangle3D>();
            registrar.RegisterType<Singularity, ISingularity>();
            registrar.RegisterType<Sphere3D, ISphere3D>();
            registrar.RegisterType<Strip3D, IStrip3D>();
            registrar.RegisterType<Triangle3D, ITriangle3D>();
            registrar.RegisterType<Trajectory3D, ITrajectory3D>();
            registrar.RegisterType<TrajectoryCollection, ITrajectoryCollection>();
            registrar.RegisterType<TrajectoryPoint3D, ITrajectoryPoint3D>();
            registrar.RegisterType<TrajectoryRibbon, ITrajectoryRibbon>();
            registrar.RegisterType<TrajectoryRibbonSurface, ITrajectoryRibbonSurface>();
            registrar.RegisterType<TrajectorySurface3D, ITrajectorySurface3D>();
            registrar.RegisterType<Vector3D, IVector3D>();
            registrar.RegisterType<Wavefront, IWavefront>();
            registrar.RegisterType<WavefrontPoint, IWavefrontPoint>();

            registrar.RegisterType<IntegrationMethodLinear, IIntegrationMethodLinear>();
            registrar.RegisterType<IntegrationMethodRK4, IIntegrationMethodRK4>();
            registrar.RegisterType<Integrator, IIntegrator>();
            registrar.RegisterType<WavefrontService, IWavefrontService>();

            registrar.RegisterType<ScriptPrintHandler, IScriptCommandHandler>();
            registrar.RegisterType<OperationPrint, IOperationPrint>();

            registrar.RegisterType<Vector3DMapping, IIdentifiableMapping<IVector3D>>();
            registrar.RegisterType<Point3DMapping, IIdentifiableMapping<IPoint3D>>();
        }
    }
}
