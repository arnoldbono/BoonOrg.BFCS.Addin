// (c) 2017, 2018, 2019, 2023 Roland Boon

using BoonOrg.Registrations;
using BoonOrg.Functions;

using Bfcs.Expressions.Domain.Creators;
using Bfcs.Expressions.Creators;
using Bfcs.Expressions.Domain.Mappings;

namespace Bfcs.Expressions.Domain
{
    public static class ModuleRegistration
    {
        public static void Register(ITypeRegistrar registrar)
        {
            registrar.RegisterType<Expression, IExpression>();
            registrar.RegisterType<ExpressionEvaluator, IExpressionEvaluator>();
            registrar.RegisterType<EPoint3D, IEPoint3D>();
            registrar.RegisterType<EVector3D, IEVector3D>();
            registrar.RegisterType<EMatrix3D, IEMatrix3D>();

            registrar.RegisterType<ExpressionCreator, IExpressionCreator>();
            registrar.RegisterType<EPoint3DCreator, IEPoint3DCreator>();
            registrar.RegisterType<EVector3DCreator, IEVector3DCreator>();
            registrar.RegisterType<EMatrix3DCreator, IEMatrix3DCreator>();

            registrar.RegisterType<DoubleMapping, IParameterTextMap<double>>();
            registrar.RegisterType<IntMapping, IParameterTextMap<int>>();
            registrar.RegisterType<EPoint3DMapping, IParameterTextMap<IEPoint3D>>();
            registrar.RegisterType<EVector3DMapping, IParameterTextMap<IEVector3D>>();
            registrar.RegisterType<EMatrix3DMapping, IParameterTextMap<IEMatrix3D>>();
            registrar.RegisterType<StringArrayMapping, IParameterTextMap<string[]>>();

            registrar.RegisterType<DoubleMapping, IIdentifiableMapping<double>>();
            registrar.RegisterType<IntMapping,  IIdentifiableMapping<int>>();
            registrar.RegisterType<EPoint3DMapping, IIdentifiableMapping<IEPoint3D>>();
            registrar.RegisterType<EVector3DMapping, IIdentifiableMapping<IEVector3D>>();
            registrar.RegisterType<EMatrix3DMapping, IIdentifiableMapping<IEMatrix3D>>();

            registrar.RegisterType<DoubleMapping, IParameterTextMap>();
            registrar.RegisterType<IntMapping, IParameterTextMap>();
            registrar.RegisterType<EPoint3DMapping, IParameterTextMap>();
            registrar.RegisterType<EVector3DMapping, IParameterTextMap>();
            registrar.RegisterType<EMatrix3DMapping, IParameterTextMap>();
        }
    }
}
