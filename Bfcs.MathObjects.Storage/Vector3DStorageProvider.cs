// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Vector3DStorageProvider : StorageProviderBase<IVector3D>
    {
        public Vector3DStorageProvider(Func<IVector3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IVector3D vector)
        {
            for (int i = 0; i < 3; ++i)
            {
                vector.SetAt(i, reader.ReadDouble());
            }
        }

        public override void WriteContent(IVector3D vector, BinaryWriter writer)
        {
            for (int i = 0; i < 3; ++i)
            {
                writer.Write(vector.GetAt(i));
            }
        }
    }
}
