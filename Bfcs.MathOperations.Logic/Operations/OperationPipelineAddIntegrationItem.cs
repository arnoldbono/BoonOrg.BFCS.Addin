// (c) 2017, 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddIntegrationItem : Operation
    {
        private readonly Func<IIntegrationItem> m_integrationItemFunc;
        private readonly IVectorFieldEvaluatorFactory m_vectorFieldEvaluatorFactory;

        public OperationPipelineAddIntegrationItem(IParameterCollection parameters,
            Func<IIntegrationItem> integrationItemFunc,
            IVectorFieldEvaluatorFactory vectorFieldEvaluatorFactory) : base(parameters)
        {
            m_integrationItemFunc = integrationItemFunc;
            m_vectorFieldEvaluatorFactory = vectorFieldEvaluatorFactory;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"integrationSettings", out var integrationSettingsName) ||
                !Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline) ||
                !Parameters.Get(@"vectorfield", container, out IVectorField vectorField) ||
                !Parameters.Get(@"item", container, out IIdentifiable item))
            {
                return false;
            }

            var vectorFieldEvaluator = m_vectorFieldEvaluatorFactory.Create(vectorField, container);

            var integrationSettings = Parameters.GetIdentifiableOrCreate<IIntegrationSettings>(integrationSettingsName, container);

            var integrationItem = m_integrationItemFunc();
            integrationItem.Configure(item, integrationSettings, vectorFieldEvaluator);

            integrationPipeline.Add(integrationItem);

            return true;
        }
    }
}
