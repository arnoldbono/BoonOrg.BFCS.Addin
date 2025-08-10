// (c) 2017, 2018, 2019 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Storage;

namespace Bfcs.Expressions.Addin
{
    public class ModuleRegistration : IModuleRegistration
    {
        public string Application => @"BFCS";

        public string Module => @"BFCS.Expressions";

        public string[] ModuleDependencies =>
            [
                @"BFCS.MathObjects",
                @"BoonOrg.DrawingTools"
            ];

        public void Register(ITypeRegistrar registrar)
        {
            Domain.ModuleRegistration.Register(registrar);
            Storage.ModuleRegistration.Register(registrar);
        }

        public void PostRegistration(IResolver resolver)
        {
            var storageRegistration = resolver.Resolve<IStorageRegistration>();
            Storage.ModuleRegistration.StorageRegistration(storageRegistration);
        }
    }
}
