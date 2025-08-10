// (c) 2016 Roland Boon

namespace Bfcs.MathObjects
{
    public interface IWorkerThread
    {
        bool Active { get; }
        bool Stopping { get; }
        void Lock();
        void Release();
    }
}
