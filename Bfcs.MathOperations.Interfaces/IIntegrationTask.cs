// (c) 2016, 2017, 2018, 2023 Roland Boon

using System;
using System.Collections.Generic;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    /// <summary>
    /// An integration task is a task that needs to be done during integration.
    /// </summary>
    public interface IIntegrationTask
    {
    }

    /// <summary>
    /// Collects the trajectories from the integration item that (still) need to be integrated.
    /// </summary>
    public interface IHasCollectTrajectories : IIntegrationTask
    {
        void CollectTrajectories(IIntegrationItem integrationItem);
    }

    /// <summary>
    /// Task that needs to be done before integration.
    /// </summary>
    public interface IHasPreIntegrationTask : IIntegrationTask
    {
        void PreIntegration(IIntegrationItem integrationItem, IEnumerable<ITrajectory3D> trajectories);
    }

    /// <summary>
    /// Task that needs to be done after integration.
    /// </summary>
    public interface IHasPostIntegrationTask : IIntegrationTask
    {
        void PostIntegration(IIntegrationItem integrationItem);
    }

    /// <summary>
    /// Task that needs to be done before each integration step.
    /// </summary>
    public interface IHasPreIntegrationStepTask : IIntegrationTask
    {
        void PreIntegrationStep(IIntegrationItem integrationItem, ITrajectory3D trajectory);
    }

    /// <summary>
    /// Task that needs to be done after each integration step.
    /// </summary>
    public interface IHasPostIntegrationStepTask : IIntegrationTask
    {
        void PostIntegrationStep(IIntegrationItem integrationItem, ITrajectory3D trajectory);
    }
}
