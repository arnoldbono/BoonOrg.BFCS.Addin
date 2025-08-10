// (c) 2017 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ITriangle3D
    {
        void SetCorner(int i, IPoint corner);

        public void SetCorners(IPoint corner1, IPoint corner2, IPoint corner3);

        IPoint GetCorner(int i);
        
        void SetNormal(int i, IVector normal);

        void SetNormals(IVector normal1, IVector normal2, IVector normal3);

        IVector GetNormal(int i);
    }
}
