// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class NumberIntegerStorageProvider : StorageProviderBase<INumberInteger>
    {
        public NumberIntegerStorageProvider(Func<INumberInteger> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, INumberInteger number)
        {
            number.Value = reader.ReadInt32();
        }

        public override void WriteContent(INumberInteger number, BinaryWriter writer)
        {
            writer.Write(number.Value);
        }
    }
}
