using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ResearchTracePhaseFive
{
    private const string FilmScene = "Assets/ResearchTrace/Film/ResearchTraceFilm.unity";

    [MenuItem("ResearchTrace/Open Phase 5 Film")]
    public static void OpenFilm()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(FilmScene);
    }

    [MenuItem("ResearchTrace/Export Phase 5 Film (MP4)")]
    public static void ExportFilm()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(FilmScene);
        string folder = Path.GetFullPath(Path.Combine("Builds/Phase5", DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")));
        Environment.SetEnvironmentVariable("RESEARCHTRACE_FILM_CAPTURE", folder);
        Type gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gameView != null) EditorWindow.GetWindow(gameView).Focus();
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("ResearchTrace/Open Phase 5 Film", true)]
    [MenuItem("ResearchTrace/Export Phase 5 Film (MP4)", true)]
    private static bool CanOpenFilm() => !EditorApplication.isPlayingOrWillChangePlaymode;
}
