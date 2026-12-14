using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp : MonoBehaviour
    {
        private enum ScreenState { Menu, Introduction, Walking, Paused, Record, Navigation }
        [SerializeField] private Material surface;
        private ScreenState state;
        private Camera view;
        private CharacterController player;
        private AudioSource roomTone;
        private float yaw;
        private float pitch;
        private float introTime;
        private GUIStyle title;
        private GUIStyle text;
        private GUIStyle primary;
        private GUIStyle secondary;
        private Texture2D tile;
        private AsyncOperation filmLoad;
        private string filmError;

        private void Awake()
        {
            if (surface == null) surface = Resources.Load<Material>("ReceptionSurface");
            if (surface == null)
            {
                Debug.LogError("ResearchTrace reception material is unavailable.");
                enabled = false;
                return;
            }
            environment = new ReceptionEnvironment(transform, surface);
            environment.Build();
            view = new GameObject("ResearchTrace Camera").AddComponent<Camera>();
            view.tag = "MainCamera";
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.075f, .15f, .15f);
            view.nearClipPlane = .06f;
            view.farClipPlane = 70;
            view.fieldOfView = 63;
            view.gameObject.AddComponent<AudioListener>();

            player = new GameObject("Reception visitor").AddComponent<CharacterController>();
            player.radius = .33f;
            player.height = 1.78f;
            player.center = new Vector3(0, .89f, 0);
            player.stepOffset = .24f;
            roomTone = view.gameObject.AddComponent<AudioSource>();
            roomTone.clip = MakeRoomTone();
            roomTone.loop = true;
            roomTone.volume = .18f;
            roomTone.mute = PlayerPrefs.GetInt("ResearchTrace.MuteAmbience") == 1;
            roomTone.Play();
            ShowMenu();
        }

        private void Update()
        {
            if (filmLoad != null) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (state == ScreenState.Walking) SetState(ScreenState.Paused);
                else if (state == ScreenState.Paused) SetState(ScreenState.Walking);
                else if (state == ScreenState.Record || state == ScreenState.Navigation)
                {
                    SetState(ScreenState.Walking);
                    return;
                }
                else if (state == ScreenState.Introduction) ShowMenu();
            }
            if (state == ScreenState.Walking && Cursor.lockState != CursorLockMode.Locked)
                SetState(ScreenState.Paused);
            if (state == ScreenState.Menu && Input.GetKeyDown(KeyCode.Return)) Enter();

            if (state == ScreenState.Introduction)
            {
                introTime += Time.unscaledDeltaTime;
                float amount = Mathf.SmoothStep(0, 1, Mathf.Clamp01(introTime / 12));
                view.transform.position = Vector3.Lerp(ReceptionEnvironment.MenuEye, new Vector3(-3.4f, 2.22f, -5.1f), amount);
                view.transform.LookAt(ReceptionEnvironment.MenuTarget);
            }

            if (UpdateResearchInterface() || state != ScreenState.Walking) return;
            yaw += Input.GetAxisRaw("Mouse X") * 2.2f;
            pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 2.2f, -75, 75);
            Quaternion facing = Quaternion.Euler(0, yaw, 0);
            Vector3 movement = new(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
            player.SimpleMove(facing * Vector3.ClampMagnitude(movement, 1) * 3.35f);
            view.transform.position = player.transform.position + Vector3.up * 1.63f;
            view.transform.rotation = Quaternion.Euler(pitch, yaw, 0);
            nearbyStation = FindStation();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && state == ScreenState.Walking) SetState(ScreenState.Paused);
        }

        private void ShowMenu()
        {
            SetState(ScreenState.Menu);
            view.transform.position = ReceptionEnvironment.MenuEye;
            view.transform.LookAt(ReceptionEnvironment.MenuTarget);
        }

        private void Enter()
        {
            player.enabled = false;
            player.transform.position = ReceptionEnvironment.Spawn;
            player.enabled = true;
            yaw = pitch = 0;
            view.transform.SetPositionAndRotation(ReceptionEnvironment.Spawn + Vector3.up * 1.63f, Quaternion.identity);
            SetState(ScreenState.Walking);
        }

        private void SetState(ScreenState next)
        {
            state = next;
            nearbyStation = null;
            bool captured = next == ScreenState.Walking;
            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }

        private void OnDestroy()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (tile != null) Destroy(tile);
            if (roomTone != null && roomTone.clip != null) Destroy(roomTone.clip);
            environment?.ReleaseMaterials();
        }

        private void OnGUI()
        {
            if (view == null) return;
            PrepareStyles();
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0) return;
            Matrix4x4 matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            if (state == ScreenState.Walking)
            {
                DrawPanel(new Rect(24, 24, 490, 82), new Color(.03f, .09f, .07f, .90f));
                GUI.Label(new Rect(42, 38, 454, 28), ReceptionEnvironment.LocationAt(player.transform.position), text);
                GUI.Label(new Rect(42, 66, 454, 28), "WASD / arrows · Mouse · Tab for directions · Esc", text);
                DrawStationPrompt(width, height);
            }
            else if (state == ScreenState.Record || state == ScreenState.Navigation)
                DrawResearchPanel(height);
            else
            {
                DrawPanel(new Rect(0, 0, width, height), new Color(.015f, .038f, .03f, .26f));
                Rect panel = new(46, (height - 500) / 2, 454, 500);
                DrawPanel(panel, new Color(.035f, .11f, .085f, .96f));
                float x = panel.x + 34;
                float y = panel.y + 43;
                GUI.Label(new Rect(x, y, 400, 62), state == ScreenState.Paused ? "Visit paused" : "ResearchTrace", title);
                if (state == ScreenState.Menu)
                {
                    GUI.Label(new Rect(x, y + 65, 390, 38), "Explore. Investigate. Reproduce.", text);
                    GUI.enabled = filmLoad == null;
                    if (DrawButton(new Rect(x, y + 112, 378, 48), "Enter ResearchTrace", primary)) Enter();
                    if (DrawButton(new Rect(x, y + 171, 378, 48), "Explore the introduction", secondary))
                    {
                        introTime = 0;
                        SetState(ScreenState.Introduction);
                    }
                    if (DrawButton(new Rect(x, y + 230, 378, 48), "Watch the ResearchTrace film", secondary))
                    {
                        filmLoad = ResearchTraceScenes.Load(ResearchTraceScenes.Film);
                        filmError = filmLoad == null ? "The film scene is unavailable in this build." : null;
                        if (filmLoad != null) roomTone.Stop();
                    }
                    GUI.enabled = true;
                    GUI.Label(new Rect(x, y + 293, 378, 30), filmLoad == null ? filmError ?? "" : "Opening the film…", text);
                }
                else if (state == ScreenState.Introduction)
                {
                    string intro = introTime < 4
                        ? "ResearchTrace brings research records together."
                        : introTime < 8
                            ? "Follow a project to its data, experiment and evidence."
                            : "Begin at the reception desk and use the directory to orient yourself.";
                    GUI.Label(new Rect(x, y + 71, 378, 76), intro, text);
                    if (DrawButton(new Rect(x, y + 153, 378, 52), "Enter ResearchTrace", primary)) Enter();
                    if (DrawButton(new Rect(x, y + 216, 378, 49), "Back to menu", secondary)) ShowMenu();
                }
                else
                {
                    GUI.Label(new Rect(x, y + 68, 378, 51), "WASD or arrow keys to walk. Move the mouse to look.", text);
                    if (DrawButton(new Rect(x, y + 134, 378, 52), "Resume visit", primary)) SetState(ScreenState.Walking);
                    if (DrawButton(new Rect(x, y + 199, 378, 52), "Return to main menu", secondary)) ShowMenu();
                }

                if (filmLoad == null && state == ScreenState.Menu && !Application.isEditor &&
                    DrawButton(new Rect(x + 208, y + 348, 170, 44), "Exit", secondary)) Application.Quit();
                if (filmLoad == null && DrawButton(new Rect(x, y + 348, 190, 44), roomTone.mute ? "Unmute room sound" : "Mute room sound", secondary))
                {
                    roomTone.mute = !roomTone.mute;
                    PlayerPrefs.SetInt("ResearchTrace.MuteAmbience", roomTone.mute ? 1 : 0);
                }
            }
            GUI.matrix = matrix;
        }

        private void PrepareStyles()
        {
            if (title != null) return;
            tile = new Texture2D(1, 1);
            tile.SetPixel(0, 0, Color.white);
            tile.Apply();
            title = new GUIStyle(GUI.skin.label) { fontSize = 51, fontStyle = FontStyle.Bold };
            title.normal.textColor = new Color(.93f, .97f, .90f);
            researchHeading = new GUIStyle(title) { fontSize = 29 };
            text = new GUIStyle(GUI.skin.label) { fontSize = 19, wordWrap = true };
            text.normal.textColor = new Color(.81f, .91f, .85f);
            primary = ButtonStyle(new Color(.055f, .15f, .105f));
            secondary = ButtonStyle(Color.white);
        }

        private GUIStyle ButtonStyle(Color foreground)
        {
            GUIStyle style = new() { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            foreach (GUIStyleState buttonState in new[] { style.normal, style.hover, style.active, style.focused,
                style.onNormal, style.onHover, style.onActive, style.onFocused })
            {
                buttonState.textColor = foreground;
            }
            return style;
        }

        private bool DrawButton(Rect bounds, string label, GUIStyle style)
        {
            Color background = style == primary ? new Color(.69f, .89f, .69f) : new Color(.15f, .28f, .23f);
            if (GUI.enabled && bounds.Contains(Event.current.mousePosition))
                background = Color.Lerp(background, Color.white, .12f);
            if (!GUI.enabled) background.a = .45f;
            DrawPanel(bounds, background);
            return GUI.Button(bounds, label, style);
        }

        private void DrawPanel(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, tile);
            GUI.color = old;
        }

        private static AudioClip MakeRoomTone()
        {
            const int rate = 22050;
            float[] samples = new float[rate * 4];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float) rate;
                float envelope = .7f + .3f * Mathf.Cos(Mathf.PI * .5f * t);
                samples[i] = envelope * (.026f * Mathf.Sin(2 * Mathf.PI * 58 * t)
                    + .013f * Mathf.Sin(2 * Mathf.PI * 87.25f * t)
                    + .007f * Mathf.Sin(2 * Mathf.PI * 116 * t));
            }
            AudioClip clip = AudioClip.Create("ResearchTrace reception ambience", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
