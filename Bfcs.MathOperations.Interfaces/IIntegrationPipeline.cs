// (c) 2017, 2018, 2023 Roland Boon

using BoonOrg.Identification;

namespace Bfcs.MathOperations
{
    public interface IIntegrationPipeline : IIdentifiable
    {
        bool Execute();

        void Add(IIntegrationTask task);

        void Add(IIntegrationItem item);

        void Clear();
    }
}
