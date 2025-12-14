using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public static class ILDotween
    {
        public static TweenerCore<float, float, FloatOptions> To(
            Func<float> getter,
            Action<float> setter,
            float endValue,
            float duration)
        {
            return DOTween.To(new DOGetter<float>(getter), new DOSetter<float>(setter), endValue, duration);
        }

        public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> Shake(
            Func<Vector3> getter,
            Action<Vector3> setter,
            float duration,
            float strength = 3,
            int vibrato = 10,
            float randomness = 90,
            bool ignoreZAxis = true,
            bool fadeOut = true)
        {
            return DOTween.Shake(new DOGetter<Vector3>(getter), new DOSetter<Vector3>(setter), duration, strength, vibrato, randomness, ignoreZAxis, fadeOut);
        }

        public static TweenerCore<Vector3, Vector3, VectorOptions> To(
            Func<Vector3> getter,
            Action<Vector3> setter,
            Vector3 endValue,
            float duration)
        {
            return DOTween.To(new DOGetter<Vector3>(getter), new DOSetter<Vector3>(setter), endValue, duration);
        }

        public static TweenerCore<Vector2, Vector2, VectorOptions> To(
            Func<Vector2> getter,
            Action<Vector2> setter,
            Vector2 endValue,
            float duration)
        {
            return DOTween.To(new DOGetter<Vector2>(getter), new DOSetter<Vector2>(setter), endValue, duration);
        }

        public static void Set<T1, T2, T3>(this TweenerCore<T1, T2, T3> tc, Action action) where T3 : struct, IPlugOptions
        {
            tc.OnComplete(new TweenCallback(action));
        }

        public static TweenerCore<Color, Color, ColorOptions> To(
            Func<Color> getter,
            Action<Color> setter,
            Color endValue,
            float duration)
        {
            return DOTween.To(new DOGetter<Color>(getter), new DOSetter<Color>(setter), endValue, duration);
        }

        public static Tweener To(
            Func<int> getter,
            Action<int> setter,
            int endValue,
            float duration)
        {
            return DOTween.To(new DOGetter<int>(getter), new DOSetter<int>(setter), endValue, duration);
        }
    }
}
