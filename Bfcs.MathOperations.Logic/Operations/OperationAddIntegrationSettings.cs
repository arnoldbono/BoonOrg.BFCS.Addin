// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddIntegrationSettings : Operation
    {
        public OperationAddIntegrationSettings(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"out", out string name))
            {
                return false;
            }

            var integrationSettings = Parameters.GetIdentifiableOrCreate<IIntegrationSettings>(name, container);

            if (!Parse(integrationSettings, Parameters, container))
            {
                return false;
            }

            return true;
        }

        private bool Parse(IIntegrationSettings integrationSettings, IParameterCollection parameters, IIdentifiableContainer container)
        {
            if (parameters.Get(@"accuracy", container, out double accuracy))
            {
                integrationSettings.AdaptiveAccuracy = accuracy;
            }

            if (parameters.GetBool(@"adaptive", out bool adaptive))
            {
                integrationSettings.Adaptive = adaptive;
            }

            if (parameters.Get(@"stepsize", container, out double stepsize) ||
                parameters.Get(@"stepsizeline", container, out stepsize))
            {
                integrationSettings.StepSize = stepsize;
            }

            if (parameters.GetInt(@"steps", out var steps) ||
                parameters.GetInt(@"imaxline", out steps))
            {
                integrationSettings.Steps = steps;
            }

            return true;
        }
    }
}
