using UnityEngine;
using UnityEngine.SceneManagement;

namespace ResearchTrace.Foundation
{
    public static class ResearchTraceScenes
    {
        public const string World = "Assets/ResearchTrace/Menu/ResearchTrace.unity";
        public const string Film = "Assets/ResearchTrace/Film/ResearchTraceFilm.unity";

        internal static AsyncOperation Load(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene))
                return null;

            return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
        }
    }
}
