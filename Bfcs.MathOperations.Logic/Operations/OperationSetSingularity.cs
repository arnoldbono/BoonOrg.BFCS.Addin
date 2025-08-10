// (c) 2017, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.Expressions;
using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationSetSingularity : Operation
    {
        public OperationSetSingularity(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"location", container, out IEVector3D location) ||
                !Parameters.GetString(@"name", out string name))
            {
                return false;
            }

            IPoint point = location.ToVector().ToPoint();

            var singularity = Parameters.GetIdentifiableOrCreate<ISingularity>(name, container);
            
            if (Parameters.Get(@"jacobian", container, out IEMatrix3D ejacobian))
            {
                var jacobian = ejacobian.GetMatrix(point, container);

                singularity.ComputeEigenvectors(jacobian, point);
                return true;
            }

            if (!Parameters.Get(@"stepsize", container, out double stepsize) ||
                !Parameters.Get(@"rhs", container, out IEVector3D rhs))
            {
                return false;
            }

            singularity.EstimateEigenvectors(rhs, point, stepsize, container);
            return true;
        }
    }
}
