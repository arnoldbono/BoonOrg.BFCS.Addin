// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Identification;
using BoonOrg.Storage;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Storage
{
    internal abstract class StorageProviderBase<T> : StorageProvider<T> where T : class, IIdentifiable
    {
        public StorageProviderBase(Func<T> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        protected static void Read(IVector vector, BinaryReader reader)
        {
            vector.SetAt(0, reader.ReadDouble());
            vector.SetAt(1, reader.ReadDouble());
            vector.SetAt(2, reader.ReadDouble());
        }

        protected static void Read(IPoint point, BinaryReader reader)
        {
            point.SetAt(0, reader.ReadDouble());
            point.SetAt(1, reader.ReadDouble());
            point.SetAt(2, reader.ReadDouble());
        }

        protected static void Write(IVector vector, BinaryWriter writer)
        {
            writer.Write(vector[0]);
            writer.Write(vector[1]);
            writer.Write(vector[2]);
        }

        protected static void Write(IPoint point, BinaryWriter writer)
        {
            writer.Write(point[0]);
            writer.Write(point[1]);
            writer.Write(point[2]);
        }
    }
}
