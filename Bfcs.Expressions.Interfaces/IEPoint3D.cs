// (c) 2016, 2017 Roland Boon

using BoonOrg.Identification;
using BoonOrg.Geometry;

namespace Bfcs.Expressions
{
	public interface IEPoint3D : IIdentifiable, IToPoint
	{
        IExpression this[int index] { get; set; }

        void Set(string x, string y, string z);

        void Set(IExpression x, IExpression y, IExpression z);

        void Set(IPoint point);

        void Set(IVector vector);

        void Set(IEPoint3D point);

        double[] GetValues(IIdentifiableContainer container);

        void SetValues(double[] values);

        double GetValue(IIdentifiableContainer container, int index);

        void SetValue(int index, double value);

        IExpression GetExpression(int i);

        void SetExpression(int index, IExpression expression);

        bool Parse(string parameters);
    }
}
