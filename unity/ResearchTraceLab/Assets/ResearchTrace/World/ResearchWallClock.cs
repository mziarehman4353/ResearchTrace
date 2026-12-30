using System;
using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class ResearchWallClock : MonoBehaviour
    {
        private Transform hour;
        private Transform minute;
        private Transform second;

        internal void SetHands(Transform hourHand, Transform minuteHand, Transform secondHand)
        {
            hour = hourHand;
            minute = minuteHand;
            second = secondHand;
            Refresh();
            InvokeRepeating(nameof(Refresh), 1f, 1f);
        }

        private void Refresh()
        {
            DateTime time = DateTime.Now;
            hour.localRotation = Quaternion.Euler(0, 0, -30f * (time.Hour % 12 + time.Minute / 60f));
            minute.localRotation = Quaternion.Euler(0, 0, -6f * time.Minute);
            second.localRotation = Quaternion.Euler(0, 0, -6f * time.Second);
        }
    }
}
