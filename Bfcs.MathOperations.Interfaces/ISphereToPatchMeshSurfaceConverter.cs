// (c) 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface ISphereToPatchMeshSurfaceConverter
    {
        void Convert(ISphere3D sphere, IPatchMeshSurface surface);
    }
}