// (c) 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class PipelineAddRefineTrajectorySurface : Operation
    {
        private readonly Func<IRefineTrajectorySurface> m_refineTrajectorySurfaceFunc;

        public PipelineAddRefineTrajectorySurface(IParameterCollection parameters,
            Func<IRefineTrajectorySurface> refineTrajectorySurfaceFunc) : base(parameters)
        {
            m_refineTrajectorySurfaceFunc = refineTrajectorySurfaceFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline))
            {
                return false;
            }

            Parameters.Get(@"accuracy", container, out double accuracy);
            if (accuracy <= 0.0)
            {
                accuracy = 0.01;
            }

            var integrationTask = m_refineTrajectorySurfaceFunc();
            integrationTask.Configure(accuracy);
            integrationPipeline.Add(integrationTask);

            return true;
        }
    }
}
