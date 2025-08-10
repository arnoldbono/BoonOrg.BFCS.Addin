// (c) 2017, 2018 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Geometry;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddSphere : Operation
    {
        private readonly Func<ISphere3D> m_sphereFunc;

        public OperationAddSphere(IParameterCollection parameters,
            Func<ISphere3D> sphereFunc) : base(parameters)
        {
            m_sphereFunc = sphereFunc;
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"name", out string name) ||
                !Parameters.Get(@"radius", container, out double radius) ||
                !Parameters.Get(@"center", container, out IPoint center))
            {
                return false;
            }

            // Find three optional parameters.
            double zmin = -1.0;
            double zmax = 1.0;
            double thetaMax = 360.0;

            if (!GetOptionalParameter(@"zmax", container, ref zmax) ||
                !GetOptionalParameter(@"zmin", container, ref zmin) ||
                !GetOptionalParameter(@"thetamax", container, ref thetaMax))
            {
                return false;
            }

            var sphere = container.FindByName<ISphere3D>(name);
            if (sphere != null)
            {
                container.Remove(sphere);
            }

            sphere = m_sphereFunc();
            sphere.Identification.Rename(name);
            sphere.Radius = radius;
            sphere.MinZ = zmin;
            sphere.MaxZ = zmax;
            sphere.ThetaMax = thetaMax;
            sphere.Origin = center;

            container.Add(sphere);
            return true;
        }

        private bool GetOptionalParameter(string parameterName, IIdentifiableContainer container, ref double value)
        {
            IParameter parameter = Parameters.GetParameter(parameterName);
            return parameter == null || Parameters.Get(parameter, container, out value);
        }
    }
}
