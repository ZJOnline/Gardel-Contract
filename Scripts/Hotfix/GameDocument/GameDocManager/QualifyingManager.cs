using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;
using static ETModel.ETTask;

namespace ETHotfix.GameManager
{
    public class QualifyingManager : GameDocManagerBase
    {
        public SC_ClaimMatchArenaInfo MatchArenaInfo;
        public event Action OnMatchArenaInfo;
        public event Action OnMatchArenaStart;
        public event Action OnMatchArenaCancel;
        public event Action<RecentPassed> OnMatchArenaLastBattleTeam;

        public SC_MatchArenaRefreshScore LastBattleScore;
        public SC_NormalMatchArenaBattleInfo BattleInfo { private set; get; }
        public bool IsMatchmarking = false;
        
        private DictionGetter<MatchArenaSeasonConfig> seasonConfig;
        // private DictionGetter<Hotfix_MatchArenaDanConfig> danConfigById;
        public List<MatchArenaDanConfig> DanConfigs;
        protected override void OnInit()
        {
            base.OnInit();
            seasonConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MatchArenaSeasonConfig>()["id"];
            DanConfigs = GameDocument.Instance.ExcelLoader.GetExcelData<MatchArenaDanConfig>().ToList();
        }

        #region 通信消息

        public void ReqMatchArenaInfo()
        {
            CS_ClaimMatchArenaInfo request = new CS_ClaimMatchArenaInfo();
            MessageSendHelper.CsClaimmatcharenainfo(request);
            GameDoc.MatchArenaLTManager.ReqMatchArenaTaskMiss();
        }

        [MessageHandler(MessageId.SC_ClaimMatchArenaInfo)]
        private void OnClaimMatchArenaInfo(SC_ClaimMatchArenaInfo response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            // if (MatchArenaInfo != null && MatchArenaInfo.GainMedalCount < response.GainMedalCount)
            // {
            //     OldMedal = MatchArenaInfo.GainMedalCount;
            // }
            MatchArenaInfo = response;
            OnMatchArenaInfo?.Invoke();
        }
        public void ReqMatchArenaStart()
        {
            IsMatchmarking = false;
            CS_MathArenaStartMatch request = new CS_MathArenaStartMatch();
            MessageSendHelper.CsMatharenastartmatch(request);
        }

        [MessageHandler(MessageId.SC_MathArenaStartMatch)]
        private void OnMathArenaStartMatch(SC_MathArenaStartMatch response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }

            IsMatchmarking = true;
            OnMatchArenaStart?.Invoke();
        }
        
        public void ReqMatchArenaCancel()
        {
            IsMatchmarking = false;
            CS_MatchArenaCancelMatch request = new CS_MatchArenaCancelMatch();
            MessageSendHelper.Send(request);
        }

        [MessageHandler(MessageId.SC_MatchArenaCancelMatch)]
        private void OnResponseMatchArenaCancel(SC_MatchArenaCancelMatch response)
        {
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }           
            OnMatchArenaCancel?.Invoke();            
        }

        public async void ReqMatchArenaLastBattleTeam(string playerId,Action<RecentPassed> successCallback)
        {
            CS_ClaimPlayerLastBattleTeam request = new CS_ClaimPlayerLastBattleTeam();
            request.PlayerIdx = playerId;
            var response = await MessageSendHelper.CsClaimplayerlastbattleteam(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }           
            successCallback?.Invoke(response.RecentPassed);
        }

        public async void GetAndReqRankingList(EnumRankingType eType,Action<SC_ClaimRanking> callback)
        {
            var request = new CS_ClaimRanking();
            request.RankingType = eType;
            var response = await MessageSendHelper.CsClaimranking(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            callback?.Invoke(response);
        }

        [MessageHandler(MessageId.SC_MatchArenaRefreshScore)]
        private void OnMatchArenaRefreshScore(SC_MatchArenaRefreshScore response)
        {
            LastBattleScore = response;
            IsMatchmarking = false;
        }

        public async ETTask<SC_NormalMatchArenaBattleInfo> ReqMatchArenaBattleInfo()
        {
            if (BattleInfo != null)
            {
                if (BattleInfo.ExpireTime - CommonTools.ServerTime.DateTimeToTimestamp() > 0)
                {
                    return BattleInfo;
                }
            }
            CS_NormalMatchArenaBattleInfo request = new CS_NormalMatchArenaBattleInfo();
            var response = await MessageSendHelper.CsNormalmatcharenabattleinfo(request);
            BattleInfo = response;
            return BattleInfo;
        }

        #endregion

        /// <summary>
        /// 排位赛开启时间
        /// </summary>
        /// <returns></returns>
        public string GetOpenTime()
        {
            return GetOpenTimeDesc(LogicConfigManager.Instance.MatchArenaConfig.timescope);
        }

        private string GetOpenTimeDesc(List<List<int>> timeScopes)
        {
            string timeDesc = string.Empty;
            foreach (var timeRange in timeScopes)
            {
                timeDesc += GetTimeRangeStr(timeRange);
                timeDesc += " ";
            }

            return timeDesc;
        }
        public string GetOpenMatchTime()
        {
            
            return GetOpenTimeDesc(LogicConfigManager.Instance.MatchArenaConfig.matchtimescope);
        }

        public MatchTimeInfo GetCurrentMatchStatus()
        {
            MatchTimeInfo info = new MatchTimeInfo();

            DateTime nowTime = CommonTools.ServerTime;
            var matchTimeScopes = LogicConfigManager.Instance.MatchArenaConfig.matchtimescope;
            var endTimeMins = IsInHandTime(nowTime, matchTimeScopes); 
            if (endTimeMins > 0)
            {
                info.Status = MatchTimeStatus.MatchGame;
            }
            else
            {
                var qualifyTimeScopes = LogicConfigManager.Instance.MatchArenaConfig.timescope;
                endTimeMins = IsInHandTime(nowTime, qualifyTimeScopes); 
                if (endTimeMins > 0)
                {
                    info.Status = MatchTimeStatus.Qualifying;
                }
            }

            if (endTimeMins > 0)
            {
                DateTime endTime = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, 0, 0,0);
                info.EndDateTime = endTime.AddMinutes(endTimeMins);
            }
            else
            {
                info.Status = MatchTimeStatus.None;
            }
            
            return info;
        }

        /// <summary>
        /// 当前是否进行中
        /// </summary>
        /// <param name="nowTime"></param>
        /// <param name="timeScopes"></param>
        /// <returns></returns>
        private int IsInHandTime(DateTime nowTime,List<List<int>> timeScopes)
        {
            var today = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day,0,0,0);
            foreach (var timeRange in timeScopes)
            {
                DateTime start = today.AddMinutes(timeRange[0]);
                DateTime end = today.AddMinutes(timeRange[1]);
                if (start <= nowTime && nowTime <= end)
                {
                    return timeRange[1];
                }
                // if (timeRange[0] <= curMinute && curMinute <= timeRange[1])
                // {
                //     return timeRange[1];
                // }
            }

            return -1;
        }
        
        public TimeSpan GetSeasonEndTime()
        {
            MatchArenaSeasonConfig config = seasonConfig[MatchArenaInfo.CurOpenSeasonId];

            // List<string> openTimes = new List<string>();
            // for (int i = 0; i < config.timescope.Count; i++)
            // {
            //     openTimes.Add(GetHourStr(config.timescope[i]));
            // }
            
            DateTime endTime = DateTime.Parse(config.endtime); 
            DateTime nowTime = CommonTools.ServerTime;
            return endTime - nowTime;
        }

        public string GetSeasonEndTimeStr()
        {
            return GetSeasonEndTime().ToStr(ShowTimeType.NotShowSeceond);
        }

        public List<int> GetWorldRankingRewards()
        {
            MatchArenaSeasonConfig config = seasonConfig[MatchArenaInfo.CurOpenSeasonId];
            return config.crossrankingrewards;
        }

        public string GetSeasonLimitRewardEffect()
        {
            MatchArenaSeasonConfig config = seasonConfig[MatchArenaInfo.CurOpenSeasonId];
            return config.limitrewardeffect;            
        }

        public string GetSeasonLimitRewardName()
        {
            MatchArenaSeasonConfig config = seasonConfig[MatchArenaInfo.CurOpenSeasonId];
            return config.limitrewardname;            
        }
        
        private string GetTimeRangeStr(List<int> mins)
        {
            DateTime now = CommonTools.ServerTimeByTimeZone;
            DateTime today = now.Date;
            DateTime start = today.AddMinutes(mins[0]);
            DateTime end = today.AddMinutes(mins[1]);

            return
                $"{start.Hour.ToString("00")}:{start.Minute.ToString("00")}-{end.Hour.ToString("00")}:{end.Minute.ToString("00")}";
        }

        private string GetTimeStr(TimeSpan timeSpan)
        {
            if (timeSpan.TotalMinutes <= 0)
            {
                return "00:00";
            }

            if (timeSpan.TotalHours > 0)
            {
                return ((int) timeSpan.TotalHours).ToString("00") + ":" + timeSpan.Minutes.ToString("00");
            }

            return "00:" + timeSpan.Minutes.ToString("00");
        }
        
        public override void Reset()
        {
            MatchArenaInfo = null;
            IsMatchmarking = false;
        }
    }
    
    public enum MatchTimeStatus
    {
        None = 0,
        MatchGame,
        Qualifying,
    }

    public class MatchTimeInfo
    {
        public MatchTimeStatus Status;
        public DateTime EndDateTime;
    }
}
