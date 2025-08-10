// (c) 2018 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Point3DStorageProvider : StorageProviderBase<IPoint3D>
    {
        public Point3DStorageProvider(Func<IPoint3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IPoint3D point)
        {
            for (int i = 0; i < 3; ++i)
            {
                point.SetAt(i, reader.ReadDouble());
            }
        }

        public override void WriteContent(IPoint3D point, BinaryWriter writer)
        {
            for (int i = 0; i < 3; ++i)
            {
                writer.Write(point.GetAt(i));
            }
        }
    }
}
