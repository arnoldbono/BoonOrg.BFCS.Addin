// (c) 2018, 2023 Roland Boon

using System;
using System.IO;

using BoonOrg.Storage;
using BoonOrg.Geometry.Creators;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class Trajectory3DStorageProvider : StorageProviderBase<ITrajectory3D>
    {
        private readonly IPointCreator m_pointCreator;
        private readonly IVectorCreator m_vectorCreator;

        public Trajectory3DStorageProvider(Func<ITrajectory3D> func,
            IStorageIdentifier storageIdentifier,
            IPointCreator pointCreator,
            IVectorCreator vectorCreator) :
            base(func, storageIdentifier)
        {
            m_pointCreator = pointCreator;
            m_vectorCreator = vectorCreator;
        }

        public override void ReadContent(BinaryReader reader, IDocument document, ITrajectory3D trajectory)
        {
            trajectory.Properties = (ETrajectoryProperties)reader.ReadInt32();
            trajectory.StepSize = reader.ReadDouble();
            trajectory.FirstTimeStep = reader.ReadInt32();
            trajectory.LastTimeStep = reader.ReadInt32();
            int count = reader.ReadInt32();

            for (int i = 0; i < count; ++i)
            {
                var location = m_pointCreator.Create();
                var tangent = m_vectorCreator.Create();
                Read(location, reader);
                Read(tangent, reader);
                var point = trajectory.CreateAndAdd(location, tangent);
                point.StepSize = reader.ReadDouble();
                point.StepLength = reader.ReadDouble();
                point.TrajectoryLength = reader.ReadDouble();
                point.SetMarker((Marker)reader.ReadInt32(), true);
            }
        }

        public override void WriteContent(ITrajectory3D trajectory, BinaryWriter writer)
        {
            writer.Write((System.Int32)trajectory.Properties);
            writer.Write(trajectory.StepSize);
            writer.Write(trajectory.FirstTimeStep);
            writer.Write(trajectory.LastTimeStep);
            writer.Write(trajectory.Count);

            foreach (var point in trajectory)
            {
                Write(point.Position, writer);
                Write(point.Tangent, writer);
                writer.Write(point.StepSize);
                writer.Write(point.StepLength);
                writer.Write(point.TrajectoryLength);
                writer.Write((System.Int32)point.Marker);
            }
        }
    }
}
