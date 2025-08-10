// (c) 2016, 2017, 2018 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.Expressions
{
    /// <summary>
    /// A matrix with entries that are expressions, dependent on a location [X, Y, Z].
    /// </summary>
	public interface IEMatrix3D : IIdentifiable
	{
        IEVector3D GetColumn(int index);

        IMatrix3D GetMatrix(IPoint location, IIdentifiableContainer container);

        void SetColumn(int index, IEVector3D vector);

        bool Parse(string parameters);
    }
}
