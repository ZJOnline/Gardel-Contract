using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;

namespace ETHotfix
{
    public class CommonTipItem : UIControllerBase, IUIUpdator
    {

        [UIFieldInit("tiptxt")]
        public GameClass.UI.LocalizationTextEx tiptxt;
        [UIFieldInit("tipremainTxt")]
        public UnityEngine.UI.Text tipremainTxt_Text;
        [UIFieldInit("tipremainTxt")]
        public UnityEngine.UI.ContentSizeFitter tipremainTxt_ContentSizeFitter;
        [UIFieldInit("Btn_Disaccept")]
        public CImage Btn_Disaccept_Image;
        [UIFieldInit("Btn_Disaccept")]
        public ButtonEx Btn_Disaccept_ButtonEx;
        [UIFieldInit("Btn_Accept")]
        public CImage Btn_Accept_Image;
        [UIFieldInit("Btn_Accept")]
        public ButtonEx Btn_Accept_ButtonEx;
        [UIFieldInit("Root")]
        public CImage Root_CImage;
        [UIFieldInit("Root")]
        public RectTransform Root;

        public CommonTipInfo dataContext;
        private int remainTime;
        protected override void OnAwake()
        {
            Btn_Accept_ButtonEx.onClick.Add(() =>
            {
                dataContext.IsHanded = true;
                Btn_Accept_ButtonEx.interactable = false;
                Btn_Disaccept_ButtonEx.interactable = false;
                tiptxt.text = GameDocument.Instance.StrLib[dataContext.OperatingAfterStringResId];
                dataContext.action?.Invoke(true);
            });
            Btn_Disaccept_ButtonEx.onClick.Add(() =>
            {
                dataContext.action?.Invoke(false);
                SetCloseAni();
            });
        }

        public void Setup(CommonTipInfo info)
        {
            dataContext = info;
            tiptxt.text = GameDocument.Instance.StrLib[info.OperatingBeforeStringResId];
            SetPopAni();
            UpdateRemainTimeUI();
        }

        private void UpdateRemainTimeUI()
        {
            if (dataContext == null) return;

            if (dataContext.IsTimeout)
            {
                SetCloseAni();
                return;
            }
            dataContext.UpdateTime();
            if ((int)dataContext.RemainHandleTime != remainTime)
            {
                remainTime = (int)dataContext.RemainHandleTime;
                tipremainTxt_Text.text = string.Format(GameDocument.Instance.StrLib[713], remainTime);
            }
        }

        bool isClosing;
        private async void SetCloseAni()
        {
            isClosing = true;

            var target = new Vector2(-Root.rect.width, 0);
            ILDotween.To(
                () => Root.anchoredPosition,
                (value) => Root.anchoredPosition = value,
                target,
                0.2f).SetEase(Ease.OutQuart);

            await 0.2f;
            Dispose();
        }

        public void OnUpdate()
        {
            if (isClosing) return;
            UpdateRemainTimeUI();

            //if (dataContext != null && dataContext.IsHanded)
            //    SetCloseAni();
        }


        private void SetPopAni()
        {
            Root.anchoredPosition = new Vector2(-Root.rect.width, 0);
            ILDotween.To(
                () => Root.anchoredPosition,
                (value) => Root.anchoredPosition = value,
                Vector2.zero,
                0.2f).SetEase(Ease.OutQuart);
        }
    }
}
