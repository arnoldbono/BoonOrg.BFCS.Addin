// (c) 2017 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddSquare : Operation
    {
        private readonly Func<IRectangle3D> m_rectangleFunc;
        private readonly IVectorLogic m_vectorLogic;

        public OperationAddSquare(IParameterCollection parameters,
            IVectorLogic vectorLogic,
            Func<IRectangle3D> rectangleFunc) : base(parameters)
        {
            m_vectorLogic = vectorLogic;
            m_rectangleFunc = rectangleFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.Get(@"corner", container, out IVector corner) ||
                !Parameters.Get(@"center", container, out IVector center) ||
                !Parameters.Get(@"normal", container, out IVector normal) ||
                !Parameters.GetString(@"name", out string name))
            {
                return false;
            }

            double length = m_vectorLogic.ComputeLength(corner, center);

            var span1 = m_vectorLogic.Subtract(corner, center);

            var span2 = m_vectorLogic.GetCrossProduct(span1, normal);
            span1.Scale(length / span1.Length);
            span2.Scale(length / span2.Length);

            var corner1 = m_vectorLogic.Addition(center, span1); // corner
            var corner2 = m_vectorLogic.Addition(center, span2);
            var corner3 = m_vectorLogic.Subtract(center, span1);
            var corner4 = m_vectorLogic.Subtract(center, span2);

            var square = m_rectangleFunc();
            square.Identification.Rename(name);
            square.Initialize(corner1, corner2, corner3, corner4);
            container.Add(square);

            return true;
        }
    }
}
