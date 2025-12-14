using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class GetWayViewItem : UIControllerBase, ILoopListItem<GetWayMissionData>
    {
        [UIFieldInit("GoBtn")]
        public UnityEngine.UI.Image GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;
        [UIFieldInit("Desc1")]
        public UnityEngine.UI.Text Desc1;
        [UIFieldInit("Desc2")]
        public UnityEngine.UI.Text Desc2;
        [UIFieldInit("ReceiveBtn")]
        public UnityEngine.UI.Image ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("Receive")]
        public UnityEngine.UI.Image Receive;


        public Action<GetWayMissionData> action;
        private GetWayMissionData CurData;
        public void SetData(GetWayMissionData data)
        {
            CurData = data;
            if (data.missionType == MissionType.Mission)
            {
                var Numtips = string.Empty;
                if (data.missionSt.Progress == data.missionCfg.targetcount)
                {
                    Numtips = $"<color=#0cff25>({data.missionSt.Progress}/{data.missionCfg.targetcount})</color>";
                }
                else
                {
                    Numtips = $"<color=#ffffff>(<color=#e60202>{data.missionSt.Progress}</color>/{data.missionCfg.targetcount})</color>";
                }
                Desc1.text = string.Format(GameDocument.Instance.StrLib[data.missionCfg.missiondesc], Numtips);
                Desc2.gameObject.SetActive(false);
                ReceiveBtn_ButtonEx.gameObject.SetActive(data.missionSt.Status == Proto.MissionStatusEnum.MseFinished);
                GoBtn_ButtonEx.gameObject.SetActive(data.missionSt.Status == Proto.MissionStatusEnum.MseUnFinished && (TargetTypeEnum)data.missionCfg.missiontype != TargetTypeEnum.TteFinishedDailyMission);
                Receive.gameObject.SetActive(data.missionSt.Status == Proto.MissionStatusEnum.MseFinishedAndClaim);
                var tips = GameDocument.Instance.MissionManager.MissionTips((TargetTypeEnum)data.missionCfg.missiontype);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.gameObject.SetActive(string.Empty.Equals(tips));
                GoBtn_ButtonEx.interactable = string.Empty.Equals(tips);
                Icon.SetSprite(data.missionCfg.missionicon, true);
            }
            else
            {
                Icon.SetSprite(UISpriteLoader.InsufficientView._hqtj_chongzhi, true);
                if (data.missionType == MissionType.CustomRechargeMission)
                {
                    Desc1.gameObject.SetActive(true);
                    Desc2.gameObject.SetActive(data.rechargeinfo.CanClaimItemCount == 0);

                    if (data.rechargeinfo.CanClaimItemCount == 0)
                    {
                        Desc1.text = string.Format(GameDocument.Instance.StrLib[495], GameDocument.Instance.PetTurntableManager.Paramconfig.rechargerewardneedcoupon, GameDocument.Instance.PetTurntableManager.Paramconfig.eachrechargerewards);
                    }
                    else
                    {
                        Desc1.text = string.Format(GameDocument.Instance.StrLib[499], data.rechargeinfo.CanClaimItemCount);
                    }

                    var RemainingNum = GameDocument.Instance.PetTurntableManager.Paramconfig.rechargerewardneedcoupon - data.rechargeinfo.RemainAmount;
                    Desc2.text = string.Format(GameDocument.Instance.StrLib[496], RemainingNum);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(data.rechargeinfo.CanClaimItemCount > 0);
                    GoBtn_ButtonEx.gameObject.SetActive(data.rechargeinfo.CanClaimItemCount == 0);
                    Receive.gameObject.SetActive(false);
                    LockText.gameObject.SetActive(false);
                }
                else if (data.missionType == MissionType.CustomBuyMission)
                {
                    Desc1.gameObject.SetActive(true);
                    Desc2.gameObject.SetActive(true);
                    var cost = new RewardView(GameDocument.Instance.PetTurntableManager.Paramconfig.price);
                    Desc1.text = string.Format(GameDocument.Instance.StrLib[497], $"{cost.Num}{cost.Name}");
                    Desc2.text = string.Format(GameDocument.Instance.StrLib[498], GameDocument.Instance.PetTurntableManager.Paramconfig.buyupperlimit.MaxColorByConCom(data.BuyCount));
                    LockText.gameObject.SetActive(false);
                    GoBtnText.gameObject.SetActive(true);
                    GoBtn_ButtonEx.gameObject.SetActive(true);
                    GoBtn_ButtonEx.interactable = data.BuyCount != GameDocument.Instance.PetTurntableManager.Paramconfig.buyupperlimit;
                    ReceiveBtn_ButtonEx.gameObject.SetActive(false);
                    Receive.gameObject.SetActive(false);
                    Icon.SetSprite(UISpriteLoader.InsufficientView._hqtj_shangdian, true);
                }

            }

        }

        protected override void OnAwake()
        {
            GoBtn_ButtonEx.onClick.Add(() =>
            {
                if (CurData.missionType == MissionType.Mission)
                {
                    GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)CurData.missionCfg.missiontype, () =>
                    {
                        var view = GameDocument.Instance.UIManager.GetUIViewModel<GetWayView>();
                        if (view != null)
                        {
                            view.Hide();
                        }
                    });
                }
                else if (CurData.missionType == MissionType.CustomRechargeMission)
                {
                    GameDocument.Instance.MissionManager.MissionGo(TargetTypeEnum.TeePlayerCumuRechargeCoupon, () =>
                    {
                        var view = GameDocument.Instance.UIManager.GetUIViewModel<GetWayView>();
                        if (view != null)
                        {
                            view.Hide();
                        }
                    });
                }
                else if (CurData.missionType == MissionType.CustomBuyMission)
                {
                    var res = GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem;
                    var itemId =res[1];
                    var itemCount = res[2];
                    buyShopingItem.InvokeNormal(RewardTypeEnum.RteItem, itemId, itemCount, CurData.MaxBuyCount - CurData.BuyCount, 100, -1, GameDocument.Instance.PetTurntableManager.Paramconfig.price, CurData.MaxBuyCount, (item) =>
                          {
                              GameDocument.Instance.PetTurntableManager.Buydemondescendsitem(item);
                          });

                }
            });

            ReceiveBtn_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke(CurData);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
