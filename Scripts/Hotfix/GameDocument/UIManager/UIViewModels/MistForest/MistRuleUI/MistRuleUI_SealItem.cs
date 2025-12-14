using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistRuleUI_SealItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.ContentSizeFitter LocalText_ContentSizeFitter;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.Outline LocalText_Outline;
        [UIFieldInit("ItemBtn1")]
        public CImage ItemBtn1_Image;
        [UIFieldInit("ItemBtn1")]
        public ButtonEx ItemBtn1_ButtonEx;
        [UIFieldInit("icon")]
        public CImage icon;

        public Action<int> action;

        private int Curdata;
        public void PoolSetData(int data)
        {
            Curdata = data;
            ShowState();
        }

        protected override void OnAwake()
        {
            ItemBtn1_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(Curdata);
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistLootPackChanged, ShowState);
            ShowState();
        }

        private void ShowState()
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][Curdata];
            if (conf != null)
            {
                var reward = new RewardView(conf.rewardtype, conf.rewardid, 0);
                LocalText_LocalizationText.text = reward.Name;
                icon.SetSprite(reward.Icon);
                var lootPack = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack();
                if (lootPack != null)
                {
                    ItemBtn1_ButtonEx.interactable = lootPack.GetItemCount(Curdata) > 0;
                    if (ItemBtn1_ButtonEx.interactable)
                    {
                        icon.Recovery();
                    }
                    else
                    {
                        icon.SetUIGray();
                    }
                }
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLootPackChanged, ShowState);
        }



    }
}
