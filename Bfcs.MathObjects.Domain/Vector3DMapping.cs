// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;

using Bfcs.MathObjects.Creators;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Vector3DMapping : IIdentifiableMapping<IVector3D>
    {
        private readonly IVector3DCreator m_vectorCreator;

        public Vector3DMapping(IVector3DCreator vectorCreator)
        {
            m_vectorCreator = vectorCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out IVector3D variable)
        {
            if (item is IVector3D vector)
            {
                variable = vector;
                return true;
            }
            if (item is IPoint3D point)
            {
                variable = m_vectorCreator.Create(item.Identification.Name, point[0], point[1], point[2]);
                return true;
            }
            if (item is IToPoint pointItem)
            {
                var p = pointItem.ToPoint(container);
                variable = m_vectorCreator.Create(item.Identification.Name, p[0], p[1], p[2]);
                return true;
            }
            if (item is IToVector vectorItem)
            {
                var v = vectorItem.ToVector(container);
                variable = m_vectorCreator.Create(item.Identification.Name, v[0], v[1], v[2]);
                return true;
            }
            variable = default(IVector3D);
            return false;
        }
    }
}
