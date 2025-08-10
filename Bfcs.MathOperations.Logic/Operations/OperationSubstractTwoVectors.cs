// (c) 2017 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Geometry.Logic;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationSubstractTwoVectors : Operation
    {
        private readonly IVectorLogic m_vectorLogic;

        public OperationSubstractTwoVectors(IParameterCollection parameters,
            IVectorLogic vectorLogic) : base(parameters)
        {
            m_vectorLogic = vectorLogic;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            var vectorOut = Parameters.GetIdentifiableOrCreate<IVector3D>(@"out", container);
            if (!Parameters.Get(@"vector1", container, out IVector3D vector1) ||
                !Parameters.Get(@"vector2", container, out IVector3D vector2))
            {
                return false;
            }

            var vector = m_vectorLogic.Subtract(vector1.ToVector(), vector2.ToVector());
            vectorOut.Set(vector);

            return true;
        }
    }
}
