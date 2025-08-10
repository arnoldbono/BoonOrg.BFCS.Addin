// (c) 2018, 2023 Roland Boon

namespace Bfcs.MathOperations
{
    public interface IRefineTrajectorySurface : IIntegrationTask, IHasPostIntegrationTask, IHasCollectTrajectories
    {
        void Configure(double accuracy);
    }
}
