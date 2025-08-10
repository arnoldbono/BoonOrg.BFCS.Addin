// (c) 2018 Roland Boon

using System.Diagnostics;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationExecute : Operation
    {
        public OperationExecute(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            var process = new Process();
            var startInfo = new ProcessStartInfo
            {
                WindowStyle = ProcessWindowStyle.Hidden,
                WorkingDirectory = GetParameter(@"workingDirectory"),
                FileName = GetParameter(@"command"),
                Arguments = GetParameter(@"arguments")
            };

            process.StartInfo = startInfo;
            process.Start();
            process.WaitForExit();

            return true;
        }

        private string GetParameter(string parameterName)
        {
            Parameters.GetString(parameterName, out string parameter);

            if (parameter.Length >= 2 && parameter.StartsWith(@"""") && parameter.EndsWith(@""""))
            {
                parameter = parameter.Substring(1, parameter.Length - 2).Trim();
            }

            return parameter;
        }
    }
}
