using HOxxConsole.Tweening;
using UnityEngine;

namespace HOxxConsole.Utility
{
    public static class AnimationClipUtility
    {
        public static void RunClip(AnimationClip clip, GameObject gameObject, float duration = Constants.ANIMATION_TIME)
        {
            clip.legacy = true;
            var tween = Tween.CreateTween(0f, 1f, duration)
                .WithTimeKind(TimeKind.UnscaledTime);
            
            tween.BindWithState(gameObject, clip, (v, target, c) =>
            {
                c.SampleAnimation(target, v * clip.length);
            });
        }
        
        public static void RunClipReversed(AnimationClip clip, GameObject gameObject, float duration = Constants.ANIMATION_TIME)
        {
            clip.legacy = true;
            var tween = Tween.CreateTween(1f, 0f, duration)
                .WithTimeKind(TimeKind.UnscaledTime);
            
            tween.BindWithState(gameObject, clip, (v, target, c) =>
            {
                c.SampleAnimation(target, v * clip.length);
            });
        }
    }
}