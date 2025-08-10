// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.Expressions.Storage
{
    internal class EMatrix3DStorageProvider : StorageProviderBase<IEMatrix3D>
    {
        public EMatrix3DStorageProvider(Func<IEMatrix3D> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IEMatrix3D matrix)
        {
            matrix.GetColumn(0)[0].Set(reader.ReadString());
            matrix.GetColumn(0)[1].Set(reader.ReadString());
            matrix.GetColumn(0)[2].Set(reader.ReadString());
            matrix.GetColumn(1)[0].Set(reader.ReadString());
            matrix.GetColumn(1)[1].Set(reader.ReadString());
            matrix.GetColumn(1)[2].Set(reader.ReadString());
            matrix.GetColumn(2)[0].Set(reader.ReadString());
            matrix.GetColumn(2)[1].Set(reader.ReadString());
            matrix.GetColumn(2)[2].Set(reader.ReadString());
        }

        public override void WriteContent(IEMatrix3D matrix, BinaryWriter writer)
        {
            writer.Write(matrix.GetColumn(0)[0].ExpressionString);
            writer.Write(matrix.GetColumn(0)[1].ExpressionString);
            writer.Write(matrix.GetColumn(0)[2].ExpressionString);
            writer.Write(matrix.GetColumn(1)[0].ExpressionString);
            writer.Write(matrix.GetColumn(1)[1].ExpressionString);
            writer.Write(matrix.GetColumn(1)[2].ExpressionString);
            writer.Write(matrix.GetColumn(2)[0].ExpressionString);
            writer.Write(matrix.GetColumn(2)[1].ExpressionString);
            writer.Write(matrix.GetColumn(2)[2].ExpressionString);
        }
    }
}
