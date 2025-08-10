// (c) 2017, 2018, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationCircleToTrajectory : Operation
    {
        private readonly ICircleToTrajectoryConverter m_converter;

        public OperationCircleToTrajectory(IParameterCollection parameters,
            ICircleToTrajectoryConverter converter) : base(parameters)
        {
            m_converter = converter;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"circle", container, out ICircle3D circle) ||
                !Parameters.GetString(@"trajectory", out var name))
            {
                return false;
            }

            if (!Parameters.GetInt(@"points", out var points) || points <= 1)
            {
                points = 12;
            }

            var trajectory = Parameters.GetIdentifiableOrCreate<ITrajectory3D>(name, container);

            m_converter.CircleToTrajectory(circle, trajectory, points);

            return true;
        }
    }
}
