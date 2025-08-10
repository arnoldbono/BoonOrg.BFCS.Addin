// (c) 2017, 2023 Roland Boon

using System;

using Bfcs.MathObjects.Creators;

namespace Bfcs.MathObjects.Domain.Creators
{
    internal sealed class Vector3DCreator : IVector3DCreator
    {
        private readonly Func<IVector3D> m_vectorFunc;

        public Vector3DCreator(Func<IVector3D> vectorFunc)
        {
            m_vectorFunc = vectorFunc;
        }

        public IVector3D Create()
        {
            return m_vectorFunc();
        }

        public IVector3D Create(double x, double y, double z)
        {
            var vector = m_vectorFunc();
            vector.Set(x, y, z);
            return vector;
        }

        public IVector3D Create(string name, double x, double y, double z)
        {
            var vector = m_vectorFunc();
            vector.Set(name, x, y, z);
            return vector;
        }
    }
}
