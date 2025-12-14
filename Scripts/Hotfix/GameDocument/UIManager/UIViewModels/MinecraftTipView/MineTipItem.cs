using DG.Tweening;
using ETHotfix.GameManager;
using GameClass;
using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MineTipItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("Root")]
        public RectTransform Root;
        [UIFieldInit("MineIcon")]
        public Image Icon;
        [UIFieldInit("border")]
        public Image mineBorder;
        [UIFieldInit("tipremainTxt")]
        public Text RemainText;
        [UIFieldInit("Btn_Accept")]
        public Button BtnAccept;
        [UIFieldInit("Btn_Disaccept")]
        public Button BtnDisaccept;

        private MineAttackTip dataContext;
        private int remainTime;

        protected override void OnAwake()
        {
            BtnAccept.onClick.Add(() =>
            {
                GameDocument.Instance.MinecraftManager.HandleAttackTip(dataContext, true);
            });
            BtnDisaccept.onClick.Add(() =>
            {
                GameDocument.Instance.MinecraftManager.HandleAttackTip(dataContext, false);
            });
        }

        public void Setup(MineAttackTip underAttackTarget)
        {
            dataContext = underAttackTarget;

            SetMineIcon();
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

            if ((int)dataContext.RemainHandleTime != remainTime)
            {
                remainTime = (int)dataContext.RemainHandleTime;
                RemainText.text = string.Format(GameDocument.Instance.StrLib[713], remainTime);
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

            if (dataContext != null && dataContext.IsHanded)
                SetCloseAni();
        }

        private void SetMineIcon()
        {
            if (dataContext == null) return;

            var imgRes = CommonTools.GetMineIcon(dataContext.AttackedMineQuality, dataContext.AttackedMineLevel);
            Icon.SetSprite(imgRes);
            mineBorder.SetSprite(MineObject.GetMineQualityBorder(dataContext.AttackedMineQuality));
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
