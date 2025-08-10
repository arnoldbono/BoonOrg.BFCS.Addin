// (c) 2018, 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class PointIntegrationTask : IPointIntegrationTask
    {
        public void CollectTrajectories(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is ITrajectory3D trajectory)
            {
                integrationItem.AddTrajectory(trajectory);
            }
        }
    }
}
