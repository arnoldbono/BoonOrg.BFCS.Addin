// (c) 2016, 2017 Roland Boon

using System.Collections;
using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Domain
{
    /// <summary>
    /// Polyline3D is a list of points.
    /// </summary>
    internal sealed class Polyline3D : MathObject, IPolyline3D
	{
        private readonly IPointCreator m_pointCreator;
        private readonly List<IPoint> m_points = new List<IPoint>();
        private IPoint m_selectedPoint = null;

        public Polyline3D(IIdentity identity, IPointCreator pointCreator) : base(identity)
		{
            m_pointCreator = pointCreator;
        }

        public IPoint this[int i]
        {
            get { return m_points[i]; }
            set { m_points[i] = value; }
        }

        public IPoint SelectedPoint
        {
            get { return m_selectedPoint; }
            set { m_selectedPoint = value; }
        }

        public void Add(IPoint item)
        {
            m_points.Add(item);
        }

        public void Clear()
        {
            m_points.Clear();
        }

        public bool Contains(IPoint item)
        {
            return m_points.Contains(item);
        }

        public void CopyTo(IPoint[] array, int arrayIndex)
        {
            m_points.CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return m_points.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool Remove(IPoint item)
        {
            return m_points.Remove(item);
        }

        public void RemoveAt(int index)
        {
            m_points.RemoveAt(index);
        }

        public void Insert(int index, IPoint item)
        {
            m_points.Insert(index, item);
        }

        public int IndexOf(IPoint item)
        {
            return m_points.IndexOf(item);
        }

        public IEnumerator<IPoint> GetEnumerator()
        {
            return m_points.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return m_points.GetEnumerator();
        }
    }
}
