// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationDiskToTrajectory : Operation
    {
        private readonly ICircleToTrajectoryConverter m_converter;

        public OperationDiskToTrajectory(IParameterCollection parameters,
            ICircleToTrajectoryConverter converter) : base(parameters)
        {
            m_converter = converter;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"disk", container, out ICircle3D disk))
            {
                return false;
            }

            if (!Parameters.GetInt(@"points", out int points) || points <= 1)
            {
                points = 12;
            }

            var trajectory = Parameters.GetIdentifiableOrCreate<ITrajectory3D>(@"trajectory", container);

            m_converter.CircleToTrajectory(disk, trajectory, points);

            return true;
        }
    }
}
