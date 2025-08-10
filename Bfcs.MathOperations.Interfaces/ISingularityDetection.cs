// (c) 2023 Roland Boon

namespace Bfcs.MathOperations
{
    public interface ISingularityDetection : IHasPostIntegrationStepTask
    {
        void Configure(double threshold);
    }
}
