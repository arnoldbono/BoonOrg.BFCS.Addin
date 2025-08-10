// (c) 2016, 2017, 2018 Roland Boon

using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    public interface IClipSettings : IMathObject
    {
        IReadOnlyList<IDistance> DistanceItems { get; }

        void Add(IDistance item);

        void Remove(IDistance item);

        bool Picard { get; set; }

        bool Adaptive { get; set; }

        double AdaptiveAccuracy { get; set; }

        bool DistanceNorm { get; set; }

        int MaxIterations { get; set; }
    }
}
