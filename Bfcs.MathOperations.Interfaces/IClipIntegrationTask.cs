// (c) 2018, 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IClipIntegrationTask : IIntegrationTask, IHasPreIntegrationTask, IHasPostIntegrationStepTask
    {
        void Configure(IClipSettings clipSettings, IVectorFieldEvaluator vectorFieldEvaluator);
    }
}
