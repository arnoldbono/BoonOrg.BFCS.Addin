// (c) 2023 Roland Boon

using System.Collections.Generic;

namespace Bfcs.MathObjects
{
    /// <summary>
    /// IPatchMeshSurface is collection of patch meshes that may or may not be connected.
    /// </summary>
    public interface IPatchMeshSurface : IMathObject
    {
        int Count { get; }

        IEnumerable<IPatchMesh> PatchMeshes { get; }

        void Clear();

        IPatchMesh Add();

        void Add(IPatchMesh mesh);

        void Remove(IPatchMesh mesh);
    }
}
