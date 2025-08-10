// (c) 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using BoonOrg.Geometry.Visualization;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddMaterial : Operation
    {
        private readonly Func<IColour> m_colourFunc;
        private readonly Func<IMaterial> m_materialFunc;

        public OperationAddMaterial(IParameterCollection parameters, Func<IColour> colourFunc, Func<IMaterial> materialFunc) : base(parameters)
        {
            m_colourFunc = colourFunc;
            m_materialFunc = materialFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetValue(@"red", out double red) ||
                !Parameters.GetValue(@"green", out double green) ||
                !Parameters.GetValue(@"blue", out double blue) ||
                !Parameters.GetValue(@"metallic", out double metallic) ||
                !Parameters.GetValue(@"roughness", out double roughness) ||
                !Parameters.GetString(@"name", out var name))
            {
                return false;
            }

            var material = container.FindByName<IMaterial>(name);
            if (material != null)
            {
                return false;
            }

            var colour = m_colourFunc();
            colour.Set((float)red, (float)green, (float)blue);

            material = m_materialFunc();
            material.Identification.Rename(name);
            material.PbrProperty.Colour = colour;
            material.PbrProperty.MetallicRatio = (float)metallic;
            material.PbrProperty.RoughnessRatio = (float)roughness;
            container.Add(material);

            return true;
        }
    }
}
