using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;
using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;

namespace ETHotfix
{
    public partial class NewbeeUI_Text : UIControllerBase
    {
        [UIFieldInit("Text")]
        public Text Text;
        [UIFieldInit("TextBg")]
        public RectTransform TextBg;
        [UIFieldInit("ClickRegion")]
        public Button ClickRegionBtn;
        [UIFieldInit("ClickRegion")]
        public Image Mask;
        [UIFieldInit("TextNodeCanvasGroup")]
        public CanvasGroup group;
        private List<Tweener> doTweenInstances = new List<Tweener>();

        private bool DisableAutoKill;
        private AudioSource audioSource;
        private Coroutine coroutine;
        public async ETTask SetText(string text, Vector2 offset, bool needClick, float maskAlpha, int audioId, bool disableAutoKill, float delayplaytime)
        {
            Text.text = text;
            TextBg.anchoredPosition = offset;
            Mask.color = new Color(Mask.color.r, Mask.color.g, Mask.color.b, maskAlpha);
            DisableAutoKill = disableAutoKill;
            doOpenAni();
            audioSource = null;
            if (needClick)
            {
                ClickRegionBtn.gameObject.SetActive(true);
                bool isClick = false;
                ClickRegionBtn.onClick.AddOnce(() => isClick = true);
                coroutine= StartCoroutine(PlaySound(audioId, delayplaytime));
                await new WaitUntil(() => isClick);
                if (!disableAutoKill && audioSource != null)
                {
                    audioSource.Stop();
                }
                Hide();
            }
            else
            {
                ClickRegionBtn.gameObject.SetActive(false);
            }
        }

        private IEnumerator PlaySound(int audioId, float delayplaytime)
        {
            if (audioId > 0)
            {
                yield return new WaitForSeconds(delayplaytime);
                audioSource = AudioManager.PlaySound(audioId);
            }
        }
        protected override void OnDispose()
        {
            foreach (var dotween in doTweenInstances)
            {
                dotween.Kill();
            }
            if (coroutine!=null)
            {
                StopCoroutine(coroutine);
            }
        }

        private void doOpenAni()
        {
            group.alpha = 0;
            Tweener temp = ILDotween.To(() => group.alpha, (value) => group.alpha = value, 1, 0.5f);
            doTweenInstances.Add(temp);

            var target = TextBg.anchoredPosition;
            TextBg.anchoredPosition -= new Vector2(0, 60);
            temp = ILDotween.To(() => TextBg.anchoredPosition, (value) => TextBg.anchoredPosition = value, target, 0.5f);
            doTweenInstances.Add(temp);

        }
    }
}
