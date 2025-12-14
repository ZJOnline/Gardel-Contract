using Coffee.UIExtensions;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{

    public class TipsViewItem : UIControllerBase
    {
        [UIFieldInit("TipsText")]
        public Text Value;
        [UIFieldInit("TipsViewItem")]
        public UIDissolve effect;
        [UIFieldInit("TipsText")]
        public UIDissolve Txteffect;
        private TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> refreshAni;
        private Coroutine animation;
        public bool completeAnimation { get; set; }
        private List<Tweener> tweenAniList = new List<Tweener>();
        private Tweener moveAni;
        IEnumerator ShowAnimation(float duration)
        {
            foreach (var tween in tweenAniList) tween.Kill();
            tweenAniList.Clear();

            completeAnimation = false;
            tweenAniList.Add(ILDotween.To(() => effect.effectFactor, (x) => effect.effectFactor = x, 0f, effect.duration));
            tweenAniList.Add(ILDotween.To(() => Txteffect.effectFactor, (x) => Txteffect.effectFactor = x, 0f, Txteffect.duration));

            yield return new WaitForSeconds(effect.duration);

            yield return new WaitForSeconds(duration);

            tweenAniList.Add(ILDotween.To(() => effect.effectFactor, (x) => effect.effectFactor = x, 1f, effect.duration));
            tweenAniList.Add(ILDotween.To(() => Txteffect.effectFactor, (x) => Txteffect.effectFactor = x, 1f, Txteffect.duration));

            yield return new WaitForSeconds(effect.duration);
            completeAnimation = true;
        }

        public void moveAnima(float yOffset)
        {
            moveAni?.Kill(); moveAni = null;

            if (gameObject != null)
            {
                var temp = gameObject.transform.localPosition;
                temp.y = yOffset;
                moveAni = ILDotween.To(() => gameObject.transform.localPosition, (pos) => gameObject.transform.localPosition = pos, temp, 0.1f);
            }
        }

        public async ETTask InitParam(string _txt, float duration)
        {
            Value.text = _txt;
            effect.effectFactor = 1;
            Txteffect.effectFactor = 1;

            animation = StartCoroutine(ShowAnimation(duration));

            await Awaiters.Until(() => completeAnimation);
        }

        public void Refresh(float duration)
        {
            StopCoroutine(animation);

            if (refreshAni == null || !refreshAni.IsPlaying())
                refreshAni = ILDotween.Shake(
                    () => gameObject.transform.localPosition,
                    (pos) => gameObject.transform.localPosition = pos,
                    0.1f,
                    3, 30, 90
                    );
            animation = StartCoroutine(ShowAnimation(duration));
        }

        protected override void OnDispose()
        {
            foreach (var tween in tweenAniList) tween.Kill();
            tweenAniList.Clear();
            StopCoroutine(animation);
            moveAni?.Kill(); moveAni = null;
        }
    }

}
