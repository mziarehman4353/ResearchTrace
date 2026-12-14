using UnityEngine;

namespace ResearchTrace
{
    public sealed class SequencePreview : MonoBehaviour
    {
        public Animation sequence;
        private AnimationState shot;
        private StudyFixture study;
        private StudyPresentation presentation;

        private void Start()
        {
            study = StudyFixture.Load();
            presentation = StudyPresentation.Load(study);
            shot = sequence[sequence.clip.name];
        }

        private void OnGUI()
        {
            if (shot == null) return;
            string caption = shot.time < presentation.stations[1].time ? study.project.question
                : shot.time < presentation.stations[2].time ? "Dataset: " + string.Join(", ", study.dataset.observations)
                : shot.time < presentation.stations[3].time ? "Experiment: values greater than " + study.run.threshold
                : study.claim.text;
            GUILayout.BeginArea(new Rect(12f, 12f, Mathf.Min(Screen.width - 24f, 510f), 125f), GUI.skin.box);
            GUILayout.Label("ResearchTrace | Evidence in motion");
            GUILayout.Label(caption);
            if (GUILayout.Button("Replay", GUILayout.Height(36f)))
            {
                sequence.Stop();
                shot.time = 0f;
                sequence.Play();
            }
            GUILayout.EndArea();
        }
    }
}