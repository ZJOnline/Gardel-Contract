using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class RechargeGiftItem : UIControllerBase, ILoopListItem<NewBeeGiftInfo>
    {
        [UIFieldInit("Title")]
        public GameClass.UI.LocalizationImage Title;
        [UIFieldInit("Rewardgrid")]
        public ETHotfix.UIControlPool Rewardgrid_UIControlPool;
        [UIFieldInit("Rewardgrid")]
        public UnityEngine.UI.GridLayoutGroup Rewardgrid_GridLayoutGroup;
        [UIFieldInit("BtnFree")]
        public UnityEngine.UI.Image BtnFree_Image;
        [UIFieldInit("BtnFree")]
        public ButtonEx BtnFree_ButtonEx;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.Image consumeBar_Image;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("BtnBuy")]
        public UnityEngine.UI.Image BtnBuy_Image;
        [UIFieldInit("BtnBuy")]
        public ButtonEx BtnBuy_ButtonEx;
        [UIFieldInit("soldOut")]
        public UnityEngine.UI.Image soldOut;




        public Action<NewBeeGiftInfo, bool> Action;

        public NewBeeGiftInfo CurGiftInfo;
        protected override void OnAwake()
        {
            BtnBuy_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTip(CurGiftInfo.newBeeGiftCfg.consume))
                {
                    Action?.Invoke(CurGiftInfo, true);
                }
            });
            BtnFree_ButtonEx.onClick.Add(() =>
            {
                Action?.Invoke(CurGiftInfo, false);
            });
        }

        public void SetData(NewBeeGiftInfo data)
        {

            CurGiftInfo = data;
            if (data != null)
            {
                Title.SetSprite(data.newBeeGiftCfg.titleicon);
                var list = new List<RewardView>();
                foreach (var item in data.newBeeGiftCfg.reward)
                {
                    list.Add(new RewardView(item));
                }
                Rewardgrid_UIControlPool.UpdateList<RewardView, CommItem>(list);
                var cost = new RewardView(data.newBeeGiftCfg.consume);
                consumeBar_ConsumeBar.SetRewardView(cost);
                BtnFree_ButtonEx.gameObject.SetActive(cost.Num == 0);
                BtnBuy_ButtonEx.gameObject.SetActive(cost.Num > 0);
                soldOut.gameObject.SetActive(data.SoldOut);
            }
        }

        protected override void OnShow()
        {
        }
    }
}
