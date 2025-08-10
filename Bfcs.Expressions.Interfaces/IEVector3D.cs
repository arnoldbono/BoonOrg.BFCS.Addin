// (c) 2016, 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.Expressions
{
	public interface IEVector3D : IIdentifiable, IVectorField, IToVector
	{
        IExpression this[int index] { get; set; }

        void Set(string x, string y, string z);

        void Set(IExpression x, IExpression y, IExpression z);

        void Set(IPoint point);

        void Set(IVector vector);

        void Set(IEVector3D vector);

        bool GetValues(IPoint point, IIdentifiableContainer container, out double[] values);

        bool GetValue(IPoint point, IIdentifiableContainer container, int index, out double value);

        void SetValues(double[] values);

        void SetValue(int index, double value);

        IExpression GetExpression(int i);

        void SetExpression(int index, IExpression expression);

        bool Parse(string parameters);
    }
}
