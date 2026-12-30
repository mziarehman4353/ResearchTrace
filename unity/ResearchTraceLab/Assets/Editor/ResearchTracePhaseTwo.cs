using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using ResearchTrace.Foundation;
using UnityEditor;
using UnityEngine;

public static class ResearchTracePhaseTwo
{
    private const string PendingBatchCheck = "ResearchTrace.VerifyWalkingRoutes";

    public static void VerifyInPlayMode()
    {
        ResearchTracePhaseSix.Validate();
        ResearchTracePhaseOne.Open();
        SessionState.SetBool(PendingBatchCheck, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void RegisterBatchCheck()
    {
        if (!SessionState.GetBool(PendingBatchCheck, false)) return;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;
            SessionState.EraseBool(PendingBatchCheck);
            int exitCode = 0;
            try
            {
                VerifyWalkingRoutes();
                if (SessionState.GetBool(ResearchTraceAnimationAssets.VerifyDeploymentKey, false))
                {
                    SessionState.EraseBool(ResearchTraceAnimationAssets.VerifyDeploymentKey);
                    ResearchTraceAnimationAssets.CheckWorldPlacement();
                    VerifyVisitorCamera();
                    VerifyFurnishedRooms();
                    VerifyCampusInteractions();
                    VerifyRoomDirectory();
                    VerifyStudyCatalog();
                    if (BeginLiveExhibitCheck()) return;
                }
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                exitCode = 1;
            }
            EditorApplication.Exit(exitCode);
        };
    }

    private static void VerifyStudyCatalog()
    {
        const BindingFlags access = BindingFlags.NonPublic | BindingFlags.Static;
        Type study = typeof(AirQualityStudy);
        var select = study.GetMethod("SelectSample", access);
        var restore = study.GetMethod("UseBundled", access);
        var project = study.GetProperty("ProjectId", access);
        var charts = study.GetProperty("HasIllustrativeCharts", access);
        for (int index = 0; index < 5; index++)
        {
            select.Invoke(null, new object[] { index });
            if ((string)project.GetValue(null) != $"RT-FKI-{index + 1:000}" || (bool)charts.GetValue(null))
                throw new InvalidOperationException("A sample selected the wrong project or unrelated air-quality metrics.");
        }
        restore.Invoke(null, null);
        if ((string)project.GetValue(null) != "RT-JKT-001" || !(bool)charts.GetValue(null))
            throw new InvalidOperationException("The original bundled study was not restored.");
        Debug.Log("ResearchTrace sample catalog passed: all five FKI studies and Jakarta chart restoration.");
    }

    [Serializable]
    private sealed class LiveCheck
    {
        public string url;
        public string token;
        public string projectId;
        public int revision;
    }

    private static bool BeginLiveExhibitCheck()
    {
        string fixture = Environment.GetEnvironmentVariable("RESEARCHTRACE_QA_EXHIBIT");
        if (string.IsNullOrEmpty(fixture)) return false;
        var check = JsonUtility.FromJson<LiveCheck>(File.ReadAllText(fixture));
        var app = UnityEngine.Object.FindAnyObjectByType<ReceptionApp>();
        const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags access = BindingFlags.NonPublic | BindingFlags.Static;
        var refresh = typeof(ReceptionApp).GetMethod("RefreshStudy", instance);
        var request = typeof(ReceptionApp).GetField("connectionRequest", instance);
        var study = typeof(AirQualityStudy);
        app.StartCoroutine((IEnumerator)refresh.Invoke(app, new object[] { check.url, check.token }));
        double deadline = EditorApplication.timeSinceStartup + 30;
        void CheckResult()
        {
            if (request.GetValue(app) != null && EditorApplication.timeSinceStartup < deadline) return;
            EditorApplication.update -= CheckResult;
            bool received = (string)study.GetProperty("SourceLabel", access).GetValue(null) == "Live Laravel exhibit" &&
                (string)study.GetProperty("ProjectId", access).GetValue(null) == check.projectId &&
                (int)study.GetProperty("Revision", access).GetValue(null) == check.revision;
            study.GetMethod("UseBundled", access).Invoke(null, null);
            if (received) Debug.Log("ResearchTrace live integration passed: Unity fetched the expected private Laravel project and saved revision.");
            else Debug.LogError("ResearchTrace live integration failed to load the expected private project revision.");
            EditorApplication.Exit(received ? 0 : 1);
        }
        EditorApplication.update += CheckResult;
        return true;
    }

    private static void VerifyRoomDirectory()
    {
        var app = UnityEngine.Object.FindAnyObjectByType<ReceptionApp>();
        var controller = GameObject.Find("Reception visitor").GetComponent<CharacterController>();
        const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
        var startVisit = typeof(ReceptionApp).GetMethod("StartVisitAt", instance);
        var environment = typeof(ReceptionApp).Assembly.GetType("ResearchTrace.Foundation.ReceptionEnvironment");
        var approach = environment.GetMethod("RoomApproach", BindingFlags.NonPublic | BindingFlags.Static);
        for (int room = 0; room < 6; room++)
        {
            Vector3 destination = (Vector3)approach.Invoke(null, new object[] { room });
            startVisit.Invoke(app, new object[] { destination });
            Physics.SyncTransforms();
            WalkTo(controller, destination.x, 23f);
        }
        Debug.Log("ResearchTrace presentation directory passed: all six room shortcuts open on reachable entrance approaches.");
    }

    private static void VerifyCampusInteractions()
    {
        var app = UnityEngine.Object.FindAnyObjectByType<ReceptionApp>();
        var player = GameObject.Find("Reception visitor").GetComponent<CharacterController>();
        var avatar = player.transform.Find("ResearchVisitor").GetComponentInChildren<Animation>();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var start = typeof(ReceptionApp).GetMethod("StartVisitAt", flags);
        var interact = typeof(ReceptionApp).GetMethod("TryCampusAction", flags);
        Vector3 approach = new(6.6f, .05f, -6.35f);
        start.Invoke(app, new object[] { approach });
        Physics.SyncTransforms();
        Camera.main.transform.rotation = Quaternion.LookRotation(new Vector3(6.6f, .72f, -5f) - (approach + 1.63f * Vector3.up));
        if (!(bool)interact.Invoke(app, null) || player.enabled || !Playing(avatar, "Sit"))
            throw new InvalidOperationException("The reception bench did not seat the researcher.");
        var stand = (IEnumerator)typeof(ReceptionApp).GetMethod("StandUp", flags).Invoke(app, null);
        if (!stand.MoveNext() || !Playing(avatar, "Stand") || stand.MoveNext() ||
            !player.enabled || Vector3.Distance(player.transform.position, approach) > .01f)
            throw new InvalidOperationException("Standing did not restore the visitor and walking controller.");

        approach = new Vector3(8.5f, .05f, -9.55f);
        start.Invoke(app, new object[] { approach });
        Physics.SyncTransforms();
        Camera.main.transform.rotation = Quaternion.LookRotation(new Vector3(8.5f, 1.25f, -8.07f) - (approach + 1.63f * Vector3.up));
        object cooler = typeof(ReceptionApp).GetMethod("FindCampusAction", flags).Invoke(app, null);
        if (cooler == null) throw new InvalidOperationException("The water cooler could not be targeted.");
        var water = (IEnumerator)typeof(ReceptionApp).GetMethod("DrinkAt", flags).Invoke(app, new[] { cooler });
        if (!water.MoveNext() || !Playing(GameObject.Find("WaterCooler").GetComponentInChildren<Animation>(), "PressTap") ||
            !water.MoveNext() || GameObject.Find("Water stream") == null ||
            !water.MoveNext() || GameObject.Find("Water stream") != null ||
            !water.MoveNext() || !Playing(avatar, "Drink"))
            throw new InvalidOperationException("The cooler did not sequence the tap, water stream and drink animation.");
        Debug.Log("ResearchTrace Campus Phase 4 passed: sit, stand, tap, fill and drink action sequence.");
    }

    private static bool Playing(Animation player, string clip) =>
        player.Cast<AnimationState>().Any(state => state.name.EndsWith(clip, StringComparison.Ordinal) && player.IsPlaying(state.name));

    private static void VerifyFurnishedRooms()
    {
        var reception = GameObject.Find("ResearchTrace Reception").transform;
        var furnished = reception.Cast<Transform>().Prepend(reception)
            .Count(room => room.Find("Wall clock") != null && room.Find("Research poster") != null);
        if (furnished != 7)
            throw new InvalidOperationException("Reception and all six rooms need a clock and research poster.");
        var app = UnityEngine.Object.FindFirstObjectByType<ReceptionApp>();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var start = typeof(ReceptionApp).GetMethod("StartVisitAt", flags);
        var find = typeof(ReceptionApp).GetMethod("FindStation", flags);
        foreach (var target in new[] { new Vector3(-7.98f, 1.30f, 29.27f), new Vector3(7.38f, 1.27f, 28.88f),
            new Vector3(14.38f, 1.41f, 28.90f) })
        {
            Vector3 feet = new(target.x, .05f, target.z - 1.6f);
            start.Invoke(app, new object[] { feet });
            Physics.SyncTransforms();
            Camera.main.transform.rotation = Quaternion.LookRotation(target - (feet + Vector3.up * 1.63f));
            object station = find.Invoke(app, null);
            if (station == null || Vector3.Distance(target,
                (Vector3)station.GetType().GetField("Position", flags).GetValue(station)) > .04f)
                throw new InvalidOperationException($"The furnished equipment blocked its station near {target}.");
            string clip = (string)station.GetType().GetField("EquipmentClip", flags).GetValue(station);
            if (!(bool)typeof(ReceptionApp).GetMethod("TryOpenStation", flags).Invoke(app, null))
                throw new InvalidOperationException($"The instrument record did not open near {target}.");
            if (clip != null)
            {
                var animation = clip == "InletCheck" ? GameObject.Find("AirMonitor") : GameObject.Find("ParticulateSampler");
                if (!Playing(animation.GetComponentInChildren<Animation>(), clip))
                    throw new InvalidOperationException($"The equipment animation {clip} did not start.");
            }
        }
        Debug.Log("ResearchTrace interiors passed: seven clocks and posters, plus reachable monitor, sampler and analysis terminal stations.");
    }

    private static void VerifyVisitorCamera()
    {
        var app = UnityEngine.Object.FindFirstObjectByType<ReceptionApp>();
        var player = GameObject.Find("Reception visitor").transform;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var startVisit = typeof(ReceptionApp).GetMethod("StartVisitAt", flags);
        var adjustCamera = typeof(ReceptionApp).GetMethod("PositionVisitorCamera", flags);
        startVisit.Invoke(app, new object[] { new Vector3(0, .05f, -29f) });
        Physics.SyncTransforms();
        adjustCamera.Invoke(app, null);
        var visitor = player.Find("ResearchVisitor");
        var uniform = visitor.GetComponentsInChildren<SkinnedMeshRenderer>();
        var camera = Camera.main.transform;
        if (uniform.Length == 0 || uniform.Any(piece => piece.forceRenderingOff) ||
            camera.position.z >= player.position.z - 2.5f)
            throw new InvalidOperationException("The outdoor camera does not show the playable researcher from behind.");
        var animator = visitor.GetComponentInChildren<Animation>();
        typeof(ReceptionApp).GetMethod("ReachForStation", flags).Invoke(app, new object[] { player.position + Vector3.forward });
        if (!animator.Cast<AnimationState>().Any(clip => clip.name.EndsWith("Reach", StringComparison.Ordinal) && animator.IsPlaying(clip.name)))
            throw new InvalidOperationException("Opening a record did not start the visitor's reach.");

        startVisit.Invoke(app, new object[] { new Vector3(5, .05f, -11.05f) });
        Physics.SyncTransforms();
        adjustCamera.Invoke(app, null);
        if (camera.position.z < -11.48f || uniform.Any(piece => !piece.forceRenderingOff))
            throw new InvalidOperationException("The camera did not retract and hide the avatar beside the reception wall.");
        Debug.Log("ResearchTrace playable researcher passed: third-person arrival, reach animation and wall-safe camera.");
    }

    [MenuItem("ResearchTrace/Verify Phase 2 walking routes")]
    public static void VerifyWalkingRoutes()
    {
        var visitor = GameObject.Find("Reception visitor");
        if (!EditorApplication.isPlaying || visitor == null ||
            !visitor.TryGetComponent(out CharacterController controller))
            throw new InvalidOperationException("Open the ResearchTrace scene and start Play Mode first.");

        Vector3 originalPosition = visitor.transform.position;
        try
        {
            Place(controller, new Vector3(0, .05f, -29f));
            WalkTo(controller, 0, -9.1f);
            WalkTo(controller, 0, -37f);
            WalkTo(controller, -32f, -37f);
            WalkTo(controller, -32f, 37f);
            WalkTo(controller, 43f, 37f);
            WalkTo(controller, 43f, -37f);
            WalkTo(controller, 0, -37f);
            WalkTo(controller, 0, -54.9f);
            CollisionFlags boundary = controller.Move(Vector3.back * 2);
            if ((boundary & CollisionFlags.Sides) == 0 || controller.transform.position.z <= -55.8f)
                throw new InvalidOperationException("The campus perimeter did not stop the visitor.");
            WalkTo(controller, 0, -9.1f);
            Debug.Log("ResearchTrace campus passed: exterior spawn, two-way entrance, full exterior walking loop and perimeter collision.");

            WalkTo(controller, -7.25f, -9.1f);
            WalkTo(controller, -7.25f, 15.5f);
            foreach (float x in new[] { -22f, -11f, 0f, 11f, 22f, 33f })
            {
                WalkTo(controller, x, 15.5f);
                WalkTo(controller, x, 23f);
                WalkTo(controller, x, 15.5f);
            }

            WalkTo(controller, 37.7f, 15.5f);
            CollisionFlags impact = controller.Move(Vector3.right * 2);
            if ((impact & CollisionFlags.Sides) == 0 || controller.transform.position.x >= 38.5f)
                throw new InvalidOperationException("The concourse perimeter did not stop the visitor.");

            WalkTo(controller, 7.25f, 15.5f);
            WalkTo(controller, 7.25f, 7f);
            WalkTo(controller, 0, 7f);
            WalkTo(controller, 0, -9.1f);
            Debug.Log("ResearchTrace walking routes passed: all six research rooms, both reception passages, supported floors and concourse perimeter collision.");
        }
        finally
        {
            Place(controller, originalPosition);
        }
    }

    private static void WalkTo(CharacterController controller, float x, float z)
    {
        Vector3 target = new(x, 0, z);
        Vector3 start = controller.transform.position;
        Vector3 direction = target - new Vector3(start.x, 0, start.z);
        int steps = Mathf.Max(1, Mathf.CeilToInt(direction.magnitude / .2f));
        for (int step = 0; step < steps; step++)
        {
            controller.Move(direction / steps + Vector3.down * .07f);
            Vector3 position = controller.transform.position;
            if (position.y < -.15f)
                throw new InvalidOperationException($"The visitor fell below the floor near {position}.");
        }

        Vector3 finish = controller.transform.position;
        if (Vector2.Distance(new Vector2(finish.x, finish.z), new Vector2(x, z)) > .20f)
            throw new InvalidOperationException($"The route to ({x}, {z}) was blocked near {finish}.");
    }

    private static void Place(CharacterController controller, Vector3 position)
    {
        controller.enabled = false;
        controller.transform.position = position;
        controller.enabled = true;
        Physics.SyncTransforms();
    }
}
