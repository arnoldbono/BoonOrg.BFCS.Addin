// (c) 2018, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class EMatrix3DMapping : IParameterTextMap<IEMatrix3D>
    {
        private readonly IEMatrix3DCreator m_matrixCreator;

        public EMatrix3DMapping(IEMatrix3DCreator matrixCreator)
        {
            m_matrixCreator = matrixCreator;
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out IEMatrix3D variable)
        {
            variable = item as IEMatrix3D;
            return variable != null;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            if (!TryMap(text, container, out IEMatrix3D matrix))
            {
                return false;
            }
            variable = matrix;
            return true;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IEMatrix3D variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            var matrix = m_matrixCreator.Create();
            if (!matrix.Parse(text))
            {
                return false;
            }
            for (int i = 0; i < 3; ++i)
            {
                var column = matrix.GetColumn(i);
                for (int j = 0; j < 3; ++j)
                {
                    var expression = column.GetExpression(j);
                    if (!expression.SubEvaluate(container))
                    {
                        return false;
                    }
                }
            }
            variable = matrix;
            return true;
        }
    }
}
