using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistSealViewItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.ContentSizeFitter LocalText_ContentSizeFitter;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.Outline LocalText_Outline;
        [UIFieldInit("ItemBtn1")]
        public CImage ItemBtn1_Image;
        [UIFieldInit("icon")]
        public CImage icon;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;


        public Action<MistSealViewItem> action;

        public int Curdata;
        public void PoolSetData(int data)
        {
            Curdata = data;
            Toggle.isOn = false;
            ShowState();
        }
        public void SelectItem(int itemId)
        {
            var shouldSelect = Curdata == itemId;
            Toggle.isOn = shouldSelect;
            if (shouldSelect)
            {
                action?.Invoke(this);
            }
        }
        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(() =>
            {
                var lootPack = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack();
                if (lootPack != null && lootPack.GetItemCount(Curdata) > 0)
                {
                    action?.Invoke(this);
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000209]);
                }
            });
          
        }

        //protected override void OnShow()
        //{
        //    EventManager.Regist(HotfixEventId.MistLootPackChanged, ShowState);
        //    ShowState();
        //}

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
                    //Button_ButtonEx.interactable = lootPack.GetItemCount(Curdata) > 0;
                    //if (Button_ButtonEx.interactable)
                    //{
                    //    icon.Recovery();
                    //}
                    //else
                    //{
                    //    icon.SetUIGray();
                    //}
                    var ownNum = lootPack.GetItemCount(Curdata);
                    LocalText_LocalizationText.text = $"{1.TargetColorByCon(ownNum)}";
                }
            }
        }

        //protected override void OnHide()
        //{
        //    EventManager.UnRegist(HotfixEventId.MistLootPackChanged, ShowState);
        //}

    }
}
