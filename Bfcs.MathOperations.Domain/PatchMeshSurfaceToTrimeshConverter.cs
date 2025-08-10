// (c) 2023 Roland Boon

using System;
using System.Diagnostics;

using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class PatchMeshSurfaceToTrimeshConverter : IPatchMeshSurfaceToTrimeshConverter
    {
        private readonly ITrimeshCreator m_trimeshCreator;
        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<IBicubicBezierPatch> m_bicubicBezierPatchFunc;

        public PatchMeshSurfaceToTrimeshConverter(ITrimeshCreator trimeshCreator,
            IVectorLogic vectorLogic,
            Func<IBicubicBezierPatch> bicubicBezierPatchFunc)
        {
            m_trimeshCreator = trimeshCreator;
            m_vectorLogic = vectorLogic;
            m_bicubicBezierPatchFunc = bicubicBezierPatchFunc;
        }

        public ITrimesh Transform(IPatchMeshSurface surface, string name, int maxDepth, double thresholdFraction, bool periodic)
        {
            var bicubicBezierPatch = m_bicubicBezierPatchFunc();

            foreach (var patchMesh in surface.PatchMeshes)
            {
                var inlineControlPoints = patchMesh.InlineControlPoints; // is n x 4
                var crosslineControlPoints = patchMesh.CrosslineControlPoints; // is 4

                var bezierPatchCount = inlineControlPoints / crosslineControlPoints;
                if (periodic)
                {
                    ++bezierPatchCount;
                }

                int i = 0;
                for (var k = 0; k < bezierPatchCount; ++k)
                {
                    bicubicBezierPatch.CreateFromPatchMesh(patchMesh, i, 0);

                    var threshold = thresholdFraction * Math.Min(bicubicBezierPatch.CrosslineLength, bicubicBezierPatch.InlineLength);
                    SubdividePatch(bicubicBezierPatch, true, 1, maxDepth, threshold, 0.0, 0.0, 1.0, 1.0);

                    i += crosslineControlPoints - 1;
                }

                m_trimeshCreator.UpdateIndexCheckForDuplicates();
            }

            var trimesh = m_trimeshCreator.Create(name);
            m_trimeshCreator.Clear();
            return trimesh;
        }

        private void SubdividePatch(IBicubicBezierPatch bicubicBezierPatch, bool checkLength, int depth, int maxDepth, double threshold, double x1, double y1, double x2, double y2)
        {
            bicubicBezierPatch.GetPoint(x1, y1, out var p1, out var n1);
            bicubicBezierPatch.GetPoint(x1, y2, out var p2, out var n2);
            bicubicBezierPatch.GetPoint(x2, y1, out var p3, out var n3);
            bicubicBezierPatch.GetPoint(x2, y2, out var p4, out var n4);

            var i1 = m_trimeshCreator.AddVertex(p1, n1);
            var i2 = m_trimeshCreator.AddVertex(p2, n2);
            var i3 = m_trimeshCreator.AddVertex(p3, n3);
            var i4 = m_trimeshCreator.AddVertex(p4, n4);

            var xMid = (x1 + x2) / 2.0;
            var yMid = (y1 + y2) / 2.0;

            if (checkLength && depth < maxDepth)
            {
                // Note. No need to divide by 2 to get the average because it cancels out in the comparison.
                var yLength = m_vectorLogic.ComputeLength(p1, p2) + m_vectorLogic.ComputeLength(p3, p4);
                var xLength = m_vectorLogic.ComputeLength(p1, p3) + m_vectorLogic.ComputeLength(p2, p4);

                Debug.Assert(xLength != 0.0 && yLength != 0.0);

                // Split over y length?
                if (yLength > 3.0 * xLength)
                {
                    SubdividePatch(bicubicBezierPatch, true, depth + 1, maxDepth, threshold, x1, y1, x2, yMid);
                    SubdividePatch(bicubicBezierPatch, true, depth + 1, maxDepth, threshold, x1, yMid, x2, y2);
                    return;
                }

                // Split over x length?
                if (xLength > 3.0 * yLength)
                {
                    SubdividePatch(bicubicBezierPatch, true, depth + 1, maxDepth, threshold, x1, y1, xMid, y2);
                    SubdividePatch(bicubicBezierPatch, true, depth + 1, maxDepth, threshold, xMid, y1, x2, y2);
                    return;
                }
            }

            var p13 = m_vectorLogic.Addition(p1, p3);
            p13.Scale(0.5);
            bicubicBezierPatch.GetPoint(xMid, yMid, out var p0, out _);
            var norm = m_vectorLogic.ComputeLength(p0, p13);

            if (norm < threshold || depth >= maxDepth)
            {
                m_trimeshCreator.AddTriangle(i1, i2, i3);
                m_trimeshCreator.AddTriangle(i3, i2, i4);
            }
            else
            {
                SubdividePatch(bicubicBezierPatch, false, depth + 1, maxDepth, threshold, x1, y1, xMid, yMid);
                SubdividePatch(bicubicBezierPatch, false, depth + 1, maxDepth, threshold, xMid, y1, x2, yMid);
                SubdividePatch(bicubicBezierPatch, false, depth + 1, maxDepth, threshold, x1, yMid, xMid, y2);
                SubdividePatch(bicubicBezierPatch, false, depth + 1, maxDepth, threshold, xMid, yMid, x2, y2);
            }
        }
    }
}
