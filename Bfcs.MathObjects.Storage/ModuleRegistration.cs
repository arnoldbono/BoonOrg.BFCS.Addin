// (c) 2017, 2018, 2019 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<Box3DStorageProvider, IStorageProvider<IBox3D>>();
            registrar.RegisterType<Circle3DStorageProvider, IStorageProvider<ICircle3D>>();
            registrar.RegisterType<ClipSettingsStorageProvider, IStorageProvider<IClipSettings>>();
            registrar.RegisterType<Cube3DStorageProvider, IStorageProvider<ICube3D>>();
            registrar.RegisterType<NumberDoubleStorageProvider, IStorageProvider<INumberDouble>>();
            registrar.RegisterType<NumberIntegerStorageProvider, IStorageProvider<INumberInteger>>();
            registrar.RegisterType<Point3DStorageProvider, IStorageProvider<IPoint3D>>();
            registrar.RegisterType<SingularityStorageProvider, IStorageProvider<ISingularity>>();
            registrar.RegisterType<Trajectory3DStorageProvider, IStorageProvider<ITrajectory3D>>();
            registrar.RegisterType<TrajectorySurface3DStorageProvider, IStorageProvider<ITrajectorySurface3D>>();
            registrar.RegisterType<Vector3DStorageProvider, IStorageProvider<IVector3D>>();
        }

        public static void StorageRegistration(IStorageRegistration storageRegistration)
        {
            storageRegistration.Register<IBox3D>();
            storageRegistration.Register<ICircle3D>();
            storageRegistration.Register<IClipSettings>();
            storageRegistration.Register<ICube3D>();
            storageRegistration.Register<INumberDouble>();
            storageRegistration.Register<INumberInteger>();
            storageRegistration.Register<IPoint3D>();
            storageRegistration.Register<ISingularity>();
            storageRegistration.Register<ITrajectory3D>();
            storageRegistration.Register<ITrajectorySurface3D>();
            storageRegistration.Register<IVector3D>();
        }
    }
}
