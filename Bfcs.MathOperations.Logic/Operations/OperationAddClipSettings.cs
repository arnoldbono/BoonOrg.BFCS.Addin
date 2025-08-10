// (c) 2017, 2018, 2023 Roland Boon

using System;

using BoonOrg.Identification;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationAddClipSettings : Operation
    {
        public OperationAddClipSettings(IParameterCollection parameters) : base(parameters)
        {
        }

        public override bool Execute(IIdentifiableContainer container)
        {
            if (!Parameters.GetString(@"type", out string type) ||
                !Parameters.GetString(@"name", out string name) ||
                !Parameters.GetString(@"critical", out string critical))
            {
                return false;
            }

            type = type.ToLower();
            critical = critical.ToLower();

            var clipSettings = Parameters.GetIdentifiableOrCreate<IClipSettings>(name, container);

            if (type == @"box")
            {
                if (!Parameters.Get(@"min", container, out IPoint min) ||
                    !Parameters.Get(@"max", container, out IPoint max))
                {
                    return false;
                }

                var box = Parameters.GetIdentifiableOrCreate<IBox3D>(@"name", container);
                box.Minimum.Set(min);
                box.Maximum.Set(max);
                clipSettings.Add(box);
            }
            else if (type == @"plane")
            {
                if (!Parameters.Get(@"location", container, out IPoint location) ||
                    !Parameters.Get(@"normal", container, out IVector normal))
                {
                    return false;
                }

                var plane = Parameters.GetIdentifiableOrCreate<IPlane3D>(@"name", container);
                plane.Origin = location;
                plane.Normal = normal;
                clipSettings.Add(plane);
            }
            else
            {
                return false;
            }

            if (critical == @"no")
            {
                // TODO : Add an IAttribute to inform ClipPassThrough
            }

            return true;
        }
    }
}
