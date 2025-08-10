// (c) 2016, 2017 Roland Boon

namespace Bfcs.MathObjects
{
    public interface INumberDouble : IMathObject
    {
        double Value { get; set; }

        void Set(string name, double value);
    }
}
