// (c) 2018. 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Visualization;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;
using System;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddColorCollection : Operation
    {
        private readonly Func<IColor> m_colorFunc;

        public OperationAddColorCollection(IParameterCollection parameters, Func<IColor> colorFunc) :
            base(parameters)
        {
            m_colorFunc = colorFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name))
            {
                return false;
            }

            var colors = Parameters.GetIdentifiableOrCreate<IColorCollection>(@name, container);

            int colorIndex = 1;
            while (true)
            {
                if (!GetColor($@"color{colorIndex}", container, out IColor color))
                {
                    break;
                }
                colors.Add(color);
                ++colorIndex;
            }

            return true;
        }

        private bool GetColor(string parameterName, IIdentifiableContainer container, out IColor color)
        {
            IParameter parameter = Parameters.GetParameter(parameterName);
            if (parameter == null || !Parameters.Get(parameter, container, out IPoint point))
            {
                color = null;
                return false;
            }

            color = m_colorFunc();
            color.Set(GetColorValue(point[0]), GetColorValue(point[1]), GetColorValue(point[2]));
            return true;
        }

        private byte GetColorValue(double colorValue) => (byte) (colorValue * 255.0);
    }
}
