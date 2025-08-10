// (c) 2018, 2023 Roland Boon

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class SurfaceIntegrationTask : ISurfaceIntegrationTask
    {
        public void CollectTrajectories(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is ITrajectorySurface3D surface)
            {
                integrationItem.AddTrajectories(surface.GetTrajectories());
            }
        }

        public void PostIntegration(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is ITrajectorySurface3D surface)
            {
                surface.AdvanceWavefronts();
            }
        }
    }
}
