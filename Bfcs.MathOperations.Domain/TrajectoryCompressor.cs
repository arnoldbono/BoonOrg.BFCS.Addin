// (c) 2011, 2017 Roland Boon

using Bfcs.MathObjects;

using BoonOrg.Identification;
using BoonOrg.Registrations;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Logic;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class TrajectoryCompressor : ITrajectoryCompressor
    {
        private readonly IVectorLogic m_vectorLogic;
        private readonly IResolver m_resolver;
        private readonly IBezierCurve m_curve;
        private readonly IBezierCurve m_curveAcc;

        public TrajectoryCompressor(IVectorLogic vectorLogic, IResolver resolver)
        {
            m_vectorLogic = vectorLogic;
            m_resolver = resolver;
            m_curve = resolver.Resolve<IBezierCurve>();
            m_curveAcc = resolver.Resolve<IBezierCurve>();
        }

        public ITrajectory3D CompressTrajectory(ITrajectory3D trajectory, IVectorField vectorField,
            double length, double accuracy,
            IIdentifiableContainer container)
        {
            int count = trajectory.Count;
            bool computeLength = length >= 0.0;
            bool computeAccuracy = accuracy >= 0.0;
            if (count < 2 || !(computeLength || computeAccuracy))
            {
                return null;
            }

            var compressedTrajectory = m_resolver.Resolve<ITrajectory3D>();

            int index = 0;
            int indexLast = 0;
            ITrajectoryPoint3D pointLast = trajectory[index];

            var pointLeft = compressedTrajectory.CreateAndAdd(pointLast.Position, pointLast.Tangent);

            ITrajectoryPoint3D pointRight = trajectory[++index];

            double totalLength = 0.0;
            double totalStepSize = 0.0;
            double stepSize = pointLast.StepSize;
            double curveLength = 0.0;
            double newLength = 0.0;
            bool computeCurve = true;
            bool advance = false;

            while (true)
            {
                // If accuracy check fails, the new curve needs to be recomputed.
                while (computeCurve)
                {
                    computeCurve = false;

                    // Last segment
                    m_curve.SetPointsToControlPoints(stepSize, pointLast, pointRight);
                    curveLength = m_curve.ComputeLength();

                    // Check accuracy
                    if (computeAccuracy && indexLast + 1 < index)
                    {
                        // New curve starting point last added to compressed curve (or just in front that).
                        double sizeAcc = 0.0;
                        for (int indexAcc = indexLast; indexAcc < index; ++indexAcc)
                        {
                            ITrajectoryPoint3D pointAcc = trajectory[indexAcc];
                            sizeAcc += pointAcc.StepSize;
                        }

                        ITrajectoryPoint3D pointAcc1 = trajectory[indexLast];
                        m_curveAcc.SetPointsToControlPoints(sizeAcc, pointAcc1, pointRight);

                        double stepSizeAcc1 = pointAcc1.StepSize;
                        for (int indexAcc = indexLast + 1; indexAcc < index; ++indexAcc)
                        {
                            ITrajectoryPoint3D pointAcc = trajectory[indexAcc];
                            double fraction = stepSizeAcc1 / sizeAcc;
                            stepSizeAcc1 += pointAcc.StepSize;

                            var pointAcc2 = m_resolver.Resolve<IPoint>();
                            m_curveAcc.ComputePoint(fraction, pointAcc2);

                            double distance = m_vectorLogic.ComputeLength(pointAcc.Position, pointAcc2);
                            if (distance > accuracy * curveLength)
                            {
                                indexLast = index - 1;

                                pointAcc = trajectory[indexLast];

                                var point = compressedTrajectory.CreateAndAdd(pointAcc.Position, pointAcc.Tangent);

                                pointLeft.StepSize = totalStepSize;
                                pointLeft = point;
                                pointLast = point;
                                pointLeft.StepSize = stepSize; // can be overwritten

                                computeCurve = true;
                                totalStepSize = 0.0;
                                totalLength = 0.0;
                                curveLength = 0;
                                newLength = 0;
                                break;
                            }
                        }
                    }
                    newLength = totalLength + curveLength;
                }
                if (computeLength && (newLength > length))
                {
                    double fraction = (length - totalLength) / curveLength;
                    double stepSizeFraction = fraction * stepSize;
                    stepSize -= stepSizeFraction;

                    var position = m_resolver.Resolve<IPoint>();
                    m_curve.ComputePoint(fraction, position);

                    // Not accurate: curve.ComputeDerivative(fraction, tangent);

                    IVector tangent = vectorField.Evaluate(position, container);

                    var point = compressedTrajectory.CreateAndAdd(position, tangent);

                    pointLeft.StepSize = totalStepSize + stepSizeFraction;
                    pointLeft = point;
                    pointLast = point;
                    pointLeft.StepSize = stepSize; // can be overwritten

                    indexLast = index - 1;

                    computeCurve = true;
                    totalStepSize = 0.0;
                    totalLength = 0.0;
                    curveLength = (1.0 - fraction) * curveLength; // can be overwritten
                    newLength = curveLength; // can be overwritten
                    if (curveLength < length)
                    {
                        advance = true;
                    }
                }
                else
                {
                    advance = true;
                }
                if (advance)
                {
                    advance = false;

                    pointLast = pointRight;
                    totalStepSize += stepSize;
                    totalLength += curveLength;
                    if (++index == count)
                    {
                        compressedTrajectory.CreateAndAdd(pointRight.Position, pointRight.Tangent);

                        pointLeft.StepSize = totalStepSize;
                        break;
                    }
                    pointRight = trajectory[index];
                    stepSize = pointLast.StepSize;
                    computeCurve = true;
                }
            }
            return compressedTrajectory;
        }

        public ITrajectory3D FitToCurves(ITrajectory3D trajectory, double originalStepSize,
            double accuracy, bool useOnlyStepMarkers)
        {
            var curveFittedTrajectory = m_resolver.Resolve<ITrajectory3D>();
            int count = trajectory.Count;
            if (count > 1)
            {
                int pointIndex = 0;

                ITrajectoryPoint3D pointStartOfCurve = trajectory[pointIndex];

                var pointNew = curveFittedTrajectory.CreateAndAdd(pointStartOfCurve.Position, pointStartOfCurve.Tangent);

                bool isDone = false;
                bool step = false;

                var pointOnCurve = m_curve.ComputePoint(0);

                double accuracy2 = accuracy * accuracy;
                do
                {
                    bool clip = false;
                    bool fit = true;
                    bool back = false;
                    var pointEndOfCurve = pointStartOfCurve;
                    double stepSizeSum = 0.0;
                    int index = pointIndex;
                    do
                    {
                        var previousPoint = pointEndOfCurve;
                        double previousstepSizeSum = stepSizeSum;
                        int previousIndex = index;
                        step = false;
                        // Go the next point on trajectory. If |aUseOnlyStepMarkers|,
                        // continue to go forward until the next point has a Step marker.
                        do
                        {
                            ++index;
                            if (index == count)
                            {
                                isDone = true;
                            }
                            else
                            {
                                stepSizeSum += pointEndOfCurve.StepSize;
                                pointEndOfCurve = trajectory[index];
                                clip = pointEndOfCurve.HasMarker(Marker.Clip);
                                isDone = pointEndOfCurve.HasMarker(Marker.ClipCritical);
                                step = pointEndOfCurve.HasMarker(Marker.Step);
                            }
                        }
                        while (useOnlyStepMarkers && !isDone && !clip && !step);

                        // One iteration step should always fit; check after two steps.
                        if (!isDone && (index > pointIndex + 1))
                        {
                            m_curve.SetPointsToControlPoints(stepSizeSum,
                                pointStartOfCurve, pointEndOfCurve);
                            double stepSize = 0.0;
                            var pointK = pointStartOfCurve;
                            for (int k = pointIndex + 1; k < index; ++k)
                            {
                                stepSize += pointK.StepSize;
                                pointK = trajectory[k];
                                double t = stepSize / stepSizeSum;
                                m_curve.ComputePoint(t, pointOnCurve);

                                // check accuracy
                                double n = 0.0;
                                double d = 0.0;
                                for (int i = 0; i < 3; ++i)
                                {
                                    double tmp = pointOnCurve[i] - pointK.Position[i];
                                    n += tmp * tmp;
                                    tmp = originalStepSize * pointK.Tangent[i];
                                    d += tmp * tmp;
                                }
                                if (n > accuracy2 * d)
                                {
                                    fit = false;
                                    break;
                                }
                            }
                        }
                        if (!fit)
                        {
                            back = true;
                        }
                        if (back)
                        {
                            // theCurve no longer represents this, back one.
                            if (pointIndex != previousIndex)
                            {
                                pointEndOfCurve = previousPoint;
                                stepSizeSum = previousstepSizeSum;
                                index = previousIndex;
                                fit = false;
                            }
                        }
                    }
                    while (!isDone && !clip && fit);

                    pointNew.StepSize = stepSizeSum; // The computed step size.

                    pointNew = curveFittedTrajectory.CreateAndAdd(pointEndOfCurve.Position, pointEndOfCurve.Tangent);

                    pointIndex = index;
                    pointStartOfCurve = pointEndOfCurve;
                }
                while (!isDone);
            }
            return curveFittedTrajectory;
        }
    }
}

