// (c) 2018, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class EPoint3DMapping : IParameterTextMap<IEPoint3D>
    {
        private readonly IEPoint3DCreator m_pointCreator;

        public EPoint3DMapping(IEPoint3DCreator pointCreator)
        {
            m_pointCreator = pointCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out IEPoint3D variable)
        {
            variable = null;
            if (item is IEPoint3D point)
            {
                variable = point;
                return true;
            }

            return false;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            if (!TryMap(text, container, out IEPoint3D point))
            {
                return false;
            }

            variable = point;
            return true;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IEPoint3D variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text) ||
                !text.StartsWith("[") ||
                !EPoint3D.GetParameters(text, out string pointParameters, out string remainder) ||
                !string.IsNullOrEmpty(remainder))
            {
                return false;
            }
            var point = m_pointCreator.Create();
            if (!point.Parse($@"[{pointParameters}]"))
            {
                return false;
            }
            for (int i = 0; i < 3; ++i)
            {
                var expression = point.GetExpression(i);
                if (expression.DependsOnPosition(container))
                {
                    return false;
                }
            }
            variable = point;
            return true;
        }
    }
}
