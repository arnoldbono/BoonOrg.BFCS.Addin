// (c) 2017, 2018, 2019 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Storage;

namespace Bfcs.Expressions.Storage
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<ExpressionStorageProvider, IStorageProvider<IExpression>>();
            registrar.RegisterType<EVector3DStorageProvider, IStorageProvider<IEVector3D>>();
            registrar.RegisterType<EMatrix3DStorageProvider, IStorageProvider<IEMatrix3D>>();
            registrar.RegisterType<EPoint3DStorageProvider, IStorageProvider<IEPoint3D>>();
        }

        public static void StorageRegistration(IStorageRegistration storageRegistration)
        {
            storageRegistration.Register<IExpression>();
            storageRegistration.Register<IEVector3D>();
            storageRegistration.Register<IEMatrix3D>();
            storageRegistration.Register<IEPoint3D>();
        }
    }
}
