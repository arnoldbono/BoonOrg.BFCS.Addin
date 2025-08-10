// (c) 2016, 2017 Roland Boon

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal sealed class NumberInteger : MathObject, INumberInteger
    {
        public int Value { get; set; }

        public NumberInteger(IIdentity identity) : base(identity)
        {
			Value = 0;
		}

        public void Set(string name, int value)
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
