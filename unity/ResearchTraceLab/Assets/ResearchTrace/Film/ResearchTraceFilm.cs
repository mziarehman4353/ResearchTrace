using System;
using System.Collections;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using Unity.Collections;
using UnityEditor.Media;
#endif

namespace ResearchTrace.Foundation
{
    public sealed partial class ResearchTraceFilm : MonoBehaviour
    {
        private static readonly string[] Titles =
        {
            "Fragmented research", "The research challenge", "Introducing ResearchTrace",
            "Connecting research records", "Reproducing an experiment", "Inside the institute",
            "Research you can trace"
        };
        private static readonly string[] WalkthroughTitles =
        {
            "Welcome to the UMS-inspired campus", "Reception and information", "Research Workspace",
            "Dataset Discovery Center", "Evidence and Publication Library", "Experimental Research Laboratory",
            "Scientific Exhibition and Showcase", "Datacenter and Digital Infrastructure", "Explore ResearchTrace"
        };
        internal static bool WalkthroughRequested;

        private const int SampleRate = 22050;
        private const int CaptureRate = 30;
        private const int WalkthroughCaptureRate = 24;
        private Camera filmCamera;
        private AudioSource soundtrack;
        private AudioClip soundtrackClip;
        private string[] narration;
        private float[] chapterStart;
        private string[] filmTitles;
        private bool walkthrough;
        private Texture2D white;
        private GUIStyle heading;
        private GUIStyle caption;
        private float start;
        private float elapsed;
        private int chapter;
        private bool finished;
        private string captureFolder;
        private int frame;
        private int frameCount;
        private AsyncOperation menuLoad;
        private string menuError;
        private Texture2D umsLogo;

        private void Awake()
        {
            walkthrough = WalkthroughRequested || Environment.GetEnvironmentVariable("RESEARCHTRACE_WALKTHROUGH") == "1";
            WalkthroughRequested = false;
            Environment.SetEnvironmentVariable("RESEARCHTRACE_WALKTHROUGH", null);
            filmTitles = walkthrough ? WalkthroughTitles : Titles;
            chapterStart = new float[filmTitles.Length + 1];
            Material surface = Resources.Load<Material>("ReceptionSurface");
            TextAsset script = Resources.Load<TextAsset>(walkthrough ? "Film/Walkthrough/Narration" : "Film/Narration");
            narration = script == null ? Array.Empty<string>() :
                script.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (surface == null || narration.Length != filmTitles.Length)
            {
                Debug.LogError("The ResearchTrace film requires its narration script and the shared URP material.");
                enabled = false;
                return;
            }

            if (walkthrough) BuildWalkthroughSet(surface);
            else BuildSets(surface);
            umsLogo = Resources.Load<Texture2D>("UMS/ums-logo");
            filmCamera = new GameObject("Film camera").AddComponent<Camera>();
            filmCamera.transform.SetParent(transform, false);
            filmCamera.tag = "MainCamera";
            filmCamera.clearFlags = CameraClearFlags.SolidColor;
            filmCamera.backgroundColor = new Color(.022f, .047f, .045f);
            filmCamera.fieldOfView = 47;
            filmCamera.farClipPlane = 80;
            filmCamera.gameObject.AddComponent<AudioListener>();
            soundtrack = filmCamera.gameObject.AddComponent<AudioSource>();
            soundtrackClip = BuildSoundtrack(out float[] audio);
            soundtrack.clip = soundtrackClip;
            white = new Texture2D(1, 1);
            white.SetPixel(0, 0, Color.white);
            white.Apply();
            Replay();

            #if UNITY_EDITOR
            string export = Environment.GetEnvironmentVariable("RESEARCHTRACE_FILM_CAPTURE");
            if (!string.IsNullOrWhiteSpace(export))
            {
                Environment.SetEnvironmentVariable("RESEARCHTRACE_FILM_CAPTURE", null);
                captureFolder = Path.GetFullPath(export);
                Directory.CreateDirectory(captureFolder);
                frameCount = Mathf.CeilToInt(chapterStart[^1] * (walkthrough ? WalkthroughCaptureRate : CaptureRate));
                soundtrack.Stop();
                StartCoroutine(walkthrough ? CaptureWalkthrough(audio) : Capture(audio));
            }
            #endif
        }

        private void Replay()
        {
            start = Time.unscaledTime;
            elapsed = 0;
            chapter = 0;
            finished = false;
            soundtrack.Stop();
            soundtrack.Play();
            PresentShot();
        }

        private void Update()
        {
            if (menuLoad != null) return;
            if (captureFolder != null)
                elapsed = frame / (float)(walkthrough ? WalkthroughCaptureRate : CaptureRate);
            else if (!finished)
                elapsed = Time.unscaledTime - start;

            finished = elapsed >= chapterStart[^1];
            while (chapter + 1 < filmTitles.Length && elapsed >= chapterStart[chapter + 1]) chapter++;
            PresentShot();
            if (captureFolder == null)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) ReturnToMenu();
                else if (Input.GetKeyDown(KeyCode.R)) Replay();
            }
        }

        private void ReturnToMenu()
        {
            if (menuLoad != null) return;
            menuLoad = ResearchTraceScenes.Load(ResearchTraceScenes.World);
            if (menuLoad != null) soundtrack.Stop();
            else menuError = "The main menu scene is unavailable.";
        }

        private void OnGUI()
        {
            if (white == null) return;
            heading ??= new GUIStyle(GUI.skin.label) { fontSize = 38, fontStyle = FontStyle.Bold };
            caption ??= new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true, alignment = TextAnchor.UpperCenter };
            heading.normal.textColor = new Color(.90f, .98f, .91f);
            caption.normal.textColor = new Color(.90f, .98f, .91f);

            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            if (scale <= 0) return;
            Matrix4x4 matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Fill(new Rect(0, 0, width, 80), new Color(.015f, .039f, .033f, .95f));
            Fill(new Rect(0, height - 119, width, 119), new Color(.015f, .039f, .033f, .95f));
            Fill(new Rect(36, 61, 45, 3), new Color(.51f, .86f, .66f));
            GUI.Label(new Rect(33, 10, width - 66, 57), filmTitles[chapter], heading);
            float captionWidth = Mathf.Min(width - 90, 1080);
            string line = finished ? "Press R to replay" : narration[chapter];
            GUI.Label(new Rect((width - captionWidth) / 2, height - 96, captionWidth, 78), line, caption);
            if (umsLogo != null)
            {
                Fill(new Rect(width - 215, 89, 191, 83), Color.white);
                GUI.DrawTexture(new Rect(width - 207, 94, 175, 53), umsLogo, ScaleMode.ScaleToFit);
                Fill(new Rect(width - 215, 147, 191, 25), new Color(.08f, .19f, .15f));
                GUI.Label(new Rect(width - 207, 147, 175, 24), "FKI · Student project", GUI.skin.label);
            }

            float local = elapsed - chapterStart[chapter];
            float remaining = chapterStart[chapter + 1] - elapsed;
            float fade = Mathf.Max(1 - Mathf.Clamp01(local / .35f), 1 - Mathf.Clamp01(remaining / .35f));
            if (fade > 0 && !finished) Fill(new Rect(0, 0, width, height), new Color(.01f, .025f, .02f, fade));
            if (captureFolder == null)
            {
                GUI.enabled = menuLoad == null;
                if (GUI.Button(new Rect(width - 266, 24, 92, 32), "Replay (R)")) Replay();
                if (GUI.Button(new Rect(width - 164, 24, 140, 32), "Main menu (Esc)")) ReturnToMenu();
                GUI.enabled = true;
                if (menuLoad != null || menuError != null)
                    GUI.Label(new Rect(width - 555, 84, 530, 35), menuLoad == null ? menuError : "Opening the main menu…", caption);
            }
            GUI.matrix = matrix;
        }

        private void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, white);
            GUI.color = previous;
        }

        private AudioClip BuildSoundtrack(out float[] mix)
        {
            var voices = new AudioClip[filmTitles.Length];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = Resources.Load<AudioClip>($"{(walkthrough ? "Film/Walkthrough" : "Film")}/Voice{i + 1}");
                float readTime = voices[i] == null ? narration[i].Length / 15f : voices[i].length;
                chapterStart[i + 1] = chapterStart[i] + Mathf.Max(walkthrough ? (i == 0 ? 15f : 9f) : (i == 5 ? 21f : 8f), readTime + 2f);
                if (voices[i] == null) Debug.LogWarning($"ResearchTrace film narration clip {i + 1} is missing.");
            }

            mix = new float[Mathf.CeilToInt(chapterStart[^1] * SampleRate)];
            for (int i = 0; i < mix.Length; i++)
            {
                float t = i / (float)SampleRate;
                float envelope = Mathf.Min(1, t) * Mathf.Clamp01((chapterStart[^1] - t) / 1.5f);
                float pulse = .65f + .35f * Mathf.Sin(t * 1.3f);
                float chord = Mathf.Sin(t * 2 * Mathf.PI * 110f) + .52f * Mathf.Sin(t * 2 * Mathf.PI * 164.81f)
                    + .28f * Mathf.Sin(t * 2 * Mathf.PI * 261.63f);
                mix[i] = chord * .027f * pulse * envelope;
            }
            for (int i = 0; i < voices.Length; i++)
            {
                int offset = Mathf.RoundToInt((chapterStart[i] + .68f) * SampleRate);
                for (int j = 0; j < SampleRate / 3 && offset - SampleRate / 3 + j < mix.Length; j++)
                {
                    float t = j / (float)SampleRate;
                    mix[offset - SampleRate / 3 + j] += Mathf.Sin(t * Mathf.PI * 880f) * .055f * Mathf.Exp(-t * 16);
                }
                AudioClip voice = voices[i];
                if (voice == null) continue;
                var samples = new float[voice.samples * voice.channels];
                if (!voice.GetData(samples, 0))
                {
                    Debug.LogError($"Could not read narration samples for chapter {i + 1}.");
                    continue;
                }
                int length = Mathf.Min(mix.Length - offset, Mathf.CeilToInt(voice.length * SampleRate));
                for (int j = 0; j < length; j++)
                {
                    int source = Mathf.Min(voice.samples - 1, (int)((long)j * voice.frequency / SampleRate)) * voice.channels;
                    mix[offset + j] = Mathf.Clamp(mix[offset + j] + samples[source] * .8f, -.98f, .98f);
                }
            }
            var clip = AudioClip.Create("ResearchTrace film mix", mix.Length, 1, SampleRate, false);
            clip.SetData(mix, 0);
            return clip;
        }

        #if UNITY_EDITOR
        private IEnumerator Capture(float[] audio)
        {
            yield return new WaitForEndOfFrame();
            int width = Screen.width & ~1;
            int height = Screen.height & ~1;
            if (width < 320 || height < 180)
                throw new InvalidOperationException("The film capture needs a Game view of at least 320 × 180.");

            var videoTrack = new VideoTrackAttributes
            {
                width = (uint)width,
                height = (uint)height,
                frameRate = new MediaRational(CaptureRate),
                includeAlpha = false
            };
            const int exportSampleRate = 48000;
            const int channels = 2;
            var audioTrack = new AudioTrackAttributes
            {
                sampleRate = new MediaRational(exportSampleRate),
                channelCount = channels,
                language = "en"
            };
            string pending = Path.Combine(captureFolder, "ResearchTrace-in-progress.mp4");
            string complete = Path.Combine(captureFolder, "ResearchTrace.mp4");
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
            const int samplesPerFrame = exportSampleRate / CaptureRate;
            var buffer = new NativeArray<float>(samplesPerFrame * channels, Allocator.Persistent);
            try
            {
                using var encoder = new MediaEncoder(pending, videoTrack, audioTrack);
                while (frame < frameCount)
                {
                    if ((Screen.width & ~1) != width || (Screen.height & ~1) != height)
                        throw new InvalidOperationException("The Game view was resized during film capture.");
                    image.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
                    image.Apply(false, false);
                    encoder.AddFrame(image);
                    int offset = frame * samplesPerFrame;
                    for (int i = 0; i < samplesPerFrame; i++)
                    {
                        double source = (offset + i) * (double)SampleRate / exportSampleRate;
                        int left = (int)source;
                        float sample = left + 1 < audio.Length
                            ? Mathf.Lerp(audio[left], audio[left + 1], (float)(source - left)) : 0f;
                        buffer[i * channels] = buffer[i * channels + 1] = sample;
                    }
                    encoder.AddSamples(buffer);
                    frame++;
                    if (frame < frameCount) yield return new WaitForEndOfFrame();
                }
            }
            finally
            {
                buffer.Dispose();
                Destroy(image);
            }
            File.Move(pending, complete);
            Debug.Log($"ResearchTrace film exported to {complete}");
            UnityEditor.EditorApplication.isPlaying = false;
        }
        #endif

        private void OnDestroy()
        {
            if (white != null) Destroy(white);
            if (soundtrackClip != null) Destroy(soundtrackClip);
            foreach (Material material in setMaterials.Values) Destroy(material);
            institute?.ReleaseMaterials();
        }
    }
}
