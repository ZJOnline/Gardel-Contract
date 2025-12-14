using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Linq;

namespace ETHotfix
{

    [UIViewModel("MainLineQuickHook", EnumUIType.Window)]
    public partial class MainLineQuickHook : UIViewModelBase
    {
        private GPCommon.Timer timer;

        private int freeTimes => GameDocument.Instance.PlayerManager.GetPrivilegeTimes(PrivilegedCardFunction.PcfFreeOnHook);
        private int exTimes => GameDocument.Instance.PlayerManager.GetPrivilegeTimes(PrivilegedCardFunction.PcfExOnHookTimes);
        private int quickonhooktimes
        {
            get
            {
                return GameDocument.Instance.PlayerManager.VipAddition.quickonhooktimes + exTimes + freeTimes;
            }
        }

        protected override void OnAwake()
        {
            Close.onClick.Add(() => { Hide(); });
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.MainLineManager.TodayOnHookTimeQuick < quickonhooktimes)
                {
                    GameDocument.Instance.MainLineManager.ClaimQuickOnHook();
                }
                else
                {
                    TargetManager.GoToView(TargetView.Vip);
                }
            });


            Btn_Yellow_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(Btn_Yellow_FunctionType.enumType);
            });
            Btn_Yellow_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(Btn_Yellow_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));

            Canel_ButtonEx.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.OnMainlineQuickHookTimesUpdateHandleUpdate += MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate;
            MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate();
        }

        private void MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate()
        {

            //var quickonhooktimes = GameDocument.Instance.PlayerManager.VipAddition.quickonhooktimes;
            //特权卡有增加免费次数，所以需要处理一下,免费是读取表里id=0的条
            int todaytimequick = GameDocument.Instance.MainLineManager.FreeQuickTimes < freeTimes ? 0 : (GameDocument.Instance.MainLineManager.TodayOnHookTimeQuick - freeTimes);
            var config = GameDocument.Instance.MainLineManager.GetConfigMainLineQuickHookByCount(todaytimequick + 1);
            if (config != null)
            {
                Tip.text = string.Format(GameDocument.Instance.StrLib[197], config.time);
                consumeBar_ConsumeBar.gameObject.SetActive(config.consumes.Count > 0);
                RestGo.gameObject.SetActive(false);
                ReciveText_LocalizationText.gameObject.SetActive(true);  //949免费    1确定
                ReciveText_LocalizationText.text = config.consumes.Count > 0 ? GameDocument.Instance.StrLib[1] : GameDocument.Instance.StrLib[949];
                if (config.consumes.Count > 0)
                {
                    var cost = new RewardView(config.consumes);
                    consumeBar_ConsumeBar.SetRewardView(cost);
                    RestGo.gameObject.SetActive(true);
                    //ReciveText_LocalizationText.gameObject.SetActive(false);
                    var timespace = CommonTools.NextRefreshTime - CommonTools.ServerTime;
                    timer.TryKill();
                    if (timespace.TotalSeconds > 0)
                    {
                        ShowTime();
                        timer = GPCommon.Timer.Repeat((float)timespace.TotalSeconds, 1f, ShowTime);
                    }
                }
                var Nodeconfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineHookCheckNode);
                RewardLoopList_LoopListView.gameObject.SetActive(Nodeconfig != null);
                RewardLoopList2_LoopListView.gameObject.SetActive(Nodeconfig != null);
                if (Nodeconfig != null)
                {
                    var refreashCount = config.time * 3600 / GameDocument.Instance.GameConfig.mainlineonhookrefreash;//小时*3600/多少秒刷新一次
                    var reward = CommonTools.GetRewardView(Nodeconfig.onhookresourceoutput);
                    var rewardRandom = CommonTools.GetRewardView(Nodeconfig.onhookrandompool);
                    var addition = CommonTools.GetRewardView(GameDocument.Instance.PlayerManager.VipAddition.onhookexaddtion);
                    foreach (var item in addition)
                    {
                        var info = reward.FirstOrDefault(s => s.Id == item.Id);
                        info.Num = (int)(info.Num * (1 + item.Num / 100.0f));
                    }
                    reward = reward.Where(s => s.Num > 0).ToList();
                    foreach (var item in reward)
                    {
                        item.Num = item.Num * refreashCount;
                    }
                    RewardLoopList_LoopListView.UpdateList<RewardView, CommItem>(this, reward);
                    RewardLoopList2_LoopListView.UpdateList<RewardView, CommItem>(this, rewardRandom);
                }
            }
            RemainingTimes_Text.text = (quickonhooktimes - GameDocument.Instance.MainLineManager.TodayOnHookTimeQuick).ToString();
            //Btn_Yellow_ButtonEx.interactable = GameDocument.Instance.MainLineManager.TodayOnHookTimeQuick < quickonhooktimes;
        }

        private void MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate(int times)
        {
            MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnMainlineQuickHookTimesUpdateHandleUpdate -= MainLineManager_OnMainlineQuickHookTimesUpdateHandleUpdate;
            timer.TryKill();
        }
        protected void ShowTime()
        {
            var timespace = CommonTools.NextRefreshTime - CommonTools.ServerTime;
            if (RestText != null)
            {
                RestText.text = $"{timespace.Hours:00}:{timespace.Minutes:00}:{timespace.Seconds:00}";
            }
        }
    }
}
