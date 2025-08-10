// (c) 2016, 2017 Roland Boon

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class NumberDouble : MathObject, INumberDouble
    {
        public double Value { get; set; }

        public NumberDouble(IIdentity identity) : base(identity)
        {
            Value = 0.0;
        }

        public void Set(string name, double value)
        {
            Identification.Rename(name);
            Value = value;
        }

        public override string ToString()
        {
            return Identification.Name + "(" + Value.ToString() + ")";
        }
    }
}
