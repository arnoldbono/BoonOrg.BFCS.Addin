// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.MathObjects
{
    public interface ISingularity : IMathObject
    {
        IPoint Location { get; }

        IMatrix3D Jacobian { get; }

        void SetLocation(IPoint location);

        void SetJacobian(IMatrix3D jacobian);

        IVector GetEigenvector(int index);

        void SetEigenvector(int index, IVector eigenvector);

        void ComputeEigenvectors(IMatrix3D jacobian, IPoint location, bool normalize = true);

        void EstimateEigenvectors(IVectorField vectorField,
            IPoint location,
            double stepSize,
            IIdentifiableContainer container,
            bool normalize = true);
    }
}
