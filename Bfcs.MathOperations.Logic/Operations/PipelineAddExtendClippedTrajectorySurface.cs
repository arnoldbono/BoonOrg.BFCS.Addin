// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class PipelineAddExtendClippedTrajectorySurface : Operation
    {
        private readonly Func<IExtendClippedTrajectorySurface> m_extendClippedTrajectorySurfaceFunc;
        private readonly IVectorFieldEvaluatorFactory m_vectorFieldEvaluatorFactory;

        public PipelineAddExtendClippedTrajectorySurface(IParameterCollection parameters,
            Func<IExtendClippedTrajectorySurface> extendClippedTrajectorySurfaceFunc,
            IVectorFieldEvaluatorFactory vectorFieldEvaluatorFactory) : base(parameters)
        {
            m_extendClippedTrajectorySurfaceFunc = extendClippedTrajectorySurfaceFunc;
            m_vectorFieldEvaluatorFactory = vectorFieldEvaluatorFactory;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline) ||
                !Parameters.Get(@"vectorfield", container, out IVectorField vectorField))
            {
                return false;
            }

            var vectorFieldEvaluator = m_vectorFieldEvaluatorFactory.Create(vectorField, container);

            var integrationTask = m_extendClippedTrajectorySurfaceFunc();
            integrationTask.Configure(vectorFieldEvaluator);
            integrationPipeline.Add(integrationTask);

            return true;
        }
    }
}
