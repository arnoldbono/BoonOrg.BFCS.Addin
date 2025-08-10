// (c) 2017 Roland Boon

using System.Linq;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Commands;

using Bfcs.MathObjects.Operations;

namespace Bfcs.MathObjects.Domain.Operations
{
    internal sealed class OperationPrint : Operation, IOperationPrint
    {
        private IMessageHandler m_messageHandler;

        public string[] Keywords => new string[] { @"print" };

        public OperationPrint(IParameterCollection parameters) : base(parameters)
        {
        }

        public void SetMessageHandler(IMessageHandler messageHandler)
        {
            m_messageHandler = messageHandler;
        }


        public override bool Execute(IIdentifiableContainer container)
        {
            IParameter parameter = Parameters.FirstOrDefault();
            if (parameter == null || m_messageHandler == null)
            {
                return false;
            }

            if (!string.IsNullOrEmpty(parameter.Text))
            {
                m_messageHandler.SendResult(parameter.Text);
                return true;
            }

            string name = parameter.Identification.Name;
            var identifiable = container.FindByName<IIdentifiable>(name);
            if (identifiable == null)
            {
                return false;
            }
            string message;
            if (identifiable is IVector3D vector)
            {
                message = $"Vector: {name} : {vector.ToVector()}";
            }
            else if (identifiable is IPoint3D point)
            {
                IPoint location = point.ToPoint();
                message = $"Location: {name} : [{location[0]},{location[1]},{location[2]}]";
            }
            else if (identifiable is ISingularity singularity)
            {
                IPoint location = singularity.Location;
                message = $"Singularity: {name} : [{location[0]},{location[1]},{location[2]}]";
            }
            else if (identifiable is IParameter containerParameter)
            {
                message = $"Parameter: {name} : {containerParameter.Text}";
            }
            else
            {
                message = $"Parameter: {name} : {identifiable}";
            }
            m_messageHandler.SendResult(message);
            return true;
        }
    }
}
