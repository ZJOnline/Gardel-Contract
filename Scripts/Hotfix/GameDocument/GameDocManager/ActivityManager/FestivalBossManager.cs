using ETHotfix.Proto;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public class FestivalBossManager : GameDocManagerBase, IStageAgent
    {
        public FestivalBossActivity Activity => GameDocument.Instance.ActivityManager.FestivalBossActivity;
        public long ID
        {
            get
            {
                if (IsOpen)
                {
                    return Activity.ID;
                }
                return 0;
            }
        }
        public static bool IsOpen
        {
            get
            {
                var activity = GameDocument.Instance.ActivityManager.FestivalBossActivity;
                return activity != null && GameDocument.Instance.FestivalBossManager.IsInit;
            }
        }
        public Action UpdateViewAction { get; set; }

        IList<int> IStageAgent.ClaimedProgress => Info.ClaimedTreasureIds;

        int IStageAgent.CurrentProgress => PresentTime;

        List<IStagePoint> IStageAgent.Points { get => points; }

        List<IStagePoint> points = new List<IStagePoint>();
        public bool IsInit = false;
        public SC_ClaimFestivalBossInfo Info;
        /// <summary>
        /// 拥有{0}魔灵挑战积分额外获得{1}%
        /// </summary>
        public string ExScoreRateTip
        {
            get
            {
                int petId = Info.PetCfgId;
                var cfg = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(petId);
                string petName = GameDocument.Instance.StrLib[cfg.petname];
                int rate = (int)(Info.ExScoreRate / PropertyUtil.PROPERTY_PERSENT_RATE);
                return string.Format(GameDocument.Instance.StrLib[5003001], petName, rate);
            }
        }

        public int PlayerScore { private set; get; }
        public int AlreadyChallengeTimes { private set; get; }
        public int PresentTime { private set; get; }
        public long LastDamage { private set; get; }
        ExcelModelBase.MultiKeyDictionary<HotfixExcel.Hotfix_FestivalBossCfg> Hotfix_FestivalBossCfg;
        protected override void OnInit()
        {
            Hotfix_FestivalBossCfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_FestivalBossCfg>();
        }
        public HotfixExcel.Hotfix_FestivalBossCfg GetFestivalBossCfg(int petId)
        {
            return Hotfix_FestivalBossCfg["petid"][petId];
        }
        public async ETTask RequestServerData()
        {
            var response = await MessageSendHelper.CsClaimfestivalbossinfo(new CS_ClaimFestivalBossInfo() { ActivityId = Activity.ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                Info = response;
                IsInit = true;
                points.Clear();
                foreach (var item in Info.Treasure)
                {
                    points.Add(new FestivalBossStagePoint(item));
                }
                PlayerScore = Info.CumuScore;
                AlreadyChallengeTimes = Info.AlreadyChallengeTimes;
                PresentTime = Info.PresentTime;
                LastDamage = Info.LastDamage;
                UpdateViewAction?.Invoke();
            }
            else
            {
                IsInit = false;
            }

        }
        /// <summary>
        /// 领取进度宝箱奖励
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        async ETTask<bool> IStageAgent.ReqClaimStageReward(int index)
        {
            if (!IsOpen)
                return false;
            var response = await MessageSendHelper.CsClaimfestivalbosstreasurereward(new CS_ClaimFestivalBossTreasureReward() { ActivityId = ID, ClaimId = index });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                Info.ClaimedTreasureIds.Add(index);
                UpdateViewAction?.Invoke();
                return true;
            }
            TipsView.ShowTipsView(response.RetCode.RetCode_);
            return false;
        }

        void IStageAgent.ShowAwardsAndUpdate(IStagePoint point)
        {
            CommGetView.Invoke(point.Rewards.ToList());
        }
        public async void ReqFestivalBossPresent(int presentTimes)
        {
            if (!IsOpen)
                return;
            if (!ResUtil.TryUseResNotShowTip((int)Info.PresentConsume.RewardType, Info.PresentConsume.Id, Info.PresentConsume.Count))
            {
                return;
            }
            var response = await MessageSendHelper.CsFestivalbosspresent(new CS_FestivalBossPresent() { ActivityId = ID, PresentTimes = presentTimes });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                UpdateViewAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_);
            }
        }
        [MessageHandler(MessageId.SC_FestivalBossInfoUpdate)]
        private void OnFestivalBossInfoUpdate(SC_FestivalBossInfoUpdate infoUpdate)
        {
            PlayerScore = infoUpdate.PlayerScore;
            AlreadyChallengeTimes = infoUpdate.AlreadyChallengeTimes;
            PresentTime = infoUpdate.PresentTime;
            LastDamage = infoUpdate.LastDamage;
            UpdateViewAction?.Invoke();
        }
        public async void ReqCsShareactivity()
        {
            var response = await MessageSendHelper.CsShareactivity(new CS_ShareActivity() { ActivityId = ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_);
            }
        }
        public override void Reset()
        {
            points.Clear();
            IsInit = false;
            Info = null;
            PlayerScore = 0;
            AlreadyChallengeTimes = 0;
            PresentTime = 0;
            LastDamage = 0;
        }
        public void RestToNewDay()
        {
            AlreadyChallengeTimes = 0;
            UpdateViewAction?.Invoke();
        }

    }
}
