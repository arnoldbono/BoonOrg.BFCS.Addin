// (c) 2023 Roland Boon

using System;

using BoonOrg.Commands;
using BoonOrg.Functions;
using BoonOrg.Functions.Domain;
using BoonOrg.Geometry;
using BoonOrg.Geometry.Creators;
using BoonOrg.Identification;
using BoonOrg.Storage;

using Bfcs.MathObjects;

namespace Bfcs.MathOperations.Operations.Logic
{
    internal sealed class OperationWavefrontsToTrimesh : Operation, IExecuteWithCommandExecuter
    {
        private readonly IWavefrontToTrajectoryConverter m_wavefrontToTrajectoryConverter;
        private readonly ITrajectoryToTrimeshConverter m_trajectoryToTrimeshConverter;
        private readonly ITrimeshCreator m_trimeshCreator;
        private readonly IDocumentServer m_documentServer;

        public OperationWavefrontsToTrimesh(IParameterCollection parameters,
            IWavefrontToTrajectoryConverter wavefrontToTrajectoryConverter,
            ITrajectoryToTrimeshConverter trajectoryToTrimeshConverter,
            ITrimeshCreator trimeshCreator,
            IDocumentServer documentServer) : base(parameters)
        {
            m_wavefrontToTrajectoryConverter = wavefrontToTrajectoryConverter;
            m_trajectoryToTrimeshConverter = trajectoryToTrimeshConverter;
            m_trimeshCreator = trimeshCreator;
            m_documentServer = documentServer;
        }

        public bool Execute(ICommandExecuter commandExecuter)
        {
            var document = m_documentServer.Document;
            var container = document.Get<IIdentifiableContainer>();

            if (!Parameters.GetIdentifiable(@"surface", container, out ITrajectorySurface3D surface) ||
                !Parameters.Get(@"radius", container, out double cylinderRadius) ||
                !Parameters.GetString(@"trimesh", out var name))
            {
                return false;
            }

            if (!Parameters.GetInt(@"multiple", out var lengthMultiple))
            {
                lengthMultiple = 2;
            }

            if (!Parameters.GetInt(@"stride", out var stride))
            {
                stride = 1;
            }

            if (!Parameters.GetString(@"material", out var material))
            {
                material = @"gold";
            }

            var geometryContainer = document.Get<IGeometryContainer>();
            var geometry = geometryContainer.Get(name);
            if (geometry != null)
            {
                geometryContainer.RemoveGeometry(geometry);
            }

            m_trimeshCreator.Clear();

            var index = 0;
            var count = 0;
            foreach (var wavefront in surface.Wavefronts)
            {
                if (++index % stride != 0)
                {
                    continue;
                }

                m_wavefrontToTrajectoryConverter.Convert(wavefront, surface, out var trajectory);
                var trimesh = m_trajectoryToTrimeshConverter.TrajectoryToTubularTrimesh(trajectory, cylinderRadius, lengthMultiple, @"temp");
                m_trimeshCreator.AddTrimesh(trimesh);
                trimesh.Clear();
                trajectory.Clear();
                ++count;
            }

            if (count == 0)
            {
                return false;
            }

            var wavefrontTrimesh = m_trimeshCreator.Create(name);
            wavefrontTrimesh.Material = material;
            geometryContainer.AddGeometry(wavefrontTrimesh);

            return true;
        }
    }
}
