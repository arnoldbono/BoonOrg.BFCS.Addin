// (c) 2017, 2018, 2019 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Functions;

namespace Bfcs.MathOperations.Addin
{
    public class ModuleRegistration : IModuleRegistration
    {
        public string Application => @"BFCS";

        public string Module => @"BFCS.MathOperations";

        public string[] ModuleDependencies => new string[]
            {
                @"BFCS.Expressions",
                @"BFCS.MathOperations"
            };

        public void Register(ITypeRegistrar registrar)
        {
            Domain.ModuleRegistration.Register(registrar);
            Logic.ModuleRegistration.Register(registrar);
        }

        public void PostRegistration(IResolver resolver)
        {
            var registrar = resolver.Resolve<IFunctionCallRegistrar>();
            Logic.ModuleRegistration.FunctionRegistration(registrar);
        }
    }
}
