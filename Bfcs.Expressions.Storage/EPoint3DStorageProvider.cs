// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.Expressions.Storage
{
    internal class EPoint3DStorageProvider : StorageProviderBase<IEPoint3D>
    {
        public EPoint3DStorageProvider(Func<IEPoint3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IEPoint3D point)
        {
            point[0].Set(reader.ReadString());
            point[1].Set(reader.ReadString());
            point[2].Set(reader.ReadString());
        }

        public override void WriteContent(IEPoint3D point, BinaryWriter writer)
        {
            writer.Write(point[0].ExpressionString);
            writer.Write(point[1].ExpressionString);
            writer.Write(point[2].ExpressionString);
        }
    }
}
