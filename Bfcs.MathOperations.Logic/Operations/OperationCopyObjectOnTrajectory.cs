// (c) 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationCopyObjectOnTrajectory : Operation
    {
        private readonly IBezierCurve m_curve;

        public OperationCopyObjectOnTrajectory(IParameterCollection parameters, IBezierCurve curve) : base(parameters)
        {
            m_curve = curve;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"count", container, out int count) ||
                count < 1 ||
                !Parameters.Get(@"object", container, out IIdentifiable objectToCopy) ||
                !(objectToCopy is ICloneable cloneable) ||
                !(objectToCopy is IRelocateable) ||
                !Parameters.Get(@"trajectory", container, out ITrajectory3D trajectory))
            {
                return false;
            }

            Parameters.GetBool(@"periodic", out bool periodic);
            // Parameters.GetBool(@"equidistant", out bool equidistant);

            var objectsOnTrajectory = Parameters.GetIdentifiableOrCreate<IIdentifiableContainer>(@"name", container);

            double length = trajectory.Length / count;
            --count;

            int index = 0;
            double totalLength = 0.0;
            var point2 = trajectory[0];
            ITrajectoryPoint3D point1 = null;

            for (int i = 0; i < count; ++i)
            {
                while (true)
                {
                    double l = totalLength - (i + 1) * length;
                    if (l > 0)
                    {
                        m_curve.SetPointsToControlPoints(point1.StepSize, point1, point2);
                        var t = l / point2.StepLength;
                        var center = m_curve.ComputePoint(t);
                        var clone = cloneable.Clone();
                        var relocateable = (IRelocateable)clone;
                        relocateable.SetCenter(center);
                        objectsOnTrajectory.Add(clone as IIdentifiable);
                        break;
                    }

                    point1 = point2;
                    if (!trajectory.GetNextStep(index, ETrajectoryDirection.Forward, out var nextIndex))
                    {
                        return false;
                    }
                    index = nextIndex;
                    point2 = trajectory[index];
                    totalLength += point2.StepLength;
                }
            }

            if (!periodic)
            {
                var clone = cloneable.Clone();
                var relocateable = (IRelocateable)clone;
                relocateable.SetCenter(trajectory.Last.Position);
                objectsOnTrajectory.Add(clone as IIdentifiable);
            }

            return true;
        }
    }
}
