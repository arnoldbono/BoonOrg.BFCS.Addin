// (c) 2017 Roland Boon

using System.Collections.Generic;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IPolyline3D : IMathObject, IList<IPoint>
    {
        IPoint SelectedPoint { get; set; }
    }
}
