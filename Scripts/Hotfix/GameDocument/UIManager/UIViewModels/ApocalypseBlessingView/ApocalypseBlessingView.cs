using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using GPCommon;
using DG.Tweening;

namespace ETHotfix
{
    [UIViewModel("ApocalypseBlessingView", EnumUIType.Window)]
    public partial class ApocalypseBlessingView : UIViewModelBase
    {
        private Tweener doAlpha;
        private GPCommon.Timer timer;
        private Tweener doAlpha2;
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(() => Hide());
        }

        protected override void OnShow()
        {

            timer.TryKill();
            GameDocument.Instance.ApocalypseBlessingManager.OnMissionDataUpdated += ApocalypseBlessingManager_OnMissionDataUpdated;
            GameDocument.Instance.ActivityManager.NormalActivityUpdate += ActivityManager_GeneralActivityUpdate;
            var flag = GameDocument.Instance.RedNoticeManager.NotLookLoopIds.Contains(GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.ID);
            ApocalypseBlessingManager_OnMissionDataUpdated(flag);
            GameDocument.Instance.ActivityManager.LookActivity(GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity);
        }

        private void ActivityManager_GeneralActivityUpdate(Activity obj)
        {
            if (obj is ApocalypseBlessingActivity apocalypseBlessingActivity)
            {
                ApocalypseBlessingManager_OnMissionDataUpdated();
            }
        }

        protected override void OnWillShow()
        {

        }

        private void ApocalypseBlessingManager_OnMissionDataUpdated()
        {
            ApocalypseBlessingManager_OnMissionDataUpdated(false);
        }

        private void ApocalypseBlessingManager_OnMissionDataUpdated(bool effect = false)
        {
            Value.text = GameDocument.Instance.ApocalypseBlessingManager.ApocalypseBlessingPoint.ToString();
            Time_LocalizationText.text = GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.GetActivityTimeDescribe().timeRange;
            //Info.text = GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.ActivityDetails;
            List<IActivityMission> rewardList = new List<IActivityMission>();
            List<IActivityMission> missonList = new List<IActivityMission>();
            foreach (var item in GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.MissionList)
            {
                if (item.MissionType == (int)TargetTypeEnum.TeeApocalypseBlessingCumuGainScore)
                {
                    rewardList.Add(item);
                }
                else
                {
                    missonList.Add(item);
                }
            }

            rewardList = rewardList.OrderByDescending(s =>
             {
                 switch (s.State)
                 {
                     case MissionStatusEnum.MseUnFinished:
                         return 2;
                     case MissionStatusEnum.MseFinished:
                         return 3;
                     case MissionStatusEnum.MseFinishedAndClaim:
                         return 1;
                 }
                 return 1;
             }).ToList();

            missonList = missonList.OrderByDescending(s =>
             {
                 var flag = 0;
                 switch (s.State)
                 {
                     case MissionStatusEnum.MseUnFinished:
                         flag = 2;
                         break;
                     case MissionStatusEnum.MseFinished:
                         flag = 3;
                         break;
                     default:
                         flag = 1;
                         break;
                 }
                 return flag * 1000 + s.MissionId;
             }).ToList();

            ShowEffectNode.gameObject.SetActive(effect);
            TaskNode_Image.gameObject.SetActive(!effect);
            if (effect && rewardList.Count > 0)
            {
                ShowEffectRewarGird_UIControlPool.UpdateList<RewardView, CommItem>(rewardList[rewardList.Count - 1].RewardList, (it) => { it.OpenEffectByActivity(); });
                doAlpha?.Kill();
                ShowEffectNode.gameObject.SetActive(true);
                // ShowEffect_CanvasGroup.alpha = 0;
                TaskNode_CanvasGroup.alpha = 0;
                // doAlpha = ILDotween.To(() => ShowEffect_CanvasGroup.alpha, (value) => { ShowEffect_CanvasGroup.alpha = value; }, 1, 0.5f);
                timer = GPCommon.Timer.DelayAction(3.0f, () =>
                {
                    doAlpha?.Kill();
                    doAlpha2?.Kill();

                    TaskNode_Image.gameObject.SetActive(true);
                    //doAlpha = ILDotween.To(() => ShowEffect_CanvasGroup.alpha, (value) =>
                    //{
                    //    ShowEffect_CanvasGroup.alpha = value;
                    //}, 0, 0.5f);
                    doAlpha2 = ILDotween.To(() => TaskNode_CanvasGroup.alpha, (value) =>
                    {
                        TaskNode_CanvasGroup.alpha = value;
                    }, 1, 0.5f);
                    doAlpha2.OnComplete(() =>
                    {
                        ShowEffectNode.gameObject.SetActive(false);
                    });
                });
            }

            RewardLoopListScrollView_LoopListView.UpdateList<IActivityMission, ApocalypseBlessingRewardItem>(this, rewardList, (item) =>
             {
                 item.receiveRewarClick = clickReceiv;
             });
            MissLoopListScrollView_LoopListView.UpdateList<IActivityMission, ApocalypseBlessingMissionItem>(this, missonList);
        }

        private void clickReceiv(ApocalypseBlessingRewardItem apocalypseBlessingRewardItem)
        {
            GameDocument.Instance.ApocalypseBlessingManager.ClaimActivityReward(apocalypseBlessingRewardItem.info.MissionId);
        }
        protected override void OnHide()
        {
            timer.TryKill();
            doAlpha?.Kill();
            doAlpha2?.Kill();
            GameDocument.Instance.ActivityManager.NormalActivityUpdate -= ActivityManager_GeneralActivityUpdate;
            GameDocument.Instance.ApocalypseBlessingManager.OnMissionDataUpdated -= ApocalypseBlessingManager_OnMissionDataUpdated;
        }

    }
}
