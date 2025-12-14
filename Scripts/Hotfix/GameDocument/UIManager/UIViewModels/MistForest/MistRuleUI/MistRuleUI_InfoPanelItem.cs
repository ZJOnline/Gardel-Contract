using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using DG.Tweening;

namespace ETHotfix
{
    public class MistRuleUI_InfoPanelItem : UIControllerBase
    {
        [UIFieldInit("TitleText")]
        public Text TitleText;
        [UIFieldInit("CanvasGroup")]
        public CanvasGroup CanvasGroup;

        private Tweener m_doTweenInstance;

        public async void SetText(string text, Action onFade)
        {
            if (m_doTweenInstance != null)
            {
                m_doTweenInstance.Kill();
                m_doTweenInstance = null;
            }

            TitleText.text = text;

            await 10f;

            GameObject.Destroy(this.gameObject);

            if (gameObject != null)
                m_doTweenInstance = ILDotween.To(() => CanvasGroup.alpha, (value) => CanvasGroup.alpha = value, 0, 10f);


            onFade?.Invoke();
        }

        protected override void OnDispose()
        {
            if (m_doTweenInstance != null)
            {
                m_doTweenInstance.Kill();
                m_doTweenInstance = null;
            }
        }
    }
}
