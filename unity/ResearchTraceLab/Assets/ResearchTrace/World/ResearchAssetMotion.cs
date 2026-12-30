using System.Linq;
using UnityEngine;

namespace ResearchTrace.Foundation
{
    internal sealed class ResearchAssetMotion : MonoBehaviour
    {
        private Animation animationPlayer;
        private string idleName;
        private string visitorClip;
        private float reachEndsAt;

        internal static ResearchAssetMotion Place(Transform parent, string asset, Vector3 position,
            float rotation, string idle)
        {
            var prefab = Resources.Load<GameObject>("ResearchAssets/" + asset);
            if (prefab == null) return null;
            GameObject instance = Instantiate(prefab, parent);
            instance.name = asset;
            instance.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0, rotation, 0));
            var motion = instance.AddComponent<ResearchAssetMotion>();
            motion.animationPlayer = instance.GetComponentInChildren<Animation>();
            motion.idleName = idle;
            if (idle == null && motion.animationPlayer != null)
            {
                motion.animationPlayer.playAutomatically = false;
                motion.animationPlayer.Stop();
            }
            return motion;
        }

        private void OnEnable()
        {
            visitorClip = null;
            reachEndsAt = 0;
            PlayIdle();
        }

        private void Start() => PlayIdle();

        private void PlayIdle()
        {
            AnimationState idle = FindClip(idleName);
            if (idle == null) return;
            idle.wrapMode = WrapMode.Loop;
            animationPlayer.Play(idle.name);
        }

        internal void Demonstrate()
        {
            PlayAction("Workstation", idleName);
        }

        internal float PlayAction(string name, string follow = null)
        {
            AnimationState action = FindClip(name);
            if (action == null) return 0;
            action.speed = 1;
            action.wrapMode = WrapMode.Once;
            visitorClip = null;
            animationPlayer.CrossFade(action.name, .10f, PlayMode.StopAll);
            AnimationState loop = FindClip(follow);
            if (loop != null)
            {
                loop.wrapMode = WrapMode.Loop;
                animationPlayer.CrossFadeQueued(loop.name, .13f);
            }
            return action.length;
        }

        internal void DemonstrateEquipment(string clip) => PlayAction(clip, idleName);

        internal void AnimateVisitor(float speed, float turn)
        {
            if (Time.time < reachEndsAt) return;
            string clip = speed > .1f ? "Walk" : Mathf.Abs(turn) > 8f ? "Turn" : "Idle";
            if (visitorClip == clip) return;
            AnimationState motion = FindClip(clip);
            if (motion == null) return;
            motion.wrapMode = WrapMode.Loop;
            if (clip == "Walk") motion.speed = 1.25f;
            animationPlayer.CrossFade(motion.name, .16f);
            visitorClip = clip;
        }

        internal void Reach()
        {
            AnimationState motion = FindClip("Reach");
            if (motion == null) return;
            motion.wrapMode = WrapMode.Once;
            animationPlayer.CrossFade(motion.name, .10f);
            reachEndsAt = Time.time + motion.length;
            visitorClip = "Reach";
        }

        internal void SampleWorkstation(float progress) => SampleAction("Workstation", progress);

        internal void SampleAction(string clip, float progress)
        {
            AnimationState action = FindClip(clip);
            if (action == null) return;
            if (!animationPlayer.IsPlaying(action.name)) animationPlayer.Play(action.name);
            action.wrapMode = WrapMode.ClampForever;
            action.speed = 0;
            action.normalizedTime = progress;
            animationPlayer.Sample();
        }

        private AnimationState FindClip(string name)
        {
            if (animationPlayer == null || string.IsNullOrEmpty(name)) return null;
            return animationPlayer.Cast<AnimationState>().FirstOrDefault(state =>
                state.name == name || state.name.EndsWith("|" + name, System.StringComparison.Ordinal));
        }
    }
}
