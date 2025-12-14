using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Linq;

namespace ETHotfix
{
    public class ZeroBuyActivityControllItem : UIControllerBase
    {

        [UIFieldInit("RawImage")]
        public UnityEngine.UI.RawImage RawImage_RawImage;
        [UIFieldInit("RawImage")]
        public ButtonEx RawImage_ButtonEx;
        [UIFieldInit("Btn_Buy")]
        public UnityEngine.UI.Image Btn_Buy_Image;
        [UIFieldInit("Btn_Buy")]
        public ButtonEx Btn_Buy_ButtonEx;
        [UIFieldInit("ReceiveNode")]
        public UnityEngine.GameObject ReceiveNode;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Btn_Green_Effect")]
        public ButtonEx Btn_Green_Effect;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.Text RemainTimeCounter_Text;
        [UIFieldInit("RemainTimeCounter")]
        public ETHotfix.RemainTimeCounter RemainTimeCounter_RemainTimeCounter;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.Outline RemainTimeCounter_Outline;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.ContentSizeFitter RemainTimeCounter_ContentSizeFitter;
        [UIFieldInit("retValue")]
        public RollNumberText retValue_RollNumberText;
        [UIFieldInit("retValue")]
        public UnityEngine.UI.LayoutElement retValue_LayoutElement;
        [UIFieldInit("retIcon")]
        public UnityEngine.UI.Image retIcon_Image;
        [UIFieldInit("retIcon")]
        public UnityEngine.UI.LayoutElement retIcon_LayoutElement;
        [UISerializable]
        public int ConfigId;


        private int petConfigID;
        public ZeroCostPurchaseCfg zeroCostPurchaseCfg;

        private RewardView instantreward;
        protected override void OnAwake()
        {
            zeroCostPurchaseCfg = GameDocument.Instance.ZeroBuyManager.FindTimeLimtitGiftConfigById(ConfigId);

            Btn_Buy_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTip(zeroCostPurchaseCfg.consume))
                {
                    var rewarList = new System.Collections.Generic.List<RewardView>();
                    rewarList.Add(instantreward);
                    var consume = new RewardView(zeroCostPurchaseCfg.consume);
                    var tip1 = $"{ rewarList[0].Name}x{ rewarList[0].Num}".SetNameByQuality(rewarList[0].Quality);
                    var tips =$"{GameDocument.Instance.StrLib[4050]}{consume.Num}::{consume.Icon}::{GameDocument.Instance.StrLib[4039]}{tip1}";
                    RewardMessageBox.Invoke(GameDocument.Instance.StrLib[333], rewarList, MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, tips, (flag) =>
                         {
                             if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                             {
                                 GameDocument.Instance.ZeroBuyManager.BuyZeroInfo(zeroCostPurchaseCfg.id);
                             }
                         });
                }

            });

            Btn_Green_Effect.onClick.Add(() =>
            {
                GameDocument.Instance.ZeroBuyManager.ClaimZeroBuyCostReward(zeroCostPurchaseCfg.id);
            });

            RawImage_ButtonEx.onClick.Add(() =>
            {
                if (petConfigID != 0)
                {
                    GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petConfigID);
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ZeroBuyManager.OnZeroBuyInfoUpdata += ZeroBuyManager_OnZeroBuyInfoUpdata;
            ZeroBuyManager_OnZeroBuyInfoUpdata();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ZeroBuyManager.OnZeroBuyInfoUpdata -= ZeroBuyManager_OnZeroBuyInfoUpdata;
        }

        private void ZeroBuyManager_OnZeroBuyInfoUpdata()
        {
            if (zeroCostPurchaseCfg != null)
            {
                instantreward = new RewardView(zeroCostPurchaseCfg.instantreward);
                if (instantreward.Type == RewardTypeEnum.RtePetFragment)
                {
                    var petConfig = GameDocument.Instance.PetViewManager.FindPetInfoByDebrisIdx(instantreward.Id);
                    if (petConfig != null)
                    {
                        petConfigID = petConfig.petid;
                        RawImage_RawImage.ShowUIModel(petConfig.petid);
                    }
                }

                if (GameDocument.Instance.ZeroBuyManager.ZeroBuyInfoDic.ContainsKey(zeroCostPurchaseCfg.id))
                {
                    ReceiveNode.SetActive(true);
                    Btn_Buy_ButtonEx.gameObject.SetActive(false);
                    var info = GameDocument.Instance.ZeroBuyManager.ZeroBuyInfoDic[zeroCostPurchaseCfg.id];
                    CommItem_CommItem.gameObject.SetActive(info.claimStatusEnum == ActivityClaimStatusEnum.AcsClaiming);
                    RemainTimeCounter_RemainTimeCounter.gameObject.transform.parent.gameObject.SetActive(info.claimStatusEnum == ActivityClaimStatusEnum.AcsClaiming && info.timeSpan.TotalSeconds > 0);
                    Btn_Green_Effect.gameObject.SetActive(info.claimStatusEnum == ActivityClaimStatusEnum.AcsClaiming && info.timeSpan.TotalSeconds <= 0);
                    if (info.timeSpan.TotalSeconds > 0)
                    {
                        RemainTimeCounter_RemainTimeCounter.StartCount(info.timeSpan);
                    }
                    CommItem_CommItem.OpenEffectByActivity();
                    RewardView curRewardView = null;
                    if (info.ClaimIndex < zeroCostPurchaseCfg.delayreward.Count)
                    {
                        curRewardView = new RewardView(zeroCostPurchaseCfg.delayreward[info.ClaimIndex]);
                    }
                    else
                    {
                        curRewardView = new RewardView(zeroCostPurchaseCfg.delayreward[zeroCostPurchaseCfg.delayreward.Count - 1]);
                    }
                    CommItem_CommItem.SetData(curRewardView);

                    var sum = 0;
                    var curr = 0;
                    for (int i = 0; i < zeroCostPurchaseCfg.delayreward.Count; i++)
                    {
                        if (i < info.ClaimIndex)
                        {
                            curr += zeroCostPurchaseCfg.delayreward[i][2];
                        }
                        sum += zeroCostPurchaseCfg.delayreward[i][2];
                    }

                    retIcon_Image.SetSprite(curRewardView.Icon);
                    retValue_RollNumberText.text = $"{curr.ColorByCon(curr != sum)}/{sum}";
                    if (info.ClaimIndex >= zeroCostPurchaseCfg.delayreward.Count)
                    {
                        Btn_Buy_ButtonEx.gameObject.SetActive(false);
                        RemainTimeCounter_RemainTimeCounter.gameObject.SetActive(false);
                        Btn_Green_Effect.gameObject.SetActive(false);
                    }
                }
                else
                {
                    ReceiveNode.SetActive(false);
                    Btn_Buy_ButtonEx.gameObject.SetActive(true);
                    consumeBar_ConsumeBar.SetCfgInfo(zeroCostPurchaseCfg.consume);
                }
            }
        }
    }
}
