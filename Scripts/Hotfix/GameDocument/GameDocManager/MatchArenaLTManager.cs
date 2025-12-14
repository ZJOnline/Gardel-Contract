/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/4 10:26:50
* 文件名：MatchArenaLTManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 擂台赛
    /// </summary>
    public class MatchArenaLTManager : GameDocManagerBase
    {
        Dictionary<int, List<MatchArenaLTOneInfo>> stageDataDic = new Dictionary<int, List<MatchArenaLTOneInfo>>();
        public Dictionary<int, List<MatchArenaLTOneInfo>> StageDataDic { get => stageDataDic; }
        private MultiKeyDictionary<BuffDisplayCfg> BuffDisplayCfg => GameDoc.ExcelLoader.GetExcelData<BuffDisplayCfg>();
        public Action<int> StageInfoUpData;
        public Action MissionUpData;
        private List<MatchMission> infoMissions = new List<MatchMission>();

        public MatchArenaLT MatchArenaLTConfig { get; private set; }
        public List<MatchMission> Missions { get => infoMissions; set => infoMissions = value; }

        protected override void OnInit()
        {
            MatchArenaLTConfig = GameDoc.ExcelLoader.GetExcelData<MatchArenaLT>()["id"][1];
        }
        public override void Reset()
        {
            infoMissions.Clear();
            StageDataDic.Clear();
        }

        public BuffDisplayCfg GetBuffDispById(int id)
        {
            var config = BuffDisplayCfg["Id"][id];
            return config;
        }


        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 1;
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        /// <summary>
        /// 请求擂台赛信息
        /// </summary>
        public async ETTask<Dictionary<int, List<MatchArenaLTOneInfo>>> ReqMatchArenaLTPanel()
        {
            if (stageDataDic.Count == 0 || Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response = await MessageSendHelper.CsMatcharenaltpanel(new CS_MatchArenaLTPanel());
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    InitLTData(response.StageData);
                    lastUpdateTime = Time.time;
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
            return stageDataDic;
        }

        private void InitLTData(RepeatedField<MatchArenaLTOneInfo> StageData)
        {
            stageDataDic.Clear();
            foreach (var item in StageData)
            {
                if (!stageDataDic.ContainsKey(item.StageId))
                {
                    stageDataDic[item.StageId] = new List<MatchArenaLTOneInfo>();
                }
                stageDataDic[item.StageId].Add(item);
            }
        }

        public void ReqMatchArenaLTStageInfo(int iStageId)
        {
            MessageSendHelper.Send(new CS_MatchArenaLTStageInfo() { StageId = iStageId });
        }

        public void SendMatchArenaLTOpr(int iOpr)
        {
            MessageSendHelper.Send(new CS_MatchArenaLTOpen() { Oper = iOpr });
        }
        /// <summary>
        /// 请求观看擂台赛
        /// </summary>
        /// <param name="leitaiId"></param>
        public async void ReqMatchArenaLTViewFight(int leitaiId)
        {
            var response = await MessageSendHelper.CsMatcharenaltviewfight(new CS_MatchArenaLTViewFight() { LeitaiId = leitaiId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async void ReqMatchArenaTaskMiss()
        {
            var response = await MessageSendHelper.CsMatcharenataskmission(new CS_MatchArenaTaskMission());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                infoMissions.Clear();
                foreach (var missionId in MatchArenaLTConfig.missionlist)
                {
                    var missionConf = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][missionId];
                    if (missionConf != null)
                    {
                        var mission = new MatchMission(missionConf);
                        infoMissions.Add(mission);
                        var state = response.Mission.FirstOrDefault(s => s.CfgId == missionId);
                        if (state != null)
                        {
                            mission.Updata(state.Status, state.Progress);
                        }
                    }
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void ReqMatchArenaMissionReward(int iMissionId)
        {
            var response = await MessageSendHelper.CsMatcharenataskmissionreward(new CS_MatchArenaTaskMissionReward() { Index = iMissionId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_RefMatchArenaTaskMission)]
        private void scRefMatchArenaTaskMission(SC_RefMatchArenaTaskMission respones)
        {
            foreach (var item in respones.Mission)
            {
                var misson = infoMissions.FirstOrDefault(s => s.MisisonId == item.CfgId);
                if (misson != null)
                {
                    misson.Updata(item.Status, item.Progress);
                }
            }
            MissionUpData?.Invoke();
        }
        /// <summary>
        /// 擂台下阵
        /// </summary>
        /// <param name="leitaiId"></param>
        public async void ReqMatchArenaLTQuit(int leitaiId)
        {
            var response = await MessageSendHelper.CsMatcharenaltquit(new CS_MatchArenaLTQuit() { LeitaiId = leitaiId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 擂台数据展示
        /// </summary>
        /// <param name="leitaiId"></param>
        /// <param name="onfinsh"></param>
        public async void ReqMatchArenaLTGuessInfo(int leitaiId, System.Action<SC_MatchArenaLTGuessInfo> onfinsh)
        {
            var response = await MessageSendHelper.CsMatcharenaltguessinfo(new CS_MatchArenaLTGuessInfo() { LeitaiId = leitaiId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke(response);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ReqMatchArenaLTGuess(int leitaiId, int isWin, Action action = null)
        {
            var response = await MessageSendHelper.CsMatcharenaltguess(new CS_MatchArenaLTGuess() { LeitaiId = leitaiId, IsWin = isWin });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void ReqMatchArenaLTAtt(int leitaiId)
        {
            var response = await MessageSendHelper.CsMatcharenaltatt(new CS_MatchArenaLTAtt() { LeitaiId = leitaiId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        [MessageHandler(MessageId.SC_MatchArenaLTStageInfo)]
        private void scMatchArenaLTStageInfo(SC_MatchArenaLTStageInfo respones)
        {
            if (stageDataDic.ContainsKey(respones.StageId))
            {
                stageDataDic[respones.StageId].Clear();
                stageDataDic[respones.StageId] = respones.StageData.ToList();
            }
            else if (respones.StageId == 0)
            {
                InitLTData(respones.StageData);
            }
            StageInfoUpData?.Invoke(respones.StageId);
            lastUpdateTime = Time.time;
        }
        /// <summary>
        /// 获得连胜描述（即buff描述）
        /// </summary>
        /// <param name="defWinNum"></param>
        /// <returns></returns>
        public string GetDefWinDesc(int defWinNum)
        {
            var buffCount = MatchArenaLTConfig.winbuff.Count;
            var buffid = MatchArenaLTConfig.winbuff[defWinNum >= buffCount ? buffCount - 1 : defWinNum];
            var buffConfig = GetBuffDispById(buffid);
            return buffConfig != null ? GameDoc.StrLib[buffConfig.desc] : string.Empty;
        }
    }

    public class MatchMission : InfoMission
    {
        public TargetTypeEnum MissionTargetType { get; private set; }
        public MatchMission(Mission missionConf) : base(missionConf)
        {
            MissionTargetType = (TargetTypeEnum)missionConf.missiontype;
        }
    }
}