// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationPipelineAddFindIsolines : Operation
    {
        private readonly Func<IFindIsolines> m_findIsolinesFunc;

        public OperationPipelineAddFindIsolines(IParameterCollection parameters,
            Func<IFindIsolines> findIsolinesFunc) : base(parameters)
        {
            m_findIsolinesFunc = findIsolinesFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"pipeline", container, out IIntegrationPipeline integrationPipeline) ||
                !Parameters.GetValue(@"length", out double length) ||
                length <= 0.0)
            {
                return false;
            }

            var findIsolines = m_findIsolinesFunc();
            findIsolines.Configure(length);
            integrationPipeline.Add(findIsolines);

            return true;
        }
    }
}
