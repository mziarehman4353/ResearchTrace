using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using Unity.Collections;
using UnityEditor.Media;
using UnityEngine.Rendering.Universal;
#endif

namespace ResearchTrace.Foundation
{
    public sealed partial class ResearchTraceFilm
    {
        private void BuildWalkthroughSet(Material surface)
        {
            institute = new ReceptionEnvironment(transform, surface);
            institute.Build();
            campusVisitor = ResearchAssetMotion.Place(transform, "ResearchVisitor", new Vector3(0, 0, -25), 0, "Idle");
        }

        private void PresentWalkthroughShot()
        {
            filmCamera.backgroundColor = ReceptionEnvironment.CampusSky;
            filmCamera.fieldOfView = 61;
            float local = elapsed - chapterStart[chapter];
            float t = Mathf.Clamp01(local / (chapterStart[chapter + 1] - chapterStart[chapter]));
            if (chapter == 0)
            {
                if (t < .25f)
                {
                    VisitorVisible(false);
                    Pose(new Vector3(-2, 6, -34), new Vector3(-8, 5.2f, -35), new Vector3(-24, 5, -49), t * 4);
                }
                else if (t < .50f)
                {
                    Pose(new Vector3(-6, 3.3f, -30), new Vector3(-10, 3.1f, -32), new Vector3(-22, 5.5f, -23), (t - .25f) * 4);
                }
                else if (t < .75f)
                {
                    Pose(new Vector3(10.5f, 3.6f, -32), new Vector3(15, 3.5f, -33), new Vector3(25, 4.3f, -22), (t - .5f) * 4);
                }
                else
                {
                    float arrival = (t - .75f) * 4;
                    MoveVisitor(new Vector3(0, 0, -24), new Vector3(0, 0, -20), arrival, local);
                    Pose(new Vector3(0, 2.8f, -31), new Vector3(0, 2.55f, -26), ReceptionEnvironment.CampusEntrance, arrival);
                }
                return;
            }
            if (chapter == 1)
            {
                if (t < .58f)
                {
                    float entrance = t / .58f;
                    MoveVisitor(new Vector3(0, 0, -16), new Vector3(0, 0, -5.5f), entrance, local);
                    Pose(new Vector3(0, 2.55f, -20), new Vector3(0, 2.4f, -9.5f), new Vector3(0, 2.5f, 10.8f), entrance);
                }
                else
                {
                    VisitorVisible(false);
                    Pose(new Vector3(-5.5f, 2.45f, -7), new Vector3(-1.4f, 2.45f, -3.2f), new Vector3(2.1f, 2.4f, 7.5f), (t - .58f) / .42f);
                }
                return;
            }
            if (chapter == 8)
            {
                MoveVisitor(new Vector3(0, 0, -22), new Vector3(0, 0, -18), t, local);
                Pose(new Vector3(4.6f, 3.4f, -29), new Vector3(0, 2.8f, -25), new Vector3(0, 3.2f, -12), t);
                return;
            }

            int room = chapter - 2;
            float x = (room - 2) * 11f;
            Vector3 target = room switch
            {
                0 => new Vector3(x + 2.8f, 1.8f, 27.6f),
                1 => new Vector3(x + 3.0f, 1.9f, 29.3f),
                3 => new Vector3(x - 3.1f, 1.85f, 29.1f),
                _ => new Vector3(x, 2.35f, 31.2f)
            };
            if (room == 0) institute.Assistant?.SampleWorkstation(Mathf.Repeat(local * .46f, 1));
            if (room == 1 || room == 3)
            {
                ResearchStation.Topic topic = room == 1 ? ResearchStation.Topic.Dataset : ResearchStation.Topic.Experiment;
                foreach (ResearchStation station in institute.Stations)
                    if (station.Subject == topic && station.Motion != null && station.EquipmentClip != null)
                        station.Motion.SampleAction(station.EquipmentClip, Mathf.Clamp01((t - .25f) / .55f));
            }

            if (t < .54f)
            {
                float approach = t / .54f;
                MoveVisitor(new Vector3(x - .55f, 0, 20.5f), new Vector3(x - .55f, 0, 24.3f), approach, local);
                Pose(new Vector3(x + .45f, 2.3f, 17.6f), new Vector3(x + .55f, 2.4f, 21.5f), target, approach);
            }
            else
            {
                VisitorVisible(false);
                float detail = (t - .54f) / .46f;
                Vector3 detailFrom = new(x + .5f, 2.4f, 22.4f);
                Vector3 detailTo = new(x + .7f, 2.15f, 25.8f);
                if (room == 3)
                {
                    detailFrom = new Vector3(x - 1.5f, 2.2f, 25.1f);
                    detailTo = new Vector3(x + 1.8f, 2.2f, 25.4f);
                    target = Vector3.Lerp(new Vector3(x - 3.3f, 1.6f, 29.1f), new Vector3(x + 3.25f, 1.9f, 29.0f), detail);
                }
                Pose(detailFrom, detailTo, target, detail);
            }
        }

        private void VisitorVisible(bool visible)
        {
            if (campusVisitor != null && campusVisitor.gameObject.activeSelf != visible)
                campusVisitor.gameObject.SetActive(visible);
        }

        private void MoveVisitor(Vector3 from, Vector3 to, float progress, float time)
        {
            if (campusVisitor == null) return;
            VisitorVisible(true);
            campusVisitor.transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, progress));
            campusVisitor.SampleAction("Walk", Mathf.Repeat(time * 1.4f, 1));
        }

        #if UNITY_EDITOR
        [Serializable]
        private sealed class WalkthroughChapter
        {
            public string title;
            public string caption;
            public float start;
            public float end;
        }

        [Serializable]
        private sealed class WalkthroughManifest
        {
            public WalkthroughChapter[] chapters;
        }

        private IEnumerator CaptureWalkthrough(float[] audio)
        {
            yield return null;
            const int width = 1280;
            const int height = 720;
            const int exportSampleRate = 48000;
            const int channels = 2;
            const int samplesPerFrame = exportSampleRate / WalkthroughCaptureRate;
            string pending = Path.Combine(captureFolder, "Walkthrough-in-progress.mp4");
            string complete = Path.Combine(captureFolder, "WalkthroughRaw.mp4");
            var manifest = new WalkthroughManifest { chapters = new WalkthroughChapter[filmTitles.Length] };
            for (int i = 0; i < filmTitles.Length; i++)
                manifest.chapters[i] = new WalkthroughChapter { title = filmTitles[i], caption = narration[i], start = chapterStart[i], end = chapterStart[i + 1] };
            File.WriteAllText(Path.Combine(captureFolder, "chapters.json"), JsonUtility.ToJson(manifest, true));

            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            target.Create();
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var buffer = new NativeArray<float>(samplesPerFrame * channels, Allocator.Persistent);
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
            filmCamera.enabled = false;
            filmCamera.aspect = (float)width / height;
            var videoTrack = new VideoTrackAttributes { width = width, height = height, frameRate = new MediaRational(WalkthroughCaptureRate), includeAlpha = false };
            var audioTrack = new AudioTrackAttributes { sampleRate = new MediaRational(exportSampleRate), channelCount = channels, language = "en" };
            Debug.Log($"Walkthrough capture started: {frameCount} frames, {width}x{height}, {WalkthroughCaptureRate} fps.");
            try
            {
                using var encoder = new MediaEncoder(pending, videoTrack, audioTrack);
                while (frame < frameCount)
                {
                    elapsed = frame / (float)WalkthroughCaptureRate;
                    while (chapter + 1 < filmTitles.Length && elapsed >= chapterStart[chapter + 1]) chapter++;
                    PresentWalkthroughShot();
                    RenderPipeline.SubmitRenderRequest(filmCamera, request);
                    RenderTexture previous = RenderTexture.active;
                    RenderTexture.active = target;
                    image.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
                    image.Apply(false, false);
                    RenderTexture.active = previous;
                    encoder.AddFrame(image);
                    int offset = frame * samplesPerFrame;
                    for (int i = 0; i < samplesPerFrame; i++)
                    {
                        double source = (offset + i) * (double)SampleRate / exportSampleRate;
                        int left = (int)source;
                        float sample = left + 1 < audio.Length ? Mathf.Lerp(audio[left], audio[left + 1], (float)(source - left)) : 0f;
                        buffer[i * channels] = buffer[i * channels + 1] = sample;
                    }
                    encoder.AddSamples(buffer);
                    frame++;
                    if (frame % 240 == 0) Debug.Log($"Walkthrough capture: {frame}/{frameCount} frames.");
                    if (frame % 6 == 0) yield return null;
                }
            }
            finally
            {
                buffer.Dispose();
                target.Release();
                Destroy(target);
                Destroy(image);
            }
            File.Move(pending, complete);
            Debug.Log($"ResearchTrace walkthrough raw export completed: {complete}");
            UnityEditor.EditorApplication.isPlaying = false;
        }
        #endif
    }
}
