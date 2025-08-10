// (c) 2016, 2017, 2018 Roland Boon

namespace Bfcs.MathObjects
{
    /// <summary>
    /// The integration settings.
	/// </summary>
	public interface IIntegrationSettings : IMathObject
    {
        double StepSize { get; set; }

        double RefineLength { get; set; }

        int Steps { get; set; }

        bool Adaptive { get; set; }

        double AdaptiveAccuracy { get; set; }

        IntegrationTechnique Technique { get; set; }

        IIntegrationMethod GetMethod();
    }
}
