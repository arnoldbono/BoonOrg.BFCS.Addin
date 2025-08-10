// (c) 2023 Roland Boon

using System;

using Bfcs.Expressions.Creators;

namespace Bfcs.Expressions.Domain.Creators
{
    internal sealed class EPoint3DCreator : IEPoint3DCreator
    {
        private readonly Func<IEPoint3D> m_pointFunc;

        public EPoint3DCreator(Func<IEPoint3D> pointFunc)
        {
            m_pointFunc = pointFunc;
        }

        public IEPoint3D Create()
        {
            return m_pointFunc();
        }
    }
}
