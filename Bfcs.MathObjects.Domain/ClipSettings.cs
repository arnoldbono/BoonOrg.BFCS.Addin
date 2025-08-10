// (c) 2016, 2017 Roland Boon

using System.Collections.Generic;

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// A list of objects that compute a distance.
    /// </summary>
    internal sealed class ClipSettings : MathObject, IClipSettings
	{
        private readonly List<IDistance> m_items = new List<IDistance>();

        public bool Picard { get; set; }

        public bool Adaptive { get; set; }

        public double AdaptiveAccuracy { get; set; }

        public bool DistanceNorm { get; set; }

        public int MaxIterations { get; set; }

        public IReadOnlyList<IDistance> DistanceItems => m_items;

        public ClipSettings(IIdentity identity) : base(identity)
		{
			Adaptive = false;
			AdaptiveAccuracy = 1.0E-8;
			Picard = false;
			DistanceNorm = true;
			MaxIterations = 100;
        }

        public void Add(IDistance item)
        {
            m_items.Add(item);
        }

        public void Remove(IDistance item)
        {
            m_items.Remove(item);
        }
    }
}
