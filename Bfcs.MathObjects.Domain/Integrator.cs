// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Diagnostics;

using BoonOrg.Geometry;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class Integrator : IIntegrator
    {
        private readonly Func<IBezierCurve> m_bezierCurveFunc;
        private readonly Func<ITrajectory3D> m_trajectoryFunc;

        public Integrator(Func<IBezierCurve> bezierCurveFunc, Func<ITrajectory3D> trajectoryFunc)
        {
            m_bezierCurveFunc = bezierCurveFunc;
            m_trajectoryFunc = trajectoryFunc;
        }

        public void DoOneIntegrationStep(ITrajectory3D trajectory, IVectorFieldEvaluator vectorFieldEvaluator,
            IIntegrationSettings integrationSettings)
        {
            var pointIndex = trajectory.Count - 1;
            Debug.Assert(pointIndex >= 0);

            var stepSize = integrationSettings.StepSize;
            trajectory.StepSize = stepSize;

            var point = trajectory[pointIndex];
            var integrationMethod = integrationSettings.GetMethod();
            ITrajectoryPoint3D pointNext = null;

            var bezierCurve = m_bezierCurveFunc();

            bool isDone = false;
            int stepsDone = 0;
            int stepsToDo = 1;
            do
            {
                pointNext ??= integrationMethod.DoOneIntegrationStep(point, vectorFieldEvaluator, stepSize);
                bool pass = true; // assume that it meets accuracy requirements
                bezierCurve.SetPointsToControlPoints(stepSize, point, pointNext);
                if (integrationSettings.Adaptive)
                {
                    // Meets quality control?
                    var middle = integrationMethod.DoOneIntegrationStep(point, vectorFieldEvaluator, stepSize / 2.0);
                    pass = bezierCurve.MatchesQualityControl(stepSize, integrationSettings.AdaptiveAccuracy, middle);
                    if (!pass)
                    {
                        // TODO make the minimum adaptive time step configurable.
                        if (Math.Abs(stepSize) > 1.0e-30)
                        {
                            pointNext = middle; // prevents an integration step
                            stepSize /= 2.0;
                            stepsToDo *= 2;
                            stepsDone *= 2;
                        }
                        else
                        {
                            // TODO inform that we reached the minimum adaptive time step.
                            // In other words, we could not meet the given accuracy criteria.
                            // trajectory.Properties |= AccuracyFailure;
                            pass = true;
                        }
                    }
                }
                if (pass)
                {
                    point.StepSize = stepSize;
                    point.StepLength = bezierCurve.ComputeLength();
                    pointNext.TrajectoryLength = point.TrajectoryLength + point.StepLength;
                    trajectory.Add(pointNext);

                    --stepsToDo;
                    ++stepsDone;
                    if (stepsToDo <= 0)
                    {
                        pointNext.SetMarker(Marker.Step, true);
                        isDone = true;
                    }
                    if (!isDone)
                    {
                        // After two small steps, try a bigger one.
                        // Otherwise, we may needlessly use small time steps all the time.
                        if (((stepsDone % 2) == 0) &&
                            (stepsDone <= (stepsToDo / 2)))
                        {
                            stepSize *= 2.0;
                            stepsToDo /= 2;
                            stepsDone /= 2;
                        }
                    }
                    point = pointNext;
                    pointNext = null;
                }
            }
            while (!isDone);
        }

        public bool DoOneIntegrationStep(ITrajectory3D trajectory, IVectorFieldEvaluator vectorFieldEvaluator,
            IIntegrationSettings integrationSettings, int step)
        {
            // The same trajectory can be part of multiple wave fronts.
            // The last time step helps to discover that.
            if (trajectory.StopIntegration || trajectory.Done || trajectory.LastTimeStep >= step)
            {
                return false;
            }

            DoOneIntegrationStep(trajectory, vectorFieldEvaluator, integrationSettings);

            trajectory.LastTimeStep = step;

            return true;
        }

        public ITrajectory3D StartIntegration(IPoint startingPoint,
            IVectorFieldEvaluator vectorFieldEvaluator)
        {
            var trajectory = m_trajectoryFunc();

            var point = trajectory.CreateAndAdd(startingPoint, vectorFieldEvaluator.Evaluate(startingPoint));
            point.SetMarker(Marker.Step, true);

            return trajectory;
        }
    }
}
