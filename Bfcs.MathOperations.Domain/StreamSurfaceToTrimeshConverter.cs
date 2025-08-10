// (c) 2023 Roland Boon

using System;
using System.Linq;
using System.Collections.Generic;

using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class StreamSurfaceToTrimeshConverter : IStreamSurfaceToTrimeshConverter
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly Func<ITrimeshCreator> m_trimeshCreatorFunc;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;

        public StreamSurfaceToTrimeshConverter(IVectorLogic vectorLogic,
            Func<ITrimeshCreator> trimeshCreatorFunc,
            Func<IBezierCurve> bezierCurveFunc)
        {
            m_vectorLogic = vectorLogic;
            m_trimeshCreatorFunc = trimeshCreatorFunc;
            m_bezierCurveFunc = bezierCurveFunc;
        }

        public ITrimesh SurfaceToTrimesh(ITrajectorySurface3D surface, string trimeshName, int pointsOnCurve, bool reverseOrientation)
        {
            return SurfaceToTrimesh(surface, surface.Wavefronts.ToArray(), trimeshName, pointsOnCurve, reverseOrientation);
        }

        public IList<ITrimesh> SurfaceToTrimeshes(ITrajectorySurface3D surface, string trimeshName, string[] materialNames, int stride, int pointsOnCurve, bool reverseOrientation)
        {
            var trimeshes = new List<ITrimesh>();

            var stripeCount = materialNames.Length;
            List<ITrimeshCreator> trimeshCreators = new(stripeCount);

            var count = 0;
            var index = 0;
            var wavefronts = surface.Wavefronts.ToArray();
            List<IWavefront> wavefrontsStripe = new(stride);
            IWavefront lastWavefront = null;
            while (true)
            {
                wavefrontsStripe.Clear();
                if (lastWavefront != null)
                {
                    wavefrontsStripe.Add(lastWavefront);
                }

                if (count < stripeCount)
                {
                    trimeshCreators.Add(m_trimeshCreatorFunc());
                }

                var trimeshCreator = trimeshCreators[count % stripeCount];
                ++count;

                for (int j = wavefrontsStripe.Count; j < stride && index < wavefronts.Length; ++j, ++index)
                {
                    wavefrontsStripe.Add(wavefronts[index]);
                }

                if (wavefrontsStripe.Count <= 1)
                {
                    break;
                }

                lastWavefront = wavefrontsStripe.Last();

                var trimesh = SurfaceToTrimesh(surface, wavefrontsStripe.ToArray(), @"temp", pointsOnCurve, reverseOrientation);
                trimeshCreator.AddTrimesh(trimesh);
                trimesh.Clear();
            }

            if (count == 0)
            {
                return trimeshes;
            }

            for (var i = 0; i < trimeshCreators.Count; ++i)
            {
                var trimeshCreator = trimeshCreators[i];
                var stripeTrimesh = trimeshCreator.Create($@"{trimeshName}{i + 1}");
                stripeTrimesh.Material = materialNames[i];
                trimeshes.Add(stripeTrimesh);
            }

            return trimeshes;
        }

        public ITrimesh SurfaceToTrimesh(ITrajectorySurface3D surface, IWavefront[] wavefronts, string trimeshName, int pointsOnCurve, bool reverseOrientation)
        {
            var trimeshCreator = m_trimeshCreatorFunc();

            var curve = m_bezierCurveFunc();

            var ribbonCount = (wavefronts[0].WavefrontPoints.Length - 1) / 4;
            var wavefrontCount = wavefronts.Length;

            for (var ribbonIndex = 0; ribbonIndex < ribbonCount; ++ribbonIndex)
            {
                var previousPointIndex = new int[pointsOnCurve];
                var pointIndex = new int[pointsOnCurve];

                for (var i = 0; i < wavefrontCount; ++i)
                {
                    var trajectoryPoints = wavefronts[i].GetTrajectoryPointsOnRibbon(ribbonIndex, surface);

                    var p0 = trajectoryPoints[0];
                    var p1 = trajectoryPoints[1];
                    var p3 = trajectoryPoints[3];
                    var p4 = trajectoryPoints[4];

                    curve.SetPointsToControlPoints(p0.Position, p1.Position, p3.Position, p4.Position);

                    var points = new IPoint[pointsOnCurve];
                    var normals = new IVector[pointsOnCurve];

                    IVector tangent = p0.Tangent;
                    normals[0] = m_vectorLogic.GetCrossProduct(tangent, curve.ComputeDerivative(0));
                    normals[0].Normalize();

                    for (int j = 0; j < pointsOnCurve; ++j)
                    {
                        var fraction = j / (double)(pointsOnCurve - 1);

                        points[j] = curve.ComputePoint(fraction);

                        if (j != 0)
                        {
                            var lastNormal = normals[j - 1];
                            var planeNormal = curve.ComputeDerivative(fraction);
                            planeNormal.Normalize();
                            normals[j] = m_vectorLogic.ProjectNormalToPlane(planeNormal, lastNormal);
                        }

                        previousPointIndex[j] = pointIndex[j];
                        pointIndex[j] = trimeshCreator.AddVertex(points[j], normals[j]);
                    }

                    if (i == 0)
                    {
                        continue;
                    }

                    for (int j = 1; j < pointsOnCurve; ++j)
                    {
                        trimeshCreator.AddTriangle(previousPointIndex[j - 1], previousPointIndex[j], pointIndex[j - 1], reverseOrientation);
                        trimeshCreator.AddTriangle(pointIndex[j - 1], previousPointIndex[j], pointIndex[j], reverseOrientation);
                    }

                    trimeshCreator.UpdateIndexCheckForDuplicates();
                }
            }

            var trimesh = trimeshCreator.Create(trimeshName);
            trimeshCreator.Clear();
            return trimesh;
        }
    }
}
