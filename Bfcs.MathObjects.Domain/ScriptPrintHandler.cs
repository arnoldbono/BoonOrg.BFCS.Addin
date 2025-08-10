// (c) 2017 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Commands;
using BoonOrg.Scripting;
using BoonOrg.Functions.Creators;

using Bfcs.MathObjects.Operations;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class ScriptPrintHandler : IScriptCommandHandler
    {
        private readonly IParameterCreator m_parameterCreator;
        private readonly IResolver m_resolver;

        public string[] Keywords => new string[] { @"print" };

        public ScriptPrintHandler(IParameterCreator parameterCreator, IResolver resolver)
        {
            m_parameterCreator = parameterCreator;
            m_resolver = resolver;
        }

        public bool Parse(IIdentifiableContainer container, IMessageHandler messageHandler, IScriptCommand command)
        {
            string parameters = command.Text;

            string name;
            if (parameters.StartsWith(@""""))
            {
                if (parameters.Length == 1 || !parameters.EndsWith(@""""))
                {
                    return false;
                }
                name = Guid.NewGuid().ToString();
                parameters = parameters.Substring(1, parameters.Length - 2);
            }
            else
            {
                int index = parameters.IndexOf(':');
                if (index < 0)
                {
                    return false;
                }
                name = parameters.Substring(0, index).Trim();
                parameters = string.Empty;
            }

            var operation = m_resolver.Resolve<IOperationPrint>();
            operation.SetMessageHandler(messageHandler);
            operation.Parameters.Add(m_parameterCreator.Create(name, parameters));

            command.AddFunctionCall(operation);
            return true;
        }
    }
}
