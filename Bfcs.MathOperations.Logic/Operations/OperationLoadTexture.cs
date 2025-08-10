// (c) 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using BoonOrg.DrawingTools.Services;
using BoonOrg.DrawingTools.Textures;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationLoadTexture : Operation
    {
        private readonly ITextureService m_textureService;

        public OperationLoadTexture(IParameterCollection parameters, ITextureService textureService) : base(parameters)
        {
            m_textureService = textureService;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"source", out var source) ||
                !Parameters.GetString(@"name", out var name) ||
                !File.Exists(source))
            {
                return false;
            }

            var texture = container.FindByName<IBitmapTexture>(name);
            if (texture != null)
            {
                return false;
            }

            texture = m_textureService.Read(source, name);
            container.Add(texture);

            return true;
        }
    }
}
