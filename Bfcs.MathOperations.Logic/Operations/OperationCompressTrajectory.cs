// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.Expressions;
using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationCompressTrajectory : Operation
    {
        private readonly ITrajectoryCompressor m_compressor;

        public OperationCompressTrajectory(IParameterCollection parameters,
            ITrajectoryCompressor compressor) : base(parameters)
        {
            m_compressor = compressor;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            var vectorField = container.FindByName<IEVector3D>(@"rhs");
            if (vectorField == null ||
                !Parameters.GetIdentifiable(@"name", container, out ITrajectory3D trajectory) ||
                !Parameters.GetString(@"out", out string targetName) ||
                !Parameters.Get(@"length", container, out double length) ||
                !Parameters.Get(@"accuracy", container, out double accuracy))
            {
                return false;
            }
            ITrajectory3D compressedTrajectory = m_compressor.CompressTrajectory(trajectory, vectorField, length, accuracy, container);
            compressedTrajectory.Identification.Rename(targetName);
            container.Add(compressedTrajectory);
            return true;
        }
    }
}
