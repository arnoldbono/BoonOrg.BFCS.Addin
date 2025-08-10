// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Circle3DStorageProvider : StorageProviderBase<ICircle3D>
    {
        public Circle3DStorageProvider(Func<ICircle3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, ICircle3D circle)
        {
            Read(circle.Center, reader);
            Read(circle.Normal, reader);
            circle.Radius = reader.ReadDouble();
            circle.Disk = reader.ReadBoolean();
        }

        public override void WriteContent(ICircle3D circle, BinaryWriter writer)
        {
            Write(circle.Center, writer);
            Write(circle.Normal, writer);
            writer.Write(circle.Radius);
            writer.Write(circle.Disk);
        }
    }
}
