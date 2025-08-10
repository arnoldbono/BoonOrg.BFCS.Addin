// (c) 2016, 2018, 2023 Roland Boon

using System.Collections.Generic;

using BoonOrg.Identification;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations
{
    public interface IIntegrationItem
    {
        IIdentifiable Item { get; }

        IIntegrationSettings IntegrationSettings { get; }

        IEnumerable<ITrajectory3D> Trajectories { get; }

        IVectorFieldEvaluator VectorFieldEvaluator { get; }

        void AddTrajectory(ITrajectory3D trajectory);

        void AddTrajectories(IEnumerable<ITrajectory3D> trajectories);

        void Configure(IIdentifiable item, IIntegrationSettings integrationSettings, IVectorFieldEvaluator vectorFieldEvaluator);

        void Integrate(IIntegrator integrator, ITrajectory3D trajectory,
            IHasPreIntegrationStepTask[] preIntegrationStepTasks,
            IHasPostIntegrationStepTask[] postIntegrationStepTasks);

        void FinalizeIntegration();
    }
}
