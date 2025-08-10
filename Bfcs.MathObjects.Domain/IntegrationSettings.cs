// (c) 1993, 2011, 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Registrations;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// The integration settings.
	/// </summary>
	internal sealed class IntegrationSettings : MathObject, IIntegrationSettings
	{
        private readonly IResolver m_resolver;

        private IntegrationTechnique m_technique;
        private IIntegrationMethod m_method;

        public double StepSize { get; set; }

        public double RefineLength { get; set; } = 0.0;

        public int Steps { get; set; }

        public bool Adaptive { get; set; }

        public double AdaptiveAccuracy { get; set; }

        public IntegrationTechnique Technique
        {
            get { return m_technique; }
            set
            {
                m_technique = value;
                m_method = null;
            }
        }

        public IntegrationSettings(IIdentity identity, IResolver resolver) : base(identity)
		{
            m_resolver = resolver;

            StepSize = 0.01;
			Steps = 100;
			Adaptive = true;
			AdaptiveAccuracy = 1.0E-8;
			Technique = IntegrationTechnique.RK4;
        }

        public void CopyFrom(IIntegrationSettings integrationSettings)
        {
            StepSize = integrationSettings.StepSize;
            Steps = integrationSettings.Steps;
            Adaptive = integrationSettings.Adaptive;
            AdaptiveAccuracy = integrationSettings.AdaptiveAccuracy;
            Technique = integrationSettings.Technique;
        }

        public IIntegrationMethod GetMethod()
        {
            if (m_method != null)
            {
                return m_method;
            }
            if (Technique == IntegrationTechnique.Linear)
            {
                m_method = m_resolver.Resolve<IIntegrationMethodLinear>();
                return m_method;
            }
            // (Technique == IntegrationTechnique.RK4)
            m_method = m_resolver.Resolve<IIntegrationMethodRK4>();
            return m_method;
        }
    }
}
