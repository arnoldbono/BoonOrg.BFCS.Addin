// (c) 2023 Roland Boon

using System;
using System.Collections.Generic;

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class PatchMeshSurface : MathObject, IPatchMeshSurface
    {
        private readonly Func<IPatchMesh> m_patchMeshFunc;

        private readonly List<IPatchMesh> m_patchMeshes = new();

        public int Count => m_patchMeshes.Count;

        public PatchMeshSurface(IIdentity identity, Func<IPatchMesh> patchMeshFunc) : base(identity)
        {
            m_patchMeshFunc = patchMeshFunc;
        }

        public IEnumerable<IPatchMesh> PatchMeshes => m_patchMeshes;

        public void Clear() => m_patchMeshes.Clear();

        public IPatchMesh Add()
        {
            var patchMesh = m_patchMeshFunc();
            Add(patchMesh);
            return patchMesh;
        }

        public void Add(IPatchMesh patchMesh)
        {
            m_patchMeshes.Add(patchMesh);
        }

        public void Remove(IPatchMesh patchMesh)
        {
            m_patchMeshes.Remove(patchMesh);
        }
    }
}
