using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;

namespace ETHotfix
{
    public class ForeignInvasionEffectController : UIControllerBase
    {
        [UISerializable]
        public float delayTime;

        [UIFieldInit("Image")]
        public UnityEngine.UI.Image Image_Image;
        [UIFieldInit("Image")]
        public Coffee.UIExtensions.UIGradient Image_UIGradient;
        [UIFieldInit("Image")]
        public UnityEngine.CanvasGroup Image_CanvasGroup;

        private Tweener doAlpha;
        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {

        }

        public async void SetData(bool effect, MainView main)
        {
            main.effectCount++;
            gameObject.SetActive(true);
            if (effect)
            { 
                Image_CanvasGroup.alpha = 0;
                doAlpha?.Kill();
                doAlpha = ILDotween.To(() => Image_CanvasGroup.alpha, (value) => { Image_CanvasGroup.alpha = value; }, 1, 0.5f);
                doAlpha.SetDelay(delayTime);
                var awatitTime = delayTime + 0.5f;
                await awatitTime;
            }
            else
            {
                Image_CanvasGroup.alpha = 1;
            }
            main.effectCount--;
        }

        protected override void OnHide()
        {
            Image_CanvasGroup.alpha = 0;
        }
    }
}
