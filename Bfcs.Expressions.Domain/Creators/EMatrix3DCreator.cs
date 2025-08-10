// (c) 2017, 2023 Roland Boon

using System;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Creators
{
    internal sealed class EMatrix3DCreator : IEMatrix3DCreator
    {
        private readonly Func<IEMatrix3D> m_matrixFunc;

        public EMatrix3DCreator(Func<IEMatrix3D> matrixFunc)
        {
            m_matrixFunc = matrixFunc;
        }

        public IEMatrix3D Create()
        {
            return m_matrixFunc();
        }
    }
}
