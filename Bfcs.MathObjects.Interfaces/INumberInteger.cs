// (c) 2016, 2017 Roland Boon

namespace Bfcs.MathObjects
{
    public interface INumberInteger : IMathObject
    {
        int Value { get; set; }

        void Set(string name, int value);
    }
}
