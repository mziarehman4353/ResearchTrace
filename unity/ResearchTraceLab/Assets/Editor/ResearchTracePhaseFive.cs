using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ResearchTracePhaseFive
{
    private const string FilmScene = "Assets/ResearchTrace/Film/ResearchTraceFilm.unity";
    private const string CampusExportPending = "ResearchTrace.CampusFilmExport";
    private const string WalkthroughExportPending = "ResearchTrace.WalkthroughExport";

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
        BeginExport(Path.Combine("Builds/Phase5", DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")));
    }

    public static void ExportCampusFilm()
    {
        SessionState.SetBool(CampusExportPending, true);
        BeginExport("Builds/CampusPhase6/Capture");
    }

    [MenuItem("ResearchTrace/Export UMS Institution Walkthrough")]
    public static void ExportWalkthrough()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        SessionState.SetBool(WalkthroughExportPending, Application.isBatchMode);
        Environment.SetEnvironmentVariable("RESEARCHTRACE_WALKTHROUGH", "1");
        BeginExport(Path.Combine("Builds/UMSPhase6/Capture", DateTime.Now.ToString("yyyyMMdd-HHmmss")));
    }

    [InitializeOnLoadMethod]
    private static void FinishCampusExport()
    {
        if (!SessionState.GetBool(CampusExportPending, false)) return;
        EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;
            SessionState.EraseBool(CampusExportPending);
            EditorApplication.Exit(File.Exists("Builds/CampusPhase6/Capture/ResearchTrace.mp4") ? 0 : 1);
        };
    }

    [InitializeOnLoadMethod]
    private static void FinishWalkthroughExport()
    {
        if (!SessionState.GetBool(WalkthroughExportPending, false)) return;
        EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;
            SessionState.EraseBool(WalkthroughExportPending);
            string folder = SessionState.GetString("ResearchTrace.WalkthroughFolder", "");
            EditorApplication.Exit(File.Exists(Path.Combine(folder, "WalkthroughRaw.mp4")) ? 0 : 1);
        };
    }

    private static void BeginExport(string outputPath)
    {
        EditorSceneManager.OpenScene(FilmScene);
        string folder = Path.GetFullPath(outputPath);
        if (SessionState.GetBool(WalkthroughExportPending, false)) SessionState.SetString("ResearchTrace.WalkthroughFolder", folder);
        Environment.SetEnvironmentVariable("RESEARCHTRACE_FILM_CAPTURE", folder);
        Type gameView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        if (gameView != null && !Application.isBatchMode) EditorWindow.GetWindow(gameView).Focus();
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("ResearchTrace/Open Phase 5 Film", true)]
    [MenuItem("ResearchTrace/Export Phase 5 Film (MP4)", true)]
    private static bool CanOpenFilm() => !EditorApplication.isPlayingOrWillChangePlaymode;
}
