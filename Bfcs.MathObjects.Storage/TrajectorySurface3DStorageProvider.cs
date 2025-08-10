// (c) 2018, 2023 Roland Boon

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

using BoonOrg.Storage;
using Bfcs.MathObjects.Services;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class TrajectorySurface3DStorageProvider : StorageProviderBase<ITrajectorySurface3D>
    {
        private readonly Func<ITrajectoryRibbon> m_trajectoryRibbonFunc;
        private readonly Func<ITrajectoryRibbonSurface> m_trajectoryRibbonSurfaceFunc;
        private readonly IWavefrontService m_wavefrontService;
        private readonly IStorageProvider<ITrajectory3D> m_trajectoryStorageProvider;

        public TrajectorySurface3DStorageProvider(Func<ITrajectoryRibbon> trajectoryRibbonFunc,
            Func<ITrajectoryRibbonSurface> trajectoryRibbonSurfaceFunc,
            IWavefrontService wavefrontService,
            Func<ITrajectorySurface3D> trajectorySurfaceFunc,
            IStorageProvider<ITrajectory3D> trajectoryStorageProvider,
            IStorageIdentifier storageIdentifier) :
                base(trajectorySurfaceFunc, storageIdentifier)
        {
            m_trajectoryRibbonFunc = trajectoryRibbonFunc;
            m_trajectoryRibbonSurfaceFunc = trajectoryRibbonSurfaceFunc;
            m_trajectoryStorageProvider = trajectoryStorageProvider;
            m_wavefrontService = wavefrontService;
        }

        public override void ReadContent(BinaryReader reader, IDocument document, ITrajectorySurface3D surface)
        {
            int trajectoryCount = reader.ReadInt32();
            for (int i = 0; i < trajectoryCount; ++i)
            {
                reader.ReadString(); // dump the typeIdentifier.
                var trajectory = m_trajectoryStorageProvider.Create(reader, document);
                m_trajectoryStorageProvider.ReadContent(reader, document, trajectory);
                surface.AddTrajectory(trajectory);
            }

            int trajectoryRibbonSurfaceCount = reader.ReadInt32();
            var trajectoryRibbonSurfaces = new List<ITrajectoryRibbonSurface>();

            for (int i = 0; i < trajectoryRibbonSurfaceCount; ++i)
            {
                int trajectoryRibbonCount = reader.ReadInt32();

                var trajectoryRibbons = new List<ITrajectoryRibbon>();
                for (int j = 0; j < trajectoryRibbonCount; ++j)
                {
                    var trajectoryRibbon = m_trajectoryRibbonFunc();
                    trajectoryRibbon.Done = reader.ReadBoolean();
                    for (int k = 0; k < 5; ++k)
                    {
                        trajectoryRibbon.TrajectoryIds[k] = StorageIdentifier.ReadId(reader);
                    }

                    trajectoryRibbons.Add(trajectoryRibbon);
                }

                int wavefrontCount = reader.ReadInt32();
                var wavefronts = new List<IWavefront>();
                for (int j = 0; j < wavefrontCount; ++j)
                {
                    bool wavefrontDone = reader.ReadBoolean();
                    int timeStep = reader.ReadInt32();

                    int wavefrontPointCount = reader.ReadInt32();

                    var wavefrontPoints = new List<IWavefrontPoint>();
                    for (int k = 0; k < wavefrontPointCount; ++k)
                    {
                        int pointIndex = reader.ReadInt32();
                        var trajectoryId = StorageIdentifier.ReadId(reader);

                        var wavefrontPoint = m_wavefrontService.CreateWavefrontPoint(trajectoryId, pointIndex);
                        wavefrontPoints.Add(wavefrontPoint);
                    }

                    var wavefront = m_wavefrontService.CreateWavefront(wavefrontPoints, timeStep);
                    wavefront.Done = wavefrontDone;
                    wavefronts.Add(wavefront);
                }

                var trajectoryRibbonSurface = m_trajectoryRibbonSurfaceFunc();
                trajectoryRibbonSurface.Set(trajectoryRibbons, surface, -1);
                trajectoryRibbonSurface.Set(wavefronts);

                trajectoryRibbonSurfaces.Add(trajectoryRibbonSurface);
            }

            surface.Set(trajectoryRibbonSurfaces);
        }

        public override void WriteContent(ITrajectorySurface3D surface, BinaryWriter writer)
        {
            var trajectories = surface.GetTrajectories();
            writer.Write(trajectories.Count);
            foreach (var trajectory in trajectories)
            {
                // Also writes a typeIdentifier which needs to be ignored when reading.
                m_trajectoryStorageProvider.Write(trajectory, writer);
            }

            var trajectoryRibbonSurfaces = surface.TrajectoryRibbonSurfaces.ToList();
            writer.Write(trajectoryRibbonSurfaces.Count);
            foreach (var trajectoryRibbonSurface in trajectoryRibbonSurfaces)
            {
                var trajectoryRibbons = trajectoryRibbonSurface.Ribbons.ToList();
                writer.Write(trajectoryRibbons.Count);
                foreach (var trajectoryRibbon in trajectoryRibbons)
                {
                    writer.Write(trajectoryRibbon.Done);
                    foreach (var id in trajectoryRibbon.TrajectoryIds)
                    {
                        StorageIdentifier.WriteId(writer, id);
                    }
                }

                var wavefronts = trajectoryRibbonSurface.Wavefronts.ToList();
                writer.Write(wavefronts.Count);
                foreach (var wavefront in wavefronts)
                {
                    writer.Write(wavefront.Done);
                    writer.Write(wavefront.TimeStep);

                    var wavefrontPoints = wavefront.WavefrontPoints.ToList();
                    writer.Write(wavefrontPoints.Count);
                    foreach (var wavefrontPoint in wavefrontPoints)
                    {
                        writer.Write(wavefrontPoint.PointIndex);
                        StorageIdentifier.WriteId(writer, wavefrontPoint.TrajectoryId);
                    }
                }
            }
        }
    }
}
