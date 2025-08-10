// (c) 2017 Roland Boon

using BoonOrg.Commands;
using BoonOrg.Functions;

namespace Bfcs.MathObjects.Operations
{
    public interface IOperationPrint : IOperation
    {
        void SetMessageHandler(IMessageHandler messageHandler);
    }
}
