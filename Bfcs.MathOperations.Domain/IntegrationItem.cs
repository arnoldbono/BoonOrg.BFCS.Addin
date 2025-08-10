// (c) 2016, 2018, 2023 Roland Boon

using System.Collections.Generic;

using BoonOrg.Identification;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    internal sealed class IntegrationItem : IIntegrationItem
    {
        private readonly List<ITrajectory3D> m_trajectories = new();

        public IIdentifiable Item { get; private set; }

        public IIntegrationSettings IntegrationSettings { get; private set; }

        public IEnumerable<ITrajectory3D> Trajectories => m_trajectories;

        public IVectorFieldEvaluator VectorFieldEvaluator { get; private set; }

        public void AddTrajectory(ITrajectory3D trajectory)
        {
            if (!m_trajectories.Contains(trajectory))
            {
                m_trajectories.Add(trajectory);
            }
        }

        public void AddTrajectories(IEnumerable<ITrajectory3D> trajectories)
        {
            foreach (var trajectory in trajectories)
            {
                AddTrajectory(trajectory);
            }
        }

        public void Configure(IIdentifiable item, IIntegrationSettings integrationSettings, IVectorFieldEvaluator vectorFieldEvaluator)
        {
            Item = item;
            IntegrationSettings = integrationSettings;
            VectorFieldEvaluator = vectorFieldEvaluator;
        }

        public void Integrate(IIntegrator integrator, ITrajectory3D trajectory,
            IHasPreIntegrationStepTask[] preIntegrationStepTasks,
            IHasPostIntegrationStepTask[] postIntegrationStepTasks)
        {
            int steps = IntegrationSettings.Steps;

            // TODO: FirstTimeStep => RestartTimeStep
            for (int step = trajectory.FirstTimeStep; step < steps; ++step)
            {
                foreach (var task in preIntegrationStepTasks)
                {
                    task.PreIntegrationStep(this, trajectory);
                }

                if (!integrator.DoOneIntegrationStep(trajectory, VectorFieldEvaluator, IntegrationSettings, step))
                {
                    break;
                }

                foreach (var task in postIntegrationStepTasks)
                {
                    task.PostIntegrationStep(this, trajectory);
                }
            }
        }

        public void FinalizeIntegration()
        {
            int steps = IntegrationSettings.Steps;

            foreach (var trajectory in m_trajectories)
            {
                trajectory.FinalizeIntegration(steps);
            }
        }
    }
}
