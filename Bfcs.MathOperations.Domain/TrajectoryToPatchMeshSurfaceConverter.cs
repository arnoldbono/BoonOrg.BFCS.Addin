// (c) 2023 Roland Boon

using System;

using BoonOrg.Geometry.Creators;
using BoonOrg.Geometry.Logic;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class TrajectoryToPatchMeshSurfaceConverter : ITrajectoryToPatchMeshSurfaceConverter
    {
        private const int kCircleControlPoints = 12;
        private const int kCurvePointCount = 4;

        private readonly IVectorLogic m_vectorLogic;
        private readonly IVectorCreator m_vectorCreator;
        private readonly Func<ITrajectory3D> m_trajectoryFunc;
        private readonly Func<IPatchMesh> m_patchMeshFunc;
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly ICircleToTrajectoryConverter m_converter;

        public TrajectoryToPatchMeshSurfaceConverter(IVectorLogic vectorLogic,
            IVectorCreator vectorCreator,
            Func<ITrajectory3D> trajectoryFunc,
            Func<IPatchMesh> patchMeshFunc,
            Func<IBezierCurve> bezierCurveFunc,
            ICircleToTrajectoryConverter converter)
        {
            m_vectorLogic = vectorLogic;
            m_vectorCreator = vectorCreator;
            m_trajectoryFunc = trajectoryFunc;
            m_patchMeshFunc = patchMeshFunc;
            m_bezierCurveFunc = bezierCurveFunc;
            m_converter = converter;
        }

        public void TrajectoryToTubularPatchMeshSurface(ITrajectory3D trajectory, double cylinderRadius, IPatchMeshSurface surface)
        {
            int trajectoryPointCount = trajectory.Count;
            if (trajectoryPointCount <= 1)
            {
                // No points, that is okay
                return;
            }

            var up = m_vectorCreator.Create();

            if (cylinderRadius <= 0.0)
            {
                cylinderRadius = 0.01;
            }

            var previousTrajectoryPoint = trajectory[0];

            var curve = m_bezierCurveFunc();
            var patchMesh = m_patchMeshFunc();
            patchMesh.InlineControlPoints = kCircleControlPoints;
            patchMesh.CrosslineControlPoints = kCurvePointCount;
            patchMesh.Initialize();

            for (int trajectoryPointIndex = 1; trajectoryPointIndex < trajectoryPointCount; ++trajectoryPointIndex)
            {
                var trajectoryPoint = trajectory[trajectoryPointIndex];

                var stepSize = previousTrajectoryPoint.StepSize;
                if (stepSize == 0.0)
                {
                    previousTrajectoryPoint = trajectoryPoint;
                    continue;
                }

                // Initialize Bezier curve from a section between two trajectory points:
                curve.SetPointsToControlPoints(stepSize, previousTrajectoryPoint, trajectoryPoint);

                up.Set(m_vectorLogic.GetCrossProduct(previousTrajectoryPoint.Tangent, trajectoryPoint.Tangent));

                // Note. For points on a straight line, the 'up' vector has zero length. This is not a problem downstream.

                BezierCurveToTubularPatchMesh(curve, patchMesh, cylinderRadius, up, trajectoryPointIndex != 1);

                var clone = m_patchMeshFunc();
                clone.Copy(patchMesh);
                surface.Add(clone);

                previousTrajectoryPoint = trajectoryPoint;
            }
        }

        private void BezierCurveToTubularPatchMesh(IBezierCurve curve, IPatchMesh patchMesh, double radius, IVector up, bool copyLastToFirst)
        {
            int j = 0;
            if (copyLastToFirst)
            {
                // The last control points from previous curve will be the first control points on this curve
                CopyFirstToLast(patchMesh);

                j = 1;
            }

            var trajectory = m_trajectoryFunc();
            var curveHelper = m_bezierCurveFunc();

            for (; j < patchMesh.CrosslineControlPoints; ++j)
            {
                double fraction = j / (double)(patchMesh.CrosslineControlPoints - 1);

                var circleOrigin = curve.ComputePoint(fraction); // point on the curve used as the circle's origin.
                var cicleNormal = curve.ComputeDerivative(fraction); // trajectory tangent used as circe normal.

                // Add one point, that will not be used (since it is equal to the starting point).
                m_converter.CircleToTrajectory(circleOrigin, cicleNormal, radius, up, trajectory, patchMesh.InlineControlPoints + 1);

                for (int i = 0; i < patchMesh.InlineControlPoints; i += 3)
                {
                    var p0 = trajectory[i].Position;
                    var p1 = trajectory[i + 1].Position;
                    var p2 = trajectory[i + 2].Position;
                    var p3 = trajectory[(i + 3) % patchMesh.InlineControlPoints].Position;
                    curveHelper.SetPointsToControlPoints(p0, p1, p2, p3);
                    // p0 and p3 are equal to curveHelper.GetControlPoint(0) and curveHelper.GetControlPoint(3), respectively
                    patchMesh.GetControlPoint(i, j).Set(p0);
                    patchMesh.GetControlPoint(i + 1, j).Set(curveHelper.GetControlPoint(1));
                    patchMesh.GetControlPoint(i + 2, j).Set(curveHelper.GetControlPoint(2));
                }
            }

            for (int i = 0; i < patchMesh.InlineControlPoints; ++i)
            {
                var p0 = patchMesh.GetControlPoint(i, 0);
                var p1 = patchMesh.GetControlPoint(i, 1);
                var p2 = patchMesh.GetControlPoint(i, 2);
                var p3 = patchMesh.GetControlPoint(i, 3);
                curveHelper.SetPointsToControlPoints(p0, p1, p2, p3);
                p1.Set(curveHelper.GetControlPoint(1));
                p2.Set(curveHelper.GetControlPoint(2));
            }
        }

        private static void CopyFirstToLast(IPatchMesh patchMesh)
        {
            for (int i = 0; i < patchMesh.InlineControlPoints; ++i)
            {
                var lastControlPoint = patchMesh.GetControlPoint(i, patchMesh.CrosslineControlPoints - 1);
                var firstControlPoint = patchMesh.GetControlPoint(i, 0);
                firstControlPoint.Set(lastControlPoint);
            }
        }
    }
}
