// (c) 2016, 2018 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ISphere3D : IMathObject, IDistance
    {
        IPoint Origin { get; set; }

        double Radius { get; set; }

        double MinZ { get; set; }

        double MaxZ { get; set; }

        double ThetaMax { get; set; }
    }
}
