// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class NumberDoubleStorageProvider : StorageProviderBase<INumberDouble>
    {
        public NumberDoubleStorageProvider(Func<INumberDouble> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, INumberDouble number)
        {
            number.Value = reader.ReadDouble();
        }

        public override void WriteContent(INumberDouble number, BinaryWriter writer)
        {
            writer.Write(number.Value);
        }
    }
}
