// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BoonOrg.Identification;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain
{
    /// <summary>
    /// Takes a list of integration items which it extends each time step
    /// by integration the trajectories of the points on their wave fronts
    /// and exectuting the integration tasks.
    /// The number of integration time steps is given by the integration settings.
    /// </summary>
    internal sealed class IntegrationPipeline : IIntegrationPipeline
    {
        private readonly Func<IIntegrator> m_integratorFunc;

        private readonly List<IIntegrationItem> m_items = new();
        private readonly List<IIntegrationTask> m_tasks = new();

        public IIdentity Identification { get; }

        public IntegrationPipeline(IIdentity identity, Func<IIntegrator> integratorFunc)
        {
            Identification = identity;
            m_integratorFunc = integratorFunc;
        }

        public void Add(IIntegrationTask task)
        {
            m_tasks.Add(task);
        }

        public void Add(IIntegrationItem item)
        {
            m_items.Add(item);
        }

        public void Clear()
        {
            m_tasks.Clear();
            m_items.Clear();
        }

        public bool Execute()
        {
            var items = m_items.ToArray();
            var tasks = m_tasks.ToArray();

            var preIntegrationTasks = tasks.OfType<IHasPreIntegrationTask>().ToArray();
            var postIntegrationTasks = tasks.OfType<IHasPostIntegrationTask>().ToArray();
            var preIntegrationStepTasks = tasks.OfType<IHasPreIntegrationStepTask>().ToArray();
            var postIntegrationStepTasks = tasks.OfType<IHasPostIntegrationStepTask>().ToArray();
            var collectTrajectoriesTasks = tasks.OfType<IHasCollectTrajectories>().ToArray();

            var workItems = new List<(IIntegrationItem integrationItem, ITrajectory3D trajectory)>();

            foreach (var integrationItem in items)
            {
                foreach (var task in collectTrajectoriesTasks)
                {
                    task.CollectTrajectories(integrationItem);
                }

                foreach (var task in preIntegrationTasks)
                {
                    task.PreIntegration(integrationItem, integrationItem.Trajectories);
                }

                foreach (var trajectory in integrationItem.Trajectories)
                {
                    if (trajectory.Done)
                    {
                        continue;
                    }

                    workItems.Add(new (integrationItem, trajectory));
                }

            }

            if (!workItems.Any())
            {
                // Nothing left to integrate
                return true;
            }

            Parallel.ForEach(workItems, (x) =>
                {
                    var integrationItem = x.integrationItem;
                    var trajectory = x.trajectory;

                    // Each instance needs its own integrator.
                    var integrator = m_integratorFunc();

                    integrationItem.Integrate(integrator, trajectory, preIntegrationStepTasks, postIntegrationStepTasks);
                }
            );

            foreach (var integrationItem in items)
            {
                var trajectories = integrationItem.Trajectories;

                foreach (var task in postIntegrationTasks)
                {
                    task.PostIntegration(integrationItem);
                }
            }

            foreach (var integrationItem in items)
            {
                integrationItem.FinalizeIntegration();
            }

            return true;
        }
    }
}
