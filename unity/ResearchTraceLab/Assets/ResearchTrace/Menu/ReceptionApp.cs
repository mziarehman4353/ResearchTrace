using UnityEngine;

namespace ResearchTrace.Foundation
{
    public sealed partial class ReceptionApp : MonoBehaviour
    {
        private enum ScreenState { Menu, Introduction, Walking, Paused, Record, Navigation, Connection, SampleCatalog, Seated, UsingEquipment }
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
        private enum SubjectPanel { None, Web, World, Animation }
        private SubjectPanel subjectPanel;
        private const string InstituteUrl = "https://researchtrace-fki.vercel.app";
        private string platformUrl = InstituteUrl;
        private Texture2D umsLogo;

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
            umsLogo = Resources.Load<Texture2D>("UMS/ums-logo");
            environment.Build();
            view = new GameObject("ResearchTrace Camera").AddComponent<Camera>();
            view.tag = "MainCamera";
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = ReceptionEnvironment.CampusSky;
            view.nearClipPlane = .06f;
            view.farClipPlane = 120;
            view.fieldOfView = 63;
            view.gameObject.AddComponent<AudioListener>();

            player = new GameObject("Reception visitor").AddComponent<CharacterController>();
            player.radius = .33f;
            player.height = 1.78f;
            player.center = new Vector3(0, .89f, 0);
            player.stepOffset = .24f;
            InitializeVisitor();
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
            if (UpdateCampusAction()) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (state == ScreenState.Walking) SetState(ScreenState.Paused);
                else if (state == ScreenState.Paused) SetState(ScreenState.Walking);
                else if (state == ScreenState.Connection || state == ScreenState.SampleCatalog)
                {
                    SetState(ScreenState.Navigation);
                    return;
                }
                else if (state == ScreenState.Record || state == ScreenState.Navigation)
                {
                    SetState(ScreenState.Walking);
                    return;
                }
                else if (state == ScreenState.Introduction) ShowMenu();
                else if (state == ScreenState.Menu) subjectPanel = SubjectPanel.None;
            }
            if (state == ScreenState.Walking && Cursor.lockState != CursorLockMode.Locked)
                SetState(ScreenState.Paused);
            if (state == ScreenState.Menu && subjectPanel == SubjectPanel.None && Input.GetKeyDown(KeyCode.Return)) Enter();

            if (state == ScreenState.Introduction)
            {
                introTime += Time.unscaledDeltaTime;
                float amount = Mathf.SmoothStep(0, 1, Mathf.Clamp01(introTime / 12));
                view.transform.position = Vector3.Lerp(ReceptionEnvironment.CampusMenuEye, new Vector3(-2.4f, 2.22f, -18f), amount);
                view.transform.LookAt(ReceptionEnvironment.CampusEntrance);
            }

            if (UpdateResearchInterface() || state != ScreenState.Walking)
            {
                if (state is not ScreenState.Seated and not ScreenState.UsingEquipment)
                    visitor?.AnimateVisitor(0f, 0f);
                return;
            }
            yaw += Input.GetAxisRaw("Mouse X") * 2.2f;
            pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * 2.2f, -55, 65);
            MoveVisitor(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), Time.deltaTime);
            nearbyStation = FindStation();
            nearbyCampusAction = nearbyStation == null ? FindCampusAction() : null;
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && state == ScreenState.Walking) SetState(ScreenState.Paused);
        }

        private void ShowMenu()
        {
            subjectPanel = SubjectPanel.None;
            SetState(ScreenState.Menu);
            view.transform.position = ReceptionEnvironment.CampusMenuEye;
            view.transform.LookAt(ReceptionEnvironment.CampusEntrance);
        }

        private void Enter() => StartVisitAt(ReceptionEnvironment.Spawn);

        private void StartVisitAt(Vector3 spawn)
        {
            player.enabled = false;
            player.transform.position = spawn;
            player.enabled = true;
            yaw = pitch = 0;
            if (visitor != null) visitor.transform.localRotation = Quaternion.identity;
            SetState(ScreenState.Walking);
            PositionVisitorCamera();
        }

        private void SetState(ScreenState next)
        {
            state = next;
            nearbyStation = null;
            nearbyCampusAction = null;
            if (visitor != null)
                visitor.gameObject.SetActive(next is not ScreenState.Menu and not ScreenState.Introduction);
            bool captured = next is ScreenState.Walking or ScreenState.Seated or ScreenState.UsingEquipment;
            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }

        private void OnDestroy()
        {
            connectionRequest?.Abort();
            AirQualityStudy.UseBundled();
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
            if (state is ScreenState.Walking or ScreenState.Seated or ScreenState.UsingEquipment)
            {
                DrawPanel(new Rect(24, 24, 490, 82), new Color(.03f, .09f, .07f, .90f));
                GUI.Label(new Rect(42, 38, 454, 28), ReceptionEnvironment.LocationAt(player.transform.position), text);
                string controls = ReceptionEnvironment.IsOutside(player.transform.position)
                    ? "WASD / arrows · Mouse · Tab for the campus directory"
                    : "WASD / arrows · Mouse · Tab for directions · Esc";
                GUI.Label(new Rect(42, 66, 454, 28), controls, text);
                if (state == ScreenState.Walking) DrawStationPrompt(width, height);
                DrawCampusPrompt(width, height);
            }
            else if (state == ScreenState.Record || state == ScreenState.Navigation)
                DrawResearchPanel(height);
            else if (state == ScreenState.Connection)
                DrawConnectionPanel(height);
            else if (state == ScreenState.SampleCatalog)
                DrawSampleCatalog(height);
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
                    DrawSubjectMenu(x, y);
                }
                else if (state == ScreenState.Introduction)
                {
                    string intro = introTime < 4
                        ? "ResearchTrace brings research records together."
                        : introTime < 8
                            ? "Follow a project to its data, experiment and evidence."
                            : "Follow the paved approach under the canopy to reach reception.";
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

                if (filmLoad == null && subjectPanel == SubjectPanel.None && state == ScreenState.Menu && !Application.isEditor &&
                    DrawButton(new Rect(x + 208, y + 348, 170, 44), "Exit", secondary)) Application.Quit();
                if (filmLoad == null && subjectPanel == SubjectPanel.None && DrawButton(new Rect(x, y + 348, 190, 44), roomTone.mute ? "Unmute room sound" : "Mute room sound", secondary))
                {
                    roomTone.mute = !roomTone.mute;
                    PlayerPrefs.SetInt("ResearchTrace.MuteAmbience", roomTone.mute ? 1 : 0);
                }
            }
            if (umsLogo != null)
            {
                float badgeX = width - 232;
                DrawPanel(new Rect(badgeX, 24, 208, 96), Color.white);
                GUI.DrawTexture(new Rect(badgeX + 11, 30, 186, 65), umsLogo, ScaleMode.ScaleToFit);
                DrawPanel(new Rect(badgeX, 95, 208, 25), new Color(.08f, .19f, .15f));
                GUI.Label(new Rect(badgeX + 12, 95, 195, 24), "FKI · Student project", GUI.skin.label);
            }
            GUI.matrix = matrix;
        }

        private void DrawSubjectMenu(float x, float y)
        {
            const string web = "Framework-Based Web Programming";
            const string world = "Virtual World";
            const string animation = "Computer Animation";
            if (subjectPanel == SubjectPanel.None)
            {
                GUI.Label(new Rect(x, y + 65, 390, 38), "UMS · FKI Academic Student Project", text);
                if (DrawButton(new Rect(x, y + 112, 378, 48), "Web Programming · Laravel", secondary)) subjectPanel = SubjectPanel.Web;
                if (DrawButton(new Rect(x, y + 171, 378, 48), "Virtual World · Unity", primary)) subjectPanel = SubjectPanel.World;
                if (DrawButton(new Rect(x, y + 230, 378, 48), "Computer Animation · Blender", secondary)) subjectPanel = SubjectPanel.Animation;
                return;
            }

            string heading = subjectPanel == SubjectPanel.Web ? web : subjectPanel == SubjectPanel.World ? world : animation;
            GUI.Label(new Rect(x, y + 73, 388, 34), heading, text);
            if (subjectPanel == SubjectPanel.Web)
            {
                GUI.Label(new Rect(x, y + 113, 378, 74),
                    "Author research in Laravel. In the institution, press Tab and choose Study connection to load your exhibit.", text);
                platformUrl = GUI.TextField(new Rect(x, y + 190, 378, 32), platformUrl, 1024);
                bool valid = TryPlatformAddress(platformUrl, out var address);
                GUI.enabled = valid;
                if (DrawButton(new Rect(x, y + 237, 378, 45), "Open Laravel in browser", primary))
                    Application.OpenURL(address.AbsoluteUri);
                GUI.enabled = true;
                GUI.Label(new Rect(x, y + 288, 378, 46),
                    !valid ? "Enter an HTTPS URL or a local HTTP URL." :
                    address.IsLoopback ? "Start the local Laravel server first." : "Sign in to your online research workspace.", text);
            }
            else if (subjectPanel == SubjectPanel.World)
            {
                GUI.Label(new Rect(x, y + 113, 378, 72),
                    "Explore the institution and inspect the active study at its stations. The bundled study works offline.", text);
                if (DrawButton(new Rect(x, y + 198, 378, 45), "Enter the institution", primary))
                {
                    subjectPanel = SubjectPanel.None;
                    Enter();
                }
                if (DrawButton(new Rect(x, y + 252, 378, 45), "Explore the introduction", secondary))
                {
                    subjectPanel = SubjectPanel.None;
                    introTime = 0;
                    SetState(ScreenState.Introduction);
                }
            }
            else
            {
                GUI.Label(new Rect(x, y + 113, 378, 80),
                    "Watch the narrated film featuring the Blender-rigged assistant, animated terminal and server racks.", text);
                GUI.enabled = filmLoad == null;
                if (DrawButton(new Rect(x, y + 198, 378, 45), "Play the ResearchTrace film", primary))
                {
                    ResearchTraceFilm.WalkthroughRequested = false;
                    filmLoad = ResearchTraceScenes.Load(ResearchTraceScenes.Film);
                    filmError = filmLoad == null ? "The film scene is unavailable in this build." : null;
                    if (filmLoad != null) roomTone.Stop();
                }
                if (DrawButton(new Rect(x, y + 251, 378, 45), "Watch institution walkthrough", secondary))
                {
                    ResearchTraceFilm.WalkthroughRequested = true;
                    filmLoad = ResearchTraceScenes.Load(ResearchTraceScenes.Film);
                    filmError = filmLoad == null ? "The walkthrough scene is unavailable." : null;
                    if (filmLoad != null) roomTone.Stop();
                }
                GUI.enabled = true;
                GUI.Label(new Rect(x, y + 302, 378, 44), filmLoad == null ? filmError ?? "" : "Opening the film…", text);
            }
            if (filmLoad == null && DrawButton(new Rect(x, y + 348, 175, 44), "Back", secondary))
                subjectPanel = SubjectPanel.None;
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
