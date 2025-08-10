// (c) 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;
using Bfcs.Expressions;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationInitializeTrajectoryFromPoint : Operation
    {
        public OperationInitializeTrajectoryFromPoint(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"point", container, out IPoint startingPoint) ||
                !Parameters.Get(@"rhs", container, out IEVector3D vectorField))
            {
                return false;
            }

            var trajectory = Parameters.GetIdentifiableOrCreate<ITrajectory3D>(@"trajectory", container);
            trajectory.CreateAndAdd(startingPoint, vectorField.Evaluate(startingPoint, container));

            return true;
        }
    }
}
