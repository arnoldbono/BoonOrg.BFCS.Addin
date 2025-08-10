// (c) 2018, 2023 Roland Boon

using System;
using System.IO;
using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Storage;

namespace Bfcs.MathObjects.Storage
{
    internal sealed class ClipSettingsStorageProvider : StorageProviderBase<IClipSettings>
    {
        public ClipSettingsStorageProvider(Func<IClipSettings> func, IStorageIdentifier storageIdentifier) :
            base(func, storageIdentifier)
        {
        }

        public override void ReadContent(BinaryReader reader, IDocument document, IClipSettings clipSettings)
        {
            clipSettings.Adaptive = reader.ReadBoolean();
            clipSettings.Picard = reader.ReadBoolean();
            clipSettings.DistanceNorm = reader.ReadBoolean();
            clipSettings.AdaptiveAccuracy = reader.ReadDouble();
            clipSettings.MaxIterations = reader.ReadInt32();

            int count = reader.ReadInt32();
            var distanceItems = new List<string>();
            for (int i = 0; i < count; ++i)
            {
                distanceItems.Add(reader.ReadString());
            }

            StorageIdentifier.AddPostSerializationAction(new Action<IIdentifiableContainer>((container) =>
            {
                foreach (var distanceItem in distanceItems)
                {
                    var referredItem = (IDistance)container.FindReferal(distanceItem);
                    if (referredItem != null)
                    {
                        clipSettings.Add(referredItem);
                    }
                }
            }));
        }

        public override void WriteContent(IClipSettings clipSettings, BinaryWriter writer)
        {
            writer.Write(clipSettings.Adaptive);
            writer.Write(clipSettings.Picard);
            writer.Write(clipSettings.DistanceNorm);
            writer.Write(clipSettings.AdaptiveAccuracy);
            writer.Write(clipSettings.MaxIterations);

            writer.Write(clipSettings.DistanceItems.Count);
            foreach (var distanceItem in clipSettings.DistanceItems)
            {
                writer.Write(distanceItem.Identification.Reference);
            }
        }
    }
}
