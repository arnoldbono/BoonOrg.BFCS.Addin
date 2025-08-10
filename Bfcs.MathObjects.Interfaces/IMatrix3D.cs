// (c) 2017, 2018 Roland Boon

using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface IMatrix3D : IMathObject
    {
        void Zero();

        void Assign(double d);

        double this[int row, int column] { get; set; }

        void SetColumn(int column, IVector v);

        IVector GetColumn(int column);

        void SetAt(int row, int column, double d);

        double GetAt(int row, int column);

        void Set(IMatrix3D matrix);

        void Identity();

        IVector Multiply(IVector v);
    }
}
