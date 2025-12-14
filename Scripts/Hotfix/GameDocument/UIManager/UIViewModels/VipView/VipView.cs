using ETHotfix;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ExcelModelBase;
using ETHotfix.GameManager;
using Excel;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("VipView", EnumUIType.Page)]
    public partial class VipView : UIViewModelBase
    {
        List<VIPConfig> vipConfig;
        private int CurVipId;
        private VIPConfig CurConfig;
        protected override void OnAwake()
        {
            PayBtn_ButtonEx.onClick.Add(() =>
            {
                //TargetManager.GoToView(TargetView.Recharge);
                GameDocument.Instance.UIManager.ShowUI<BuyVipExpView>();
            });
            vipConfig = GameDocument.Instance.PlayerManager.VipList;
            BackBtn_ButtonEx.onClick.Add(() => { Hide(); });
            LeftBtn_ButtonEx.onClick.Add(() =>
            {

                if (CurVipId > 1)
                {
                    CurVipId--;
                    Init(vipConfig[CurVipId]);
                };
            });
            RightBtn_ButtonEx.onClick.Add(() =>
            {

                if (CurVipId + 1 < vipConfig.Count)
                {
                    CurVipId++;
                    Init(vipConfig[CurVipId]);
                }
            });
            CurrencyBar1.SetType(MoneyType.Gold);
            CurrencyBar2.SetType(MoneyType.Diamond);
            receive_ButtonEx.onClick.Add(() => { GameDocument.Instance.PlayerManager.ClaimedVipGift(CurConfig.id); });
        }
        protected override void OnShow()
        {
           // GameDocument.Instance.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            GameDocument.Instance.PlayerManager.OnClaimViplvGiftUpdate += PlayerManager_OnClaimViplvGiftUpdate;
            var player = GameDocument.Instance.PlayerManager;
            if (player.VipLevel == 0)
            {
                CurVipId = ((player.VipLevel + 1) >= vipConfig.Count ? (vipConfig.Count - 1) : (player.VipLevel + 1));
            }
            else
            {
                CurVipId = player.VipLevel;
            }
            Init(vipConfig[CurVipId]);
           // PlayerManager_OnVipLevelUpdate();

        }
        protected override void OnHide()
        {
            //GameDocument.Instance.PlayerManager.OnVipLevelUpdate -= PlayerManager_OnVipLevelUpdate;
            GameDocument.Instance.PlayerManager.OnClaimViplvGiftUpdate -= PlayerManager_OnClaimViplvGiftUpdate;
        }


        public void PlayerManager_OnClaimViplvGiftUpdate()
        {
            Init(CurConfig);
        }
        public void Init(VIPConfig Config)
        {
            CurConfig = Config;
            RightBtn_ButtonEx.gameObject.SetActive(CurVipId + 1 < vipConfig.Count);
            LeftBtn_ButtonEx.gameObject.SetActive(CurVipId > 1);
            VipLevelgift_Text.text = Config.id.ToString();//GameDocument.Instance.StrLib[Config.name];
            Viplevel_Text.text = Config.id.ToString();
            ScrollView_LoopListView.UpdateList<int, VipViewItem>(this, Config.desc);
            List<RewardView> rewards = CommonTools.GetRewardView(Config.lvgiftbag);
            attachmentScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rewards);
            attachmentScrollView_LoopListView.MovePanelToItemIndex(0, 0);
            if (Config.id <= GameDocument.Instance.PlayerManager.VipLevel)
            {
                receive_ButtonEx.gameObject.SetActive(true);
                receive_ButtonEx.interactable = !GameDocument.Instance.PlayerManager.VipGift.Contains(Config.id);
                if (!GameDocument.Instance.PlayerManager.VipGift.Contains(Config.id))
                {
                    receiveText.text = GameDocument.Instance.StrLib[205]; //205领取
                }
                else
                {

                    receiveText.text = GameDocument.Instance.StrLib[2012]; //2012 已领取
                }
            }
            else
            {
                receive_ButtonEx.gameObject.SetActive(false);
            }
        }
    }
}
