// (c) 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IDistance : IIdentifiable
    {
        double Distance(IPoint point);
    }
}
