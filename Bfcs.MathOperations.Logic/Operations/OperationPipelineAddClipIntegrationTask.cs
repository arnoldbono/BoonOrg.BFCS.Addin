// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddClipIntegrationTask : Operation
    {
        private readonly Func<IClipIntegrationTask> m_clipIntegrationTaskFunc;
        private readonly IVectorFieldEvaluatorFactory m_vectorFieldEvaluatorFactory;

        public OperationPipelineAddClipIntegrationTask(IParameterCollection parameters,
            Func<IClipIntegrationTask> clipIntegrationTaskFunc,
            IVectorFieldEvaluatorFactory vectorFieldEvaluatorFactory) :
            base(parameters)
        {
            m_clipIntegrationTaskFunc = clipIntegrationTaskFunc;
            m_vectorFieldEvaluatorFactory = vectorFieldEvaluatorFactory;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"pipeline", container, out IIntegrationPipeline pipeline) ||
                !Parameters.Get(@"vectorfield", container, out IVectorField vectorField))
            {
                return false;
            }

            var vectorFieldEvaluator = m_vectorFieldEvaluatorFactory.Create(vectorField, container);

            if (Parameters.GetIdentifiable(@"clipsettings", container, out IClipSettings clipSettings))
            {
                var clipTask = m_clipIntegrationTaskFunc();
                clipTask.Configure(clipSettings, vectorFieldEvaluator);
                pipeline.Add(clipTask);
            }

            return true;
        }
    }
}
