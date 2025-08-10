// (c) 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using BoonOrg.DrawingTools.Textures;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationImportTexture : Operation
    {
        private readonly IBitmapTextureSkyHook m_bitmapTextureSkyHook;

        public OperationImportTexture(IParameterCollection parameters, IBitmapTextureSkyHook bitmapTextureSkyHook) : base(parameters)
        {
            m_bitmapTextureSkyHook = bitmapTextureSkyHook;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"source", out var sourcePath) ||
                !File.Exists(sourcePath) ||
                !Parameters.GetString(@"name", out var textureName) ||
                string.Compare(Path.GetExtension(sourcePath), @".xml", true) != 0)
            {
                return false;
            }

            var texture = container.FindByName<IBitmapTexture>(textureName);
            if (texture != null)
            {
                // Should not already exist.
                return false;
            }

            using (var stream = File.OpenRead(sourcePath))
            {
                m_bitmapTextureSkyHook.LoadTextureFile(stream, textureName);
            }
            texture = m_bitmapTextureSkyHook.BitmapTexture;
            container.Add(texture);

            return true;
        }
    }
}
