// (c) 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationShiftVector : Operation
    {
        public OperationShiftVector(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            var vectorOut = Parameters.GetIdentifiableOrCreate<IVector3D>(@"out", container);
            if (!Parameters.Get(@"vector", container, out IVector location) ||
                !Parameters.Get(@"shiftfactor", container, out double shiftFactor) ||
                !Parameters.Get(@"shiftvector", container, out IVector shiftVector))
            {
                return false;
            }
            shiftVector.Normalize();
            Shift(vectorOut, location, shiftVector, shiftFactor);
            return true;
        }

        /// <inheritdoc/>
        public void Shift(IVector3D vectorOut, IVector location, IVector vectorShift, double shiftFactor)
        {
            for (int i = 0; i < 3; ++i)
            {
                vectorOut[i] = location[i] + shiftFactor * vectorShift[i];
            }
        }
    }
}
