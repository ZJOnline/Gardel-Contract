using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using System.Linq;
using System;

namespace ETHotfix.GameManager
{
    public class StoneRiftManager : GameDocManagerBase, IUpdatableManager, IRevertableManager
    {
        /// <summary>
        /// 超载状态
        /// </summary>
        public enum OverLoadState
        {
            /// <summary>
            /// 未解锁
            /// </summary>
            UNLOCK,
            /// <summary>
            /// 可以超载
            /// </summary>
            CANOVERLOAD,
            /// <summary>
            /// 超载中
            /// </summary>
            OVERLOADING,
            /// <summary>
            /// 超载冷却中
            /// </summary>
            OVERLOADCD
        }
        #region Actions
        public Action action_ReConnect;
        public Action action_RefreshTimes;
        public Action action_Event;
        public Action action_OverLoad;
        public Action action_Message;
        public Action<StoneRiftSkillInfo> action_OneSkill;
        public Action action_UpdateMission;
        public Action<StoneRiftObjInfo> action_StoneVo;
        public Action<StoneRiftObjInfo> action_UpdatePet;
        public Action action_RoleInfo;
        #endregion

        #region 主界面相关数据
        public StoneRiftConfig StoneConfig { get; private set; }
        public VIPConfig VipConfig
        {
            get
            {
                return GameDocument.Instance.ExcelLoader.GetExcelData<VIPConfig>()["id"][GameDocument.Instance.PlayerManager.VipLevel];
            }
        }
        public bool CurSelfView { get; private set; }
        public WorldPlayerInfo WorldPlayerInfo { get; private set; }
        public SC_ClaimStoneRiftMain SRMainData { get; private set; }
        /// <summary>
        /// 自己矿区的信息
        /// </summary>
        public Dictionary<int, StoneRiftObjInfo> SelfStoneDic { get; private set; }
        /// <summary>
        /// 科技树数据
        /// </summary>
        public StoneRiftSkillTree SkillTree { get; private set; }

        private bool initMission = false;
        /// <summary>
        /// 矿区成就数据
        /// </summary>
        public Dictionary<int, DailyMissionInfo> MissionDic { get; private set; }
        #endregion

        #region 世界地图相关数据
        /// <summary>
        /// 使用的免费偷取次数
        /// </summary>
        public int StealTime_Free { get; private set; }
        /// <summary>
        /// 使用的花钱偷取次数
        /// </summary>
        public int StealTime_Buy { get; private set; }
        /// <summary>
        /// 已使用的免费刷新次数
        /// </summary>
        public int RefreshTime_Free { get; private set; }
        /// <summary>
        /// 已使用的花钱刷新次数
        /// </summary>
        public int RefreshTime_Buy { get; private set; }
        /// <summary>
        /// 地图信息中服务器记录的唯一ID
        /// </summary>
        public string UniqueId { get; private set; }
        /// <summary>
        /// 世界地图布局id(StoneRiftMap表id)
        /// </summary>
        public int WorldMapId { get; private set; }
        /// <summary>
        /// 世界地图矿区信息(和自己的矿区信息分开了的，只是封装到同一个类里方便接口的调用)
        /// </summary>
        public Dictionary<string, StoneRiftObjInfo> WorldMapDic { get; private set; }
        #endregion

        public StoneRiftManager()
        {

        }

        protected override void OnInit()
        {
            StoneConfig = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftConfig>()["id"][1];
            //初始化自己矿配置信息
            SelfStoneDic = new Dictionary<int, StoneRiftObjInfo>();
            var stonelist = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMine>().ToList();
            StoneRiftMine cfg_mine;
            for (int i = 0; i < stonelist.Count; i++)
            {
                cfg_mine = stonelist[i];
                SelfStoneDic[cfg_mine.id] = new StoneRiftObjInfo(cfg_mine, StoneRiftObjInfo.InfoType.ONESELF);
            }
            SkillTree = new StoneRiftSkillTree();
            WorldMapDic = new Dictionary<string, StoneRiftObjInfo>();
            MissionDic = new Dictionary<int, DailyMissionInfo>();
        }

        public override void Reset()
        {
            IsEnterStoneRift = false;
            IsEnterStoneRiftWrold = false;
            SRMainData = null;
            initMission = false;
            curpage = 0;
            totalpage = -1;
            msglist.Clear();
        }

        #region 发送
        /// <summary>
        /// 矿区详细数据
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimStoneRiftMain(bool sendAction)
        {
            //测试数据
            //SRMainData = new SC_ClaimStoneRiftMain();
            //SRMainData.Header = GameDocument.Instance.PlayerManager.AvatarId;
            //SRMainData.PlayerId = GameDocument.Instance.PlayerManager.PlayerId;
            //SRMainData.PlayerName = GameDocument.Instance.PlayerManager.PlayerName;
            //SRMainData.BorderId = GameDocument.Instance.PlayerManager.AvatarBorderId;
            //SRMainData.Level = 3;
            //SRMainData.Exp = 100;
            //SRMainData.StoneFactory = null;
            //SRMainData.Overload = null;
            //SRMainData.EventVo = null;
            //SRMainData.MapId = 1;
            //SRMainData.RetCode = new RetCode();
            //SRMainData.RetCode.RetCode_ = RetCodeEnum.RceSuccess;
            //SRMainData.PlayerScience = new IntMap()
            //{
            //    Keys = new Google.Protobuf.Collections.RepeatedField<int> { 1, 2 },
            //    Values = new Google.Protobuf.Collections.RepeatedField<int> { 1, 1 }
            //};
            //UpdateSelfSkillData(SRMainData.PlayerScience);
            //return true;

            CS_ClaimStoneRiftMain send = new CS_ClaimStoneRiftMain();
            var request = await MessageSendHelper.CsClaimstoneriftmain(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                SRMainData = request;
                //矿数据处理
                if (SRMainData.StoneFactory != null && SRMainData.StoneFactory.Count > 0)
                {
                    UpdateSelfStoneData(SRMainData.StoneFactory.ToList(), sendAction);
                }
                //科技树数据处理
                if (SRMainData.PlayerScience != null)
                {
                    UpdateSelfSkillData(SRMainData.PlayerScience, sendAction);
                }
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 查看矿详情
        /// </summary>
        public async ETTask<SC_ClaimStoneFactoryDetail> Send_CS_ClaimStoneFactoryDetail(int id)
        {
            CS_ClaimStoneFactoryDetail send = new CS_ClaimStoneFactoryDetail();
            send.Id = id;
            var request = await MessageSendHelper.CsClaimstonefactorydetail(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return request;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return null;
            }
        }

        /// <summary>
        /// 一键领取
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimAllStone()
        {
            CS_ClaimAllStone send = new CS_ClaimAllStone();
            var request = await MessageSendHelper.CsClaimallstone(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 获取一个矿坑资源
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimOneStone(int cfgId)
        {
            CS_ClaimOneStone send = new CS_ClaimOneStone();
            send.CfgId = cfgId;
            var request = await MessageSendHelper.CsClaimonestone(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 查看可领取的奖励
        /// </summary>
        public async ETTask<List<Reward>> Send_CS_QueryStoneRiftCanClaimReward(int factoryId)
        {
            CS_QueryStoneRiftCanClaimReward send = new CS_QueryStoneRiftCanClaimReward();
            send.FactoryId = factoryId;
            var request = await MessageSendHelper.CsQuerystoneriftcanclaimreward(send);
            if (request?.Reward != null)
            {
                return request.Reward.ToList();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 超载
        /// </summary>
        public async ETTask<bool> Send_CS_StoneRiftOverLoad()
        {
            CS_StoneRiftOverLoad send = new CS_StoneRiftOverLoad();
            var request = await MessageSendHelper.CsStoneriftoverload(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 驻守魔灵
        /// </summary>
        public async ETTask<bool> Send_CS_StoneRiftDefendPet(PetInfo petInfo, int factoryid)
        {
            CS_StoneRiftDefendPet send = new CS_StoneRiftDefendPet();
            send.PetId = petInfo.InsId;
            send.FactoryId = factoryid;
            var request = await MessageSendHelper.CsStoneriftdefendpet(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //如果成功了，客户端更改数据
                SelfStoneDic[factoryid].UpdateSelfPetInfo(petInfo);
                action_UpdatePet?.Invoke(SelfStoneDic[factoryid]);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 解锁矿场
        /// </summary>
        public async ETTask<bool> Send_CS_UnlockStoneFactory(int id)
        {
            CS_UnlockStoneFactory send = new CS_UnlockStoneFactory();
            send.Id = id;
            var request = await MessageSendHelper.CsUnlockstonefactory(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 触发石头峡谷事件
        /// </summary>
        public async ETTask<bool> Send_CS_TriggerStoneRiftEvent()
        {
            CS_TriggerStoneRiftEvent send = new CS_TriggerStoneRiftEvent();
            var request = await MessageSendHelper.CsTriggerstoneriftevent(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 拉取留言
        /// </summary>
        public async ETTask<SC_ClaimStoneRiftMsg> Send_CS_ClaimStoneRiftMsg(int page)
        {
            CS_ClaimStoneRiftMsg send = new CS_ClaimStoneRiftMsg();
            send.Page = page;
            var request = await MessageSendHelper.CsClaimstoneriftmsg(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return request;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return null;
            }
        }

        /// <summary>
        /// 获取世界地图
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimStoneRiftWorldMap()
        {
            CS_ClaimStoneRiftWorldMap send = new CS_ClaimStoneRiftWorldMap();
            var request = await MessageSendHelper.CsClaimstoneriftworldmap(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                UpdateWorldMapInfo(request.MapInfo);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 进入世界地图
        /// </summary>
        public async ETTask Send_CS_EnterStoneRiftWorldMap()
        {
            CS_EnterStoneRiftWorldMap send = new CS_EnterStoneRiftWorldMap();
            _ = await MessageSendHelper.CsEnterstoneriftworldmap(send);
        }

        /// <summary>
        /// 离开世界地图
        /// </summary>
        public async ETTask Send_CS_LeaveStoneRiftWorldMap()
        {
            CS_LeaveStoneRiftWorldMap send = new CS_LeaveStoneRiftWorldMap();
            _ = await MessageSendHelper.CsLeavestoneriftworldmap(send);
        }

        /// <summary>
        /// 刷新世界地图
        /// </summary>
        public async ETTask<bool> Send_CS_RefreshStoneRiftWorldMap()
        {
            CS_RefreshStoneRiftWorldMap send = new CS_RefreshStoneRiftWorldMap();
            var request = await MessageSendHelper.CsRefreshstoneriftworldmap(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                UpdateWorldMapInfo(request.MapInfo);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 偷取资源
        /// </summary>
        public async ETTask<bool> Send_CS_StealStoneResource(string playerIdx, int factoryId)
        {
            CS_StealStoneResource send = new CS_StealStoneResource();
            send.PlayerIdx = playerIdx;
            send.FactoryId = factoryId;
            var request = await MessageSendHelper.CsStealstoneresource(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 增加留言
        /// </summary>
        public async ETTask<bool> Send_CS_AddStoneRiftMsg(string playerIdx, string msg)
        {
            CS_AddStoneRiftMsg send = new CS_AddStoneRiftMsg();
            send.SendPlayerIdx = playerIdx;
            send.Msg = msg;
            var request = await MessageSendHelper.CsAddstoneriftmsg(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                WorldPlayerInfo.AddMsg(request.Msg);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 获取玩家成就
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimStoneAchievement()
        {
            if (initMission)
            {
                return true;
            }
            CS_ClaimStoneAchievement send = new CS_ClaimStoneAchievement();
            var request = await MessageSendHelper.CsClaimstoneachievement(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InitMissionData(request.Missions.ToList(), request.ClaimedIds.ToList());
                initMission = true;
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 领取成就id
        /// </summary>
        public async ETTask<bool> Send_CS_ClaimStoneRiftAchievementReward(int id)
        {
            CS_ClaimStoneRiftAchievementReward send = new CS_ClaimStoneRiftAchievementReward();
            send.AchievementId = id;
            var request = await MessageSendHelper.CsClaimstoneriftachievementreward(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 学习石头峡谷科技
        /// </summary>
        public async ETTask<bool> Send_CS_StudyStoneRiftScience(int id)
        {
            CS_StudyStoneRiftScience send = new CS_StudyStoneRiftScience();
            send.ScienceId = id;
            var request = await MessageSendHelper.CsStudystoneriftscience(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 购买世界地图刷新次数
        /// </summary>
        public async ETTask<bool> Send_CS_BuyWorldMapRefreshTime()
        {
            CS_BuyWorldMapRefreshTime send = new CS_BuyWorldMapRefreshTime();
            var request = await MessageSendHelper.CsBuyworldmaprefreshtime(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 购买世界地图偷取次数
        /// </summary>
        public async ETTask<bool> Send_CS_BuyStealTime()
        {
            CS_BuyStealTime send = new CS_BuyStealTime();
            var request = await MessageSendHelper.CsBuystealtime(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 矿升级
        /// </summary>
        public async ETTask<bool> Send_CS_UpStoneRiftLv(int id)
        {
            CS_UpStoneRiftLv send = new CS_UpStoneRiftLv();
            send.FactoryId = id;
            var request = await MessageSendHelper.CsUpstoneriftlv(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 催化
        /// </summary>
        public async ETTask<bool> Send_CS_RecoveryStoneFactory(int id)
        {
            CS_RecoveryStoneFactory send = new CS_RecoveryStoneFactory();
            send.FactoryId = id;
            var request = await MessageSendHelper.CsRecoverystonefactory(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        /// <summary>
        /// 世界地图玩家详情
        /// </summary>
        public async ETTask<SC_QueryWorldMapPlayerDetail> Send_CS_QueryWorldMapPlayerDetail(string idx)
        {
            CS_QueryWorldMapPlayerDetail send = new CS_QueryWorldMapPlayerDetail();
            send.PlayerIdx = idx;
            var request = await MessageSendHelper.CsQueryworldmapplayerdetail(send);
            if (request?.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return request;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return null;
            }
        }
        #endregion

        #region 接收
        /// <summary>
        /// 玩家等级和经验更新
        /// </summary>
        [MessageHandler(MessageId.SC_UpdateStoneRiftLv)]
        private void OnSC_UpdateStoneRiftLv(SC_UpdateStoneRiftLv request)
        {
            SRMainData.Level = request.Lv;
            SRMainData.Exp = request.Exp;
            action_RoleInfo?.Invoke();
        }

        /// <summary>
        /// 更新峡谷事件
        /// </summary>
        [MessageHandler(MessageId.SC_UpdateStoneRiftEvent)]
        private void OnSC_UpdateStoneRiftEvent(SC_UpdateStoneRiftEvent request)
        {
            SRMainData.EventVo = request.Update;
            action_Event?.Invoke();
        }

        /// <summary>
        /// 更新世界地图玩家
        /// </summary>
        [MessageHandler(MessageId.SC_UpdateStoneRiftWorldMapPlayer)]
        private void OnSC_UpdateStoneRiftWorldMapPlayer(SC_UpdateStoneRiftWorldMapPlayer request)
        {
            UpdateWorldOnePlayer(request.Player);
        }

        /// <summary>
        /// 超载信息更新
        /// </summary>
        [MessageHandler(MessageId.SC_UpdateOverLoad)]
        private void OnSC_UpdateOverLoad(SC_UpdateOverLoad request)
        {
            SRMainData.Overload = request.Overload;
            action_OverLoad?.Invoke();
        }

        /// <summary>
        /// 收到新留言
        /// </summary>
        [MessageHandler(MessageId.SC_ReceiveStoneRiftMsg)]
        private void OnSC_ReceiveStoneRiftMsg(SC_ReceiveStoneRiftMsg request)
        {
            msglist.Insert(0, request.Msg);
            action_Message?.Invoke();
        }

        /// <summary>
        /// 石头峡谷成就更新包
        /// </summary>
        [MessageHandler(MessageId.SC_StoneRiftAchievementUpdate)]
        private void OnSC_StoneRiftAchievementUpdate(SC_StoneRiftAchievementUpdate request)
        {
            UpdateMissionData(request.UpdateMissions.ToList(), request.ClaimedIds.ToList(), true);
        }

        /// <summary>
        /// 科技更新包
        /// </summary>
        [MessageHandler(MessageId.SC_StoneRiftScienceUpdate)]
        private void OnSC_StoneRiftScienceUpdate(SC_StoneRiftScienceUpdate request)
        {
            UpdateOneSkillData(request.ScienceId, request.ScienceLevel, true);
        }

        /// <summary>
        /// 矿信息更新
        /// </summary>
        [MessageHandler(MessageId.SC_StoneRiftFactoryUpdate)]
        private void OnSC_StoneRiftFactoryUpdate(SC_StoneRiftFactoryUpdate request)
        {
            for (int i = 0; i < request.StoneVo.Count; i++)
            {
                UpdateSelfOneStoneData(request.StoneVo[i], true);
            }
        }

        /// <summary>
        /// 世界地图自己的各种次数使用刷新
        /// </summary>
        [MessageHandler(MessageId.SC_RefreshWorldMapPlayerInfo)]
        private void OnSC_RefreshWorldMapPlayerInfo(SC_RefreshWorldMapPlayerInfo request)
        {
            StealTime_Free = request.UseStealTime;
            StealTime_Buy = request.BuyStealTime;
            RefreshTime_Free = request.UseRefreshTime;
            RefreshTime_Buy = request.BuyRefreshTime;
            action_RefreshTimes?.Invoke();
        }
        #endregion

        #region 数据处理
        /// <summary>
        /// 更新自己的所有矿信息
        /// </summary>
        private void UpdateSelfStoneData(List<StoneFactoryVo> datalist, bool sendAction)
        {
            //先还原所有的，再更新数据
            foreach (var item in SelfStoneDic)
            {
                item.Value.Reset();
            }
            StoneFactoryVo stonevo;
            for (int i = 0; i < datalist.Count; i++)
            {
                stonevo = datalist[i];
                UpdateSelfOneStoneData(stonevo, sendAction);
            }
        }

        private void UpdateSelfOneStoneData(StoneFactoryVo stonevo, bool sendAction)
        {
            if (SelfStoneDic.ContainsKey(stonevo.CfgId))
            {
                SelfStoneDic[stonevo.CfgId].SetData(stonevo);
                if (sendAction)
                {
                    action_StoneVo?.Invoke(SelfStoneDic[stonevo.CfgId]);
                }
            }
            else
            {
                Debug.LogError("StoneRiftMine配置不存在这个矿信息 id:" + stonevo.CfgId);
            }
        }

        /// <summary>
        /// 更新自己的科技数据
        /// </summary>
        private void UpdateSelfSkillData(IntMap mapdata, bool sendAction)
        {
            foreach (var item in SkillTree.SkillInfoDic)
            {
                item.Value.ReSet();
            }
            int key;
            int val;
            for (int i = 0; i < mapdata.Keys.Count; i++)
            {
                key = mapdata.Keys[i];
                val = mapdata.Values[i];
                UpdateOneSkillData(key, val, sendAction);
            }
        }

        private void UpdateOneSkillData(int id, int level, bool sendAction)
        {
            if (SkillTree.SkillInfoDic.ContainsKey(id))
            {
                var info = SkillTree.SkillInfoDic[id];
                info.SetData(level);
                if (sendAction)
                {
                    action_OneSkill?.Invoke(info);
                }
            }
            else
            {
                Debug.LogError("StoneRiftScience配置不存在这个矿信息 id:" + id);
            }
        }

        /// <summary>
        /// 更新世界地图信息
        /// </summary>
        private void UpdateWorldMapInfo(WorldMapInfo info)
        {
            StealTime_Free = info.UseStealTime;
            StealTime_Buy = info.BuyStealTime;
            RefreshTime_Free = info.UseFreeRefreshTime;
            RefreshTime_Buy = info.BuyRefreshTime;
            UniqueId = info.UniqueId;
            WorldMapId = info.MapId;
            UpdateWorldPlayer(info.Players.ToList());
        }

        /// <summary>
        /// 更新所有世界地图玩家信息
        /// </summary>
        private void UpdateWorldPlayer(List<StoneRiftWorldPlayer> players)
        {
            WorldMapDic.Clear();
            StoneRiftWorldPlayer player;
            for (int i = 0; i < players.Count; i++)
            {
                player = players[i];
                if (WorldMapDic.ContainsKey(player.PlayerIdx))
                {
                    Debug.LogError("有重复玩家？？？ :" + player.PlayerIdx);
                    continue;
                }
                UpdateWorldOnePlayer(players[i]);
            }
        }

        /// <summary>
        /// 世界地图单个玩家信息更新
        /// </summary>
        /// <param name="player"></param>
        private void UpdateWorldOnePlayer(StoneRiftWorldPlayer player)
        {
            WorldMapDic[player.PlayerIdx] = new StoneRiftObjInfo(player);
        }

        /// <summary>
        /// 初始化所有矿区成就数据
        /// </summary>
        private void InitMissionData(List<TargetMission> missions, List<int> claimedIds)
        {
            //初始化矿区成就信息
            if (MissionDic.Count == 0)
            {
                MissionDic = new Dictionary<int, DailyMissionInfo>();
                var missionlist = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftAchievement>().ToList();
                StoneRiftAchievement cfg_achievement;
                for (int i = 0; i < missionlist.Count; i++)
                {
                    cfg_achievement = missionlist[i];
                    var cfg_mission = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][cfg_achievement.missionid];
                    if (cfg_mission != null)
                    {
                        MissionDic[cfg_achievement.missionid] = new DailyMissionInfo(cfg_achievement, cfg_mission, null);
                    }
                }
            }
            else
            {
                foreach (var item in MissionDic)
                {
                    item.Value.RestInfo();
                }
            }
            UpdateMissionData(missions, claimedIds, false);
        }

        /// <summary>
        /// 更新所有矿区成就数据
        /// </summary>
        private void UpdateMissionData(List<TargetMission> missions, List<int> claimedIds, bool sendAction)
        {
            if (MissionDic.Count == 0)
            {
                return;
            }
            TargetMission mission;
            for (int i = 0; i < missions.Count; i++)
            {
                mission = missions[i];
                if (!MissionDic.ContainsKey(mission.CfgId))
                {
                    Debug.LogError("Mission配置数据中不存在这个id：" + mission.CfgId);
                    continue;
                }
                MissionDic[mission.CfgId].UpdateTargetMission(mission);
            }
            foreach (var item in MissionDic)
            {
                if (claimedIds.Contains(item.Value.MissionId))
                {
                    item.Value.Status = MissionStatusEnum.MseFinishedAndClaim;
                }
            }
            if (sendAction)
            {
                action_UpdateMission?.Invoke();
            }
        }
        #endregion

        #region 矿区进入和退出处理，涉及到一些资源的加载和释放
        private bool IsEnterStoneRift = false;
        public GameObject StoneTemp { get; private set; }
        private string abName;
        private int loadtimes = 0;

        public async void Enter()
        {
            var b = await Send_CS_ClaimStoneRiftMain(false);
            if (!b)
            {
                return;
            }
            CurSelfView = true;
            await SceneSwitcher.BeginSwitchUIOnly<StoneRiftView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                setProgress(1f);
                await Awaiters.NextFrame;
            });
            IsEnterStoneRift = true;
        }

        public void Quit()
        {
            IsEnterStoneRift = false;
        }

        /// <summary>
        /// 世界地图查看其他玩家界面也是使用StoneRiftView处理
        /// </summary>
        public async void EnterWorldPlayerView(string idx)
        {
            CurSelfView = false;
            var request = await Send_CS_QueryWorldMapPlayerDetail(idx);
            if (request != null)
            {
                WorldPlayerInfo = new WorldPlayerInfo(request);
                GameDoc.UIManager.ShowUI<StoneRiftView>();
            }
        }

        public void QuitWorldPlayerView()
        {
            CurSelfView = true;
            GameDoc.UIManager.ShowUI<StoneRiftWorldView>();
        }

        public void LoadStoneAsset()
        {
            if (loadtimes == 0)
            {
                var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(StoneRiftObject));
                abName = abInfo.UIControllerAssetBundleName;
                var prefabName = abInfo.UIControllerAssetName;
                GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
                StoneTemp = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            }
            ++loadtimes;
        }

        public void UnloadStoneAsset()
        {
            --loadtimes;
            if (loadtimes == 0)
            {
                StoneTemp = null;
                GameDocument.Instance.UIManager.ResourcesComponent.UnloadBundle(abName);
            }
        }
        #endregion

        #region 矿区世界地图进入和退出统一处理接口
        private bool IsEnterStoneRiftWrold = false;
        public async void EnterWorldMap()
        {
            var b = await Send_CS_ClaimStoneRiftWorldMap();
            if (b)
            {
                await Send_CS_EnterStoneRiftWorldMap();
                await SceneSwitcher.BeginSwitchUIOnly<StoneRiftWorldView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                setProgress(1f);
                await Awaiters.NextFrame;
            });
                //GameDoc.UIManager.ShowUI<StoneRiftWorldView>();
                IsEnterStoneRiftWrold = true;
            }
        }

        public async void QuitWorldMap()
        {
            await Send_CS_LeaveStoneRiftWorldMap();
            IsEnterStoneRiftWrold = false;
        }
        #endregion

        #region 留言板相关信息处理(当前留言信息全局缓存)
        public int curpage { get; private set; }
        private int totalpage = -1;
        private List<StoneRiftMsg> msglist = new List<StoneRiftMsg>();

        public async ETTask<List<StoneRiftMsg>> GetMsgList(int page, bool getnew = true)
        {
            if (!getnew)
            {
                return msglist;
            }
            if (totalpage == -1 || page < totalpage)
            {
                var request = await Send_CS_ClaimStoneRiftMsg(curpage);
                if (request != null)
                {
                    curpage = page + 1;
                    totalpage = request.TotalPage;
                    for (int i = 0; i < request.Msg.Count; i++)
                    {
                        msglist.Add(request.Msg[i]);
                    }
                }
                //测试数据
                //curpage = page + 1;
                //totalpage = 3;
                //for (int i = 0; i < 10; i++)
                //{
                //    msglist.Add(new StoneRiftMsg() { Time = CommonTools.ServerTime.AddMinutes(i * 10).Millisecond,
                //        Msg = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" + i, PlayerIdx = "0000", PlayerName = "test" });
                //}
            }
            return msglist;
        }
        #endregion

        #region 客户端的一些接口
        private StoneRiftLevel cfg_stonelv;
        /// <summary>
        /// 当前等级的配置
        /// </summary>
        public StoneRiftLevel Cfg_StoneLv
        {
            get
            {
                if (cfg_stonelv == null || cfg_stonelv.level != SRMainData.Level)
                {
                    cfg_stonelv = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftLevel>()["level"][SRMainData.Level];
                    if (cfg_stonelv == null)
                    {
                        Debug.LogError("StoneRiftLevel获取等级配置失败:" + SRMainData.Level);
                        cfg_stonelv = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftLevel>()["level"][1];
                    }
                }
                return cfg_stonelv;
            }
        }

        /// <summary>
        /// 获取矿的名字
        /// </summary>
        public string GetStoneName(int id, int level)
        {
            var config = GameDoc.ExcelLoader.GetExcelData<StoneRiftMine>()["id"][id];
            int index = level - 1;
            if (index < 0)
            {
                Debug.LogWarning("等级低于1级 " + id + "   " + level);
                index = 0;
            }
            else if (index > GameDocument.Instance.GameConfig.stone_levelname.Count - 1)
            {
                index = GameDocument.Instance.GameConfig.stone_levelname.Count - 1;
            }
            return GameDoc.StrLib[GameDocument.Instance.GameConfig.stone_levelname[index]] + GameDoc.StrLib[config.name];
        }

        /// <summary>
        /// 获取自己的矿的产出速度信息
        /// </summary>
        public List<RewardView> GetResInfo()
        {
            List<RewardView> list = new List<RewardView>();
            foreach (var item in SelfStoneDic)
            {
                if (item.Value.FactoryData == null)
                {
                    List<int> rv;
                    for (int i = 0; i < item.Value.config.output.Count; i++)
                    {
                        rv = item.Value.config.output[i];
                        var find = list.Find(s => { return s.Type == (RewardTypeEnum)rv[0] && s.Id == rv[1]; });
                        if (find == null)
                        {
                            list.Add(new RewardView(rv[0], rv[1], 0));
                        }
                        else
                        {
                            //默认就是0，不用处理
                            //find.Num += 0;
                        }
                    }
                }
                else
                {
                    List<Reward> rewards = item.Value.FactoryData.Reward.ToList();
                    Reward reward;
                    for (int i = 0; i < rewards.Count; i++)
                    {
                        reward = rewards[i];
                        var find = list.Find(s => { return s.Type == reward.RewardType && s.Id == reward.Id; });
                        if (find == null)
                        {
                            list.Add(new RewardView(reward));
                        }
                        else
                        {
                            find.Num += reward.Count;
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 当前超载状态
        /// </summary>
        public OverLoadState OLState
        {
            get
            {
                if (SRMainData.Overload == null)
                {
                    return OverLoadState.UNLOCK;
                }
                long servertime = CommonTools.ServerTime.DateTimeToTimestamp();
                if (SRMainData.Overload.StartTime == 0 && SRMainData.Overload.EndTime == 0 && SRMainData.Overload.NextCanUseTime == 0)
                {
                    return OverLoadState.UNLOCK;
                }
                else if (SRMainData.Overload.NextCanUseTime <= servertime)
                {
                    return OverLoadState.CANOVERLOAD;
                }
                else if (SRMainData.Overload.StartTime < servertime && SRMainData.Overload.EndTime > servertime)
                {
                    return OverLoadState.OVERLOADING;
                }
                else if (SRMainData.Overload.EndTime <= servertime && SRMainData.Overload.NextCanUseTime > servertime)
                {
                    return OverLoadState.OVERLOADCD;
                }
                else
                {
                    return OverLoadState.UNLOCK;
                }
            }
        }

        public string PetRityGain(PetInfo info)
        {
            StoneRiftPet config = GameDoc.ExcelLoader.GetExcelData<StoneRiftPet>()["pettype"][info.PetType];
            if (config != null)
            {
                List<int> vec;
                for (int i = 0; i < config.ritygain.Count; i++)
                {
                    vec = config.ritygain[i];
                    if (vec.Count < 2)
                    {
                        Debug.LogError("StoneRiftPet表中ritygain有配置长度小于2");
                        continue;
                    }
                    if (vec[0] == info.Rarity)
                    {
                        return string.Format("效率提升{0}", (vec[1] / 1000f).ToPercentStr());
                    }
                }
            }
            return "";
        }

        public string SkillUpDesc(int strid, List<List<string>> strlist, int level)
        {
            string str = "";
            int index = Mathf.Max(0, level - 1);
            if(strid == 0)
            {

            }
            else if (strlist.Count <= 0)
            {
                str = GameDoc.StrLib[strid];
            }
            else
            {
                string[] args = new string[strlist.Count];
                List<string> _list;
                for (int i = 0; i < strlist.Count; i++)
                {
                    _list = strlist[i];
                    if (_list.Count <= 0)
                    {
                        args[i] = "";
                    }
                    else if (index < _list.Count)
                    {
                        args[i] = _list[index];
                    }
                    else
                    {
                        args[i] = _list[0];
                    }
                }
                str = string.Format(GameDoc.StrLib[strid], args);
            }
            return str;
        }

        public string SliderSprite_Fill(float durable)
        {
            if (durable >= 0.9f)
            {
                return UISpriteLoader.StoneRift._kuangqu_jindu_huang;
            }
            else if (durable >= 0.7f)
            {
                return UISpriteLoader.StoneRift._kuangqu_jindu_lv;
            }
            else if (durable >= 0.4f)
            {
                return UISpriteLoader.StoneRift._kuangqu_jindu_cheng;
            }
            else if (durable >= 0.2f)
            {
                return UISpriteLoader.UIBase._common_jindu_hong;
            }
            else
            {
                //耐久低于20%了,按照20%处理了;
                return UISpriteLoader.UIBase._common_jindu_hong;
            }
        }

        public string SliderSprite_Handle(float durable)
        {
            if (durable >= 0.9f)
            {
                return UISpriteLoader.StoneRift._kuangqu_gaoguang_huang;
            }
            else if (durable >= 0.7f)
            {
                return UISpriteLoader.StoneRift._kuangqu_gaoguang_lv;
            }
            else if (durable >= 0.4f)
            {
                return UISpriteLoader.StoneRift._kuangqu_gaoguang_cheng;
            }
            else if (durable >= 0.2f)
            {
                return UISpriteLoader.UIBase._common_jindu_hong_gaoguang;
            }
            else
            {
                //耐久低于20%了,按照20%处理了;
                return UISpriteLoader.UIBase._common_jindu_hong_gaoguang;
            }
        }
        #endregion

        public void OnUpdate()
        {
            if (SRMainData != null && SRMainData.NextRefreshTime <= CommonTools.CurrentTimestamp)
            {
                RequestStoneRiftMainData();
            }
        }

        private void RequestStoneRiftMainData()
        {
            Send_CS_ClaimStoneRiftMain(true).Coroutine();
        }

        public async void RevertManager()
        {
            //断线重连需要重新MainData、留言信息、和成就信息
            curpage = 0;
            totalpage = -1;
            msglist.Clear();
            initMission = false;
            if (IsEnterStoneRift)
            {
                await Send_CS_ClaimStoneRiftMain(true);
                await GetMsgList(curpage);
                await Send_CS_ClaimStoneAchievement();
                if (IsEnterStoneRiftWrold)
                {
                    EnterWorldMap();
                }
                action_ReConnect?.Invoke();
            }
        }
    }

    #region 科技树客户端结构
    public class StoneRiftSkillTree
    {
        public Dictionary<int, StoneRiftSkillInfo> SkillInfoDic { get; private set; }

        public StoneRiftSkillTree()
        {
            //初始化科技树技能
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftScience>().ToList();
            SkillInfoDic = new Dictionary<int, StoneRiftSkillInfo>();
            StoneRiftScience skillcfg;
            for (int i = 0; i < config.Count; i++)
            {
                skillcfg = config[i];
                var _list = config.FindAll(s => { return s.prveinfo?.Count >= 2 && s.prveinfo[0] == skillcfg.id; }).Select(s => { return s.id; }).ToList();
                SkillInfoDic[skillcfg.id] = new StoneRiftSkillInfo(skillcfg, _list);
            }
        }
    }

    public class StoneRiftSkillInfo
    {
        public StoneRiftScience config;
        public int Id { get { return config.id; } }
        public int MaxLevel { get { return config.maxlevel; } }

        public bool HasPrve { get { return config.prveinfo != null && config.prveinfo.Count >= 2; } }
        public int PrveId { get { return config.prveinfo[0]; } }
        public int PrveLevel { get { return config.prveinfo[1]; } }

        public bool HasNext { get { return NextIds.Count > 0; } }
        public List<int> NextIds { get; private set; }

        public int CurLevel { get; private set; }

        public bool UnLock = false;

        public StoneRiftSkillInfo(StoneRiftScience _config, List<int> _nextIds)
        {
            config = _config;
            NextIds = _nextIds;
            ReSet();
        }

        public void SetData(int level)
        {
            UnLock = true;
            CurLevel = level;
        }

        public void ReSet()
        {
            UnLock = false;
            CurLevel = 0;
        }
    }
    #endregion

    #region 单个矿数据
    public class StoneRiftObjInfo
    {
        public enum InfoType
        {
            ONESELF,
            OTHER,
            WORLD
        }

        public int Id;
        public int Level;
        public InfoType Type { get; private set; }
        public StoneRiftMine config;
        public string Icon
        {
            get
            {
                if (!Unlock)
                    return UISpriteLoader.MinecraftTipView._mine0;
                else if (config.type == 1)
                    return config.resname + "_" + Level;
                else
                    return config.resname;
            }
        }
        public string Name
        {
            get
            {
                if (!Unlock)
                    return "";
                //return GameDocument.Instance.StrLib[config.unlockdesc];
                else if (config.type == 1)
                    return GameDocument.Instance.StoneRiftManager.GetStoneName(Id, Level);
                else
                    return GameDocument.Instance.StrLib[config.name];
            }
        }
        /// <summary>
        /// 是否解锁
        /// </summary>
        public bool Unlock;
        /// <summary>
        /// 玩家自己矿的详细信息(如果是世界地图中这个数据是空)
        /// </summary>
        public StoneFactoryVo FactoryData { get; private set; }
        /// <summary>
        /// 世界地图矿相关信息(自己的矿区界面这个数据是空)
        /// </summary>
        public StoneRiftWorldPlayer WorldPlayerData { get; private set; }
        /// <summary>
        /// 其他玩家的矿详情（这个数据如果玩家矿没解锁是没有数据的）
        /// </summary>
        public WorldStoneFactoryVo WorldFactoryData { get; private set; }

        public StoneRiftObjInfo(StoneRiftWorldPlayer data)
        {
            Id = data.IconId;
            config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMine>()["id"][Id];
            Type = InfoType.WORLD;
            Reset();
            WorldPlayerData = data;
            Level = WorldPlayerData.Level;
            Unlock = true;
        }

        public StoneRiftObjInfo(WorldStoneFactoryVo data)
        {
            Id = data.CfgId;
            config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMine>()["id"][Id];
            Type = InfoType.OTHER;
            Reset();
            WorldFactoryData = data;
            Level = WorldFactoryData.Level;
            Unlock = true;
        }

        public StoneRiftObjInfo(StoneRiftMine cfg, InfoType _type)
        {
            Id = cfg.id;
            config = cfg;
            Type = _type;
            Reset();
        }

        public void SetData(StoneFactoryVo data)
        {
            FactoryData = data;
            Level = FactoryData.Level;
            Unlock = true;
        }

        /// <summary>
        /// 服务器没有推送驻守魔灵更新，这里客户端自己处理
        /// </summary>
        public void UpdateSelfPetInfo(PetInfo petinfo)
        {
            FactoryData.PetCfgId = petinfo.Id;
            FactoryData.PetId = petinfo.InsId;
            FactoryData.PetRarity = petinfo.Rarity;
        }

        public void Reset()
        {
            Level = 1;
            Unlock = false;
            FactoryData = null;
            WorldPlayerData = null;
        }
    }
    #endregion

    #region 其他玩家详情数据
    public class WorldPlayerInfo
    {
        public string PlayerIdx { get; private set; }
        public int HeadBroderId { get; private set; }
        public string PlayerName { get; private set; }
        public int Header { get; private set; }
        public int RiftLv { get; private set; }
        public int Exp { get; private set; }
        public int MapId { get; private set; }
        public List<StoneRiftObjInfo> StoneInfoList { get; private set; }
        public List<StoneRiftMsg> MsgInfoList { get; private set; }
        private StoneRiftLevel cfg_stonelv;
        /// <summary>
        /// 当前等级的配置
        /// </summary>
        public StoneRiftLevel Cfg_StoneLv
        {
            get
            {
                if (cfg_stonelv == null || cfg_stonelv.level != RiftLv)
                {
                    cfg_stonelv = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftLevel>()["level"][RiftLv];
                    if (cfg_stonelv == null)
                    {
                        Debug.LogError("StoneRiftLevel获取等级配置失败:" + RiftLv);
                        cfg_stonelv = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftLevel>()["level"][1];
                    }
                }
                return cfg_stonelv;
            }
        }
        public WorldPlayerInfo(SC_QueryWorldMapPlayerDetail request)
        {
            PlayerIdx = request.PlayerIdx;
            HeadBroderId = request.HeadBroderId;
            PlayerName = request.PlayerName;
            Header = request.Header;
            RiftLv = request.RiftLv;
            Exp = request.Exp;
            MapId = request.MapId;
            StoneInfoList = new List<StoneRiftObjInfo>();
            var stonelist = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMine>().ToList();
            StoneRiftMine cfg_mine;
            for (int i = 0; i < stonelist.Count; i++)
            {
                cfg_mine = stonelist[i];
                var find = request.Factory.FirstOrDefault(s => s.CfgId == cfg_mine.id);
                if (find != null)
                {
                    StoneInfoList.Add(new StoneRiftObjInfo(find));
                }
                else
                {
                    StoneInfoList.Add(new StoneRiftObjInfo(cfg_mine, StoneRiftObjInfo.InfoType.OTHER));
                }
            }
            MsgInfoList = request.Msg.ToList();
        }

        /// <summary>
        /// 这个是自己对其他玩家发起留言返回时增加
        /// </summary>
        public void AddMsg(string msg)
        {
            StoneRiftMsg srm = new StoneRiftMsg();
            srm.Time = (long)CommonTools.CurrentTimestamp;
            srm.Msg = msg;
            srm.PlayerIdx = GameDocument.Instance.PlayerManager.PlayerId;
            srm.PlayerName = GameDocument.Instance.PlayerManager.PlayerName;
            MsgInfoList.Add(srm);
        }
    }
    #endregion
}
