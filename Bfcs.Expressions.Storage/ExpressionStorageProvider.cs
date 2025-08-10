// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;

namespace Bfcs.Expressions.Storage
{
    internal sealed class ExpressionStorageProvider : StorageProviderBase<IExpression>
    {
        public ExpressionStorageProvider(Func<IExpression> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IExpression expression)
        {
            expression.ExpressionString = reader.ReadString();
        }

        public override void WriteContent(IExpression expression, BinaryWriter writer)
        {
            writer.Write(expression.ExpressionString);
        }
    }
}
