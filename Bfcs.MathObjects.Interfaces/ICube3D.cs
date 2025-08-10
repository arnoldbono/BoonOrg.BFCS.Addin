// (c) 2018 Roland Boon

using System;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ICube3D : IMathObject, ICloneable, IRelocateable, IDistance
    {
        double SideLength { get; set; }

        IPoint Center { get; }

        IPoint Minimum { get; }

        IPoint Maximum { get; }
    }
}
