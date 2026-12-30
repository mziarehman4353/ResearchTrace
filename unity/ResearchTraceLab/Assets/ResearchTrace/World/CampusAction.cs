using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class CampusAction
    {
        internal readonly Vector3 Target;
        internal readonly Vector3 Seat;
        internal readonly float SeatHeading;
        internal readonly ResearchAssetMotion Cooler;
        internal readonly GameObject Cup;
        internal readonly GameObject Stream;

        internal CampusAction(Vector3 target, Vector3 seat, float heading)
        {
            Target = target;
            Seat = seat;
            SeatHeading = heading;
        }

        internal CampusAction(Vector3 target, ResearchAssetMotion cooler, GameObject cup, GameObject stream)
        {
            Target = target;
            Cooler = cooler;
            Cup = cup;
            Stream = stream;
        }

        internal bool IsSeat => Cooler == null;
        internal string Title => IsSeat ? "Seat" : "Drinking water";
        internal string Instruction => IsSeat ? "E or left-click to sit" : "E or left-click to fill a cup and drink";
    }
}
