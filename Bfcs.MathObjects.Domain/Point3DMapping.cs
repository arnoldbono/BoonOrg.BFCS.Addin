// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;

using Bfcs.MathObjects.Creators;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Point3DMapping : IIdentifiableMapping<IPoint3D>
    {
        private readonly IPoint3DCreator m_pointCreator;

        public Point3DMapping(IPoint3DCreator pointCreator)
        {
            m_pointCreator = pointCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out IPoint3D variable)
        {
            if (item is IPoint3D point)
            {
                variable = point;
                return true;
            }
            if (item is IVector3D vector)
            {
                variable = m_pointCreator.Create(item.Identification.Name, vector[0], vector[1], vector[2]);
                return true;
            }
            if (item is IToPoint pointItem)
            {
                var p = pointItem.ToPoint(container);
                variable = m_pointCreator.Create(item.Identification.Name, p[0], p[1], p[2]);
                return true;
            }
            if (item is IToVector vectorItem)
            {
                var v = vectorItem.ToVector(container);
                variable = m_pointCreator.Create(item.Identification.Name, v[0], v[1], v[2]);
                return true;
            }
            variable = default(IPoint3D);
            return false;
        }
    }
}
