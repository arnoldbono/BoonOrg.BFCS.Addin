// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Cube3DStorageProvider : StorageProviderBase<ICube3D>
    {
        public Cube3DStorageProvider(Func<ICube3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, ICube3D cube)
        {
            Read(cube.Center, reader);
            cube.SideLength = reader.ReadDouble();
        }

        public override void WriteContent(ICube3D cube, BinaryWriter writer)
        {
            Write(cube.Center, writer);
            writer.Write(cube.SideLength);
        }
    }
}
