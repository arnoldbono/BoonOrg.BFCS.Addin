// (c) 2018, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class EVector3DMapping : IParameterTextMap<IEVector3D>
    {
        private readonly IEVector3DCreator m_vectorCreator;

        public EVector3DMapping(IEVector3DCreator vectorCreator)
        {
            m_vectorCreator = vectorCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out IEVector3D variable)
        {
            variable = item as IEVector3D;
            return variable != null;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            if (!TryMap(text, container, out IEVector3D vector))
            {
                return false;
            }
            variable = vector;
            return true;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IEVector3D variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text) ||
                !text.StartsWith("[") ||
                !EPoint3D.GetParameters(text, out string vectorParameters, out string remainder) ||
                !string.IsNullOrEmpty(remainder))
            {
                return false;
            }
            var vector = m_vectorCreator.Create();
            if (!vector.Parse($@"[{vectorParameters}]"))
            {
                return false;
            }
            for (int i = 0; i < 3; ++i)
            {
                var expression = vector.GetExpression(i);
                if (!expression.SubEvaluate(container))
                {
                    return false;
                }
            }
            variable = vector;
            return true;
        }
    }
}
