// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Box3DStorageProvider : StorageProviderBase<IBox3D>
    {
        public Box3DStorageProvider(Func<IBox3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IBox3D box)
        {
            Read(box.Minimum, reader);
            Read(box.Maximum, reader);
        }

        public override void WriteContent(IBox3D box, BinaryWriter writer)
        {
            Write(box.Minimum, writer);
            Write(box.Maximum, writer);
        }
    }
}
