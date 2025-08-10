// (c) 2016, 2017, 2018, 2023 Roland Boon

using System.Collections.Generic;
using System.Linq;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Domain.IntegrationTasks
{
    internal sealed class RefineTrajectorySurface : IRefineTrajectorySurface
    {
        private double m_accuracy = 0.0001;

        public void Configure(double accuracy)
        {
            m_accuracy = accuracy;
        }

        public void CollectTrajectories(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is ITrajectorySurface3D surface)
            {
                integrationItem.AddTrajectories(surface.GetTrajectories().Where(x => !x.Done));
            }
        }

        public void PostIntegration(IIntegrationItem integrationItem)
        {
            if (integrationItem.Item is ITrajectorySurface3D surface)
            {
                 surface.Refine(integrationItem.VectorFieldEvaluator, m_accuracy);
            }
        }
    }
}
