using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass.UI;
using GPCommon;

namespace ETHotfix
{
    public class RewardTipController : UIControllerBase
    {
        [UIFieldInit("itemCountText")]
        public LocalizationText itemCountText;
        [UIFieldInit("itemIconImage")]
        public CImage itemIconImage;
        [UIFieldInit("itemNameText")]
        public LocalizationText itemNameText;
        [UIFieldInit("RewardTipController")]
        public RectTransform rectTransform;

        private enum Visible { All,Text}

        public void SetData(RewardView rewardView)
        {
            SetVisible(Visible.All);
            itemNameText.text = GameDocument.Instance.StrLib[rewardView.NameId];
            itemIconImage.SetSprite(rewardView.Icon);
            itemCountText.text = rewardView.Num.ToString();
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        public void SetData(String showText)
        {
            SetVisible(Visible.Text);
            itemNameText.text = showText;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        private void SetVisible(Visible visible)
        {
            switch (visible)
            {
                case Visible.All:
                    itemNameText.gameObject.SetActiveEx(true);
                    itemIconImage.gameObject.SetActiveEx(true);
                    itemCountText.gameObject.SetActiveEx(true);
                    break;
                case Visible.Text:
                    itemNameText.gameObject.SetActiveEx(true);
                    itemIconImage.gameObject.SetActiveEx(false);
                    itemCountText.gameObject.SetActiveEx(false);
                    break;
            }
        }
    }
}
