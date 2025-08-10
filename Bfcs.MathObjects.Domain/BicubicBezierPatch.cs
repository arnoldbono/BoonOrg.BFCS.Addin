// (c) 2023 Roland Boon

using System;
using System.Diagnostics;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class BicubicBezierPatch : IBicubicBezierPatch
    {
        private readonly IVectorLogic m_vectorLogic;

        private IBezierCurve[] m_inlineCurve = new IBezierCurve[4];
        private IBezierCurve m_crosslineCurve;


        public BicubicBezierPatch(Func<IBezierCurve> bezierCurveFunc, IVectorLogic vectorLogic)
        {
            m_vectorLogic = vectorLogic;

            m_crosslineCurve = bezierCurveFunc();

            for (int i = 0; i < 4; ++i)
            {
                m_inlineCurve[i] = bezierCurveFunc();
            }
        }

        public void CreateFromPatchMesh(IPatchMesh patchMesh, int startIndexInline, int startIndexCrossline)
        {
            var inlineControlPoints = patchMesh.InlineControlPoints;
            var crosslineControlPoints = patchMesh.CrosslineControlPoints;

            for (int crosslineIndex = 0; crosslineIndex < 4; ++crosslineIndex)
            {
                var c = (startIndexCrossline + crosslineIndex) % crosslineControlPoints;
                for (int inlineIndex = 0; inlineIndex < 4; ++inlineIndex)
                {
                    var i = (startIndexInline + inlineIndex) % inlineControlPoints;
                    m_inlineCurve[inlineIndex].SetControlPoint(crosslineIndex, patchMesh.GetControlPoint(i, c));
                }
            }
        }

        public double InlineLength
        {
            get
            {
                var length = 0.0;

                for (int n = 0; n < 4; ++n)
                {
                    length += m_inlineCurve[n].ComputeLength();
                }

                return length / 4.0;
            }
        }

        public double CrosslineLength
        {
            get
            {
                var length = 0.0;

                for (int n = 0; n < 4; ++n)
                {
                    for (int k = 0; k < 4; ++k)
                    {
                        var p = m_inlineCurve[k].GetControlPoint(n);
                        m_crosslineCurve.SetControlPoint(k, p);
                    }

                    length += m_crosslineCurve.ComputeLength();
                }

                return length / 4.0;
            }
        }

        public void GetPoint(double fractionInline, double fractionCrossline, out IPoint point, out IVector normal)
        {
            Debug.Assert(fractionInline >= 0.0 && fractionInline <= 1.0);
            Debug.Assert(fractionCrossline >= 0.0 && fractionCrossline <= 1.0);

            IVector n1 = null;

            var points = new IPoint[4];

            for (var i = 0; i < 4; ++i)
            {
                points[i] = m_inlineCurve[i].ComputePoint(fractionCrossline);
                m_crosslineCurve.SetControlPoint(i, points[i]);

                var n = m_inlineCurve[i].ComputeDerivative(fractionCrossline);
                n1 = n1?.Translate(n, 1.0) ?? n;
            }

            // m_crosslineCurve.SetPointsToControlPoints(points[0], points[1], points[2], points[3]);

            point = m_crosslineCurve.ComputePoint(fractionInline);

            var n2 = m_crosslineCurve.ComputeDerivative(fractionInline);

            normal = m_vectorLogic.GetCrossProduct(n1, n2);
            normal.Normalize();
        }
    }
}
