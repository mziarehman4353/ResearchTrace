using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class ResearchStation
    {
        internal enum Topic { Project, Dataset, Evidence, Experiment, Showcase, Datacenter }

        internal readonly Vector3 Position;
        internal readonly Topic Subject;
        internal readonly ResearchAssetMotion Motion;
        internal readonly string EquipmentClip;

        internal ResearchStation(Topic subject, Vector3 position, ResearchAssetMotion motion = null, string equipmentClip = null)
        {
            Subject = subject;
            Position = position;
            Motion = motion;
            EquipmentClip = equipmentClip;
        }

        internal string Title => AirQualityStudy.Record(Subject).title;
        internal string Details => AirQualityStudy.Record(Subject).Details();
    }
}
