// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class SingularityStorageProvider : StorageProviderBase<ISingularity>
    {
        public SingularityStorageProvider(Func<ISingularity> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, ISingularity singularity)
        {
            Read(singularity.Location, reader);

            for (int i = 0; i < 3; ++i)
            {
                Read(singularity.GetEigenvector(i), reader);
            }

            for (int i = 0; i < 3; ++i)
            {
                Read(singularity.Jacobian.GetColumn(i), reader);
            }
        }

        public override void WriteContent(ISingularity singularity, BinaryWriter writer)
        {
            Write(singularity.Location, writer);

            for (int i = 0; i < 3; ++i)
            {
                Write(singularity.GetEigenvector(i), writer);
            }

            for (int i = 0; i < 3; ++i)
            {
                Write(singularity.Jacobian.GetColumn(i), writer);
            }
        }
    }
}
