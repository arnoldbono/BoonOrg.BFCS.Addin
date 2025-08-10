// (c) 2018 Roland Boon

using System.Collections;
using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Geometry.Visualization;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// A collection of colors.
    /// </summary>
    internal sealed class ColorCollection : MathObject, IColorCollection
    {
        private readonly List<IColor> m_colors = new List<IColor>();

        public ColorCollection(IIdentity identity) : base(identity)
		{
        }

        public void Add(IColor color)
        {
            m_colors.Add(color);
        }

        public bool Remove(IColor item)
        {
            return m_colors.Remove(item);
        }

        public void Clear()
        {
            m_colors.Clear();
        }

        public bool Contains(IColor item)
        {
            return m_colors.Contains(item);
        }

        public int Count => m_colors.Count;

        public bool IsReadOnly => false;

        public void CopyTo(IColor[] array, int arrayIndex)
        {
            m_colors.CopyTo(array, arrayIndex);
        }

        public IEnumerator<IColor> GetEnumerator()
        {
            return m_colors.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return m_colors.GetEnumerator();
        }
    }
}
