// (c) 2017, 2023 Roland Boon

using System;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Creators
{
    internal sealed class EVector3DCreator : IEVector3DCreator
    {
        private readonly Func<IEVector3D> m_vectorFunc;

        public EVector3DCreator(Func<IEVector3D> vectorFunc)
        {
            m_vectorFunc = vectorFunc;
        }

        public IEVector3D Create()
        {
            return m_vectorFunc();
        }
    }
}
