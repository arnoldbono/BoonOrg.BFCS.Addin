// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;

namespace Bfcs.MathObjects.Domain
{
    internal class MathObject : IIdentifiable
    {
        private readonly IIdentity m_identity;

        public IIdentity Identification => m_identity;

        public MathObject(IIdentity identity)
        {
            m_identity = identity;
            m_identity.SetOwner(this);
        }
    }
}
