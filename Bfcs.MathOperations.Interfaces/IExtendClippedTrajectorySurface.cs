// (c) 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IExtendClippedTrajectorySurface : IIntegrationTask, IHasCollectTrajectories
    {
        void Configure(IVectorFieldEvaluator vectorFieldEvaluator);
    }
}
