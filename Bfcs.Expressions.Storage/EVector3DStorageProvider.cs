// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.Expressions.Storage
{
    internal class EVector3DStorageProvider : StorageProviderBase<IEVector3D>
    {
        public EVector3DStorageProvider(Func<IEVector3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IEVector3D vector)
        {
            vector[0].Set(reader.ReadString());
            vector[1].Set(reader.ReadString());
            vector[2].Set(reader.ReadString());
        }

        public override void WriteContent(IEVector3D vector, BinaryWriter writer)
        {
            writer.Write(vector[0].ExpressionString);
            writer.Write(vector[1].ExpressionString);
            writer.Write(vector[2].ExpressionString);
        }
    }
}
