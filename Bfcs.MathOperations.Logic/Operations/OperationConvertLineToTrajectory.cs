// (c) 2017, 2018, 2023 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationConvertLineToTrajectory : Operation
    {
        private readonly IVectorLogic m_vectorLogic;

        public OperationConvertLineToTrajectory(IParameterCollection parameters,
            IVectorLogic vectorLogic) : base(parameters)
        {
            m_vectorLogic = vectorLogic;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetIdentifiable(@"line", container, out ILine3D line) ||
                !Parameters.GetString(@"trajectory", out string trajectoryName))
            {
                return false;
            }

            var trajectory = Parameters.GetIdentifiableOrCreate<ITrajectory3D>(trajectoryName, container);

            LineToTrajectory(line, trajectory);

            return true;
        }

        public void LineToTrajectory(ILine3D line, ITrajectory3D trajectory)
        {
            trajectory.Clear();

            var point1 = line[0];
            var point4 = line[1];

            var tangent = m_vectorLogic.Subtract(point4, point1);

            var point = trajectory.CreateAndAdd(point1, tangent);
            point.StepSize = 1.0;
            point.TrajectoryLength = 0.0;
            point.SetMarker(Marker.Isoline, true);

            point = trajectory.CreateAndAdd(point4, tangent);
            point.StepSize = 0.0;
            point.TrajectoryLength = tangent.Length;
            point.SetMarker(Marker.Isoline, true);
        }
    }
}
