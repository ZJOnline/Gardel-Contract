using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class PrivilegeController : UIControllerBase
    {
        [UIFieldInit("attachmentScrollView")]
        public UnityEngine.UI.ScrollRect attachmentScrollView_ScrollRect;
        [UIFieldInit("attachmentScrollView")]
        public SuperScrollView.LoopListView attachmentScrollView_LoopListView;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;
        [UIFieldInit("Viplevel")]
        public UnityEngine.UI.Text Viplevel_Text;
        [UIFieldInit("Viplevel")]
        public UnityEngine.UI.ContentSizeFitter Viplevel_ContentSizeFitter;
        [UIFieldInit("VipLevelgift")]
        public UnityEngine.UI.Text VipLevelgift_Text;
        [UIFieldInit("VipLevelgift")]
        public UnityEngine.UI.ContentSizeFitter VipLevelgift_ContentSizeFitter;
        [UIFieldInit("receiveText")]
        public GameClass.UI.LocalizationText receiveText;
        [UIFieldInit("LeftBtn")]
        public UnityEngine.UI.Image LeftBtn_Image;
        [UIFieldInit("LeftBtn")]
        public ButtonEx LeftBtn_ButtonEx;
        [UIFieldInit("RightBtn")]
        public UnityEngine.UI.Image RightBtn_Image;
        [UIFieldInit("RightBtn")]
        public Coffee.UIExtensions.UIFlip RightBtn_UIFlip;
        [UIFieldInit("RightBtn")]
        public ButtonEx RightBtn_ButtonEx;
        [UIFieldInit("receive")]
        public UnityEngine.UI.Image receive_Image;
        [UIFieldInit("receive")]
        public ButtonEx receive_ButtonEx;
        [UIFieldInit("ConsumeBarWithOriPrice")]
        public ETHotfix.ConsumeBarWithOriPrice ConsumeBarWithOriPrice_ConsumeBarWithOriPrice;
        [UIFieldInit("Btn_VipShop")]
        public CImage Btn_VipShop_Image;
        [UIFieldInit("Btn_VipShop")]
        public ButtonEx Btn_VipShop_ButtonEx;


        List<VIPConfig> vipConfig;
        private int CurVipId;
        private VIPConfig CurConfig;
        protected override void OnAwake()
        {

            vipConfig = GameDocument.Instance.PlayerManager.VipList;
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

            receive_ButtonEx.onClick.Add(() =>
            {
                if (CurConfig.id > GameDocument.Instance.PlayerManager.VipLevel)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[6166]);
                    return;
                }
                if (ResUtil.TryUseResNotShowTip(CurConfig.buylvlgiftprice[0]))
                {
                    GameDocument.Instance.PlayerManager.ClaimedVipGift(CurConfig.id);
                }
            });


            Btn_VipShop_ButtonEx.onClick.Add(()=> 
            {

                TargetManager.GoToView(TargetView.VipShop);

            });
        }
        public void Init(VIPConfig Config)
        {
            CurConfig = Config;

            if (GameDocument.Instance.PlayerManager.VipLevel == 0)
            {
                RightBtn_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                RightBtn_ButtonEx.gameObject.SetActive(CurVipId + 1 < vipConfig.Count && CurConfig.id - GameDocument.Instance.PlayerManager.VipLevel < 1);
            }
            //RightBtn_ButtonEx.gameObject.SetActive(CurVipId + 1 < vipConfig.Count&& CurConfig.id-GameDocument.Instance.PlayerManager.VipLevel<=1);
            LeftBtn_ButtonEx.gameObject.SetActive(CurVipId > 1);
            VipLevelgift_Text.text = Config.id.ToString();//GameDocument.Instance.StrLib[Config.name];
            Viplevel_Text.text = Config.id.ToString();
            ScrollView_LoopListView.UpdateList<int, VipViewItem>(this, Config.desc);
            List<RewardView> rewards = CommonTools.GetRewardView(Config.lvgiftbag);
            attachmentScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rewards);
            attachmentScrollView_LoopListView.MovePanelToItemIndex(0, 0);

            receive_ButtonEx.interactable = !GameDocument.Instance.PlayerManager.VipGift.Contains(Config.id);
            if (!GameDocument.Instance.PlayerManager.VipGift.Contains(Config.id))
            {
                receiveText.text = GameDocument.Instance.StrLib[2100]; //¹ºÂò 2100
               
            }
            else
            {

                receiveText.text = GameDocument.Instance.StrLib[1345]; // ÒÑ¹ºÂò 1345
            }

            ConsumeBarWithOriPrice_ConsumeBarWithOriPrice.SetData(Config.buylvlgiftprice[0], Config.buylvlgiftprice[1]);
        }
        protected override void OnShow()
        {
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
        }
        public void PlayerManager_OnClaimViplvGiftUpdate()
        {
            Init(CurConfig);
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnClaimViplvGiftUpdate -= PlayerManager_OnClaimViplvGiftUpdate;
        }

    }
}
