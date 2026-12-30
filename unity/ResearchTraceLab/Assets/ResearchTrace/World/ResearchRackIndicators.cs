using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class ResearchRackIndicators : MonoBehaviour
    {
        private Renderer[] lights;
        private int scan;

        internal void SetLights(Renderer[] indicators)
        {
            lights = indicators;
            InvokeRepeating(nameof(Step), 0f, .28f);
        }

        private void Step()
        {
            for (int i = 0; i < lights.Length; i++)
                lights[i].enabled = i == 0 || i == 1 + scan;
            scan = (scan + 1) % (lights.Length - 1);
        }
    }
}
