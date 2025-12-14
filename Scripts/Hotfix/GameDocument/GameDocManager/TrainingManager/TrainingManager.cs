using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using Google.Protobuf.Collections;
using HotfixExcel;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 1.废弃重置选经过点
    /// 
    /// </summary>
    public class TrainingManager : GameDocManagerBase, ISelfFightPowerManger
    {
        /// <summary>
        /// 变身点必须大于1千万，排除使用
        /// </summary>
        public const int CHANGE_MIN_POINT_ID = 10000000;
        public const int DYNAMIC_BOSS_POINT_ID = 500000000;

        public const float MONSTER_DIALOG_DURATION = 5.0f;
        
        private List<TrainingPoint> trainingPoints;
        private DictionGetter<BuffDisplayCfg> buffDisplayCfg;
        private DictionGetter<TrainingMap> trainingMapCfg;
        private Hotfix_GameConfig gameConfig;
        private DictionGetter<RankRewardRangeConfig> rankRewardRangeCfg;
        private DictionGetter<TrainingShop> shopCfg;
        
        private Dictionary<int, TrainingMapCfgData> trainingMapCfgDatas;
        /// <summary>
        /// 点与点cp
        /// </summary>
        // private Dictionary<int, int> trainingCoupleDict;
        private bool isInitConfig = false;
        public SC_TrainJoin TrainInfo { private set; get; }
        public SC_TrainBagInfo TrainBagInfo { private set; get; }
        public List<TrainBagItemData> TrainBagItemList { private set; get; }
        public IList<int> TrainShopOpenList { private set; get; }
        public SC_TrainJoin LastTrainInfo;
        public SC_TrainAlertBuff LastTrainAlertBuff;
        public int LastTrainNpcEventId = -1;
        public IList<TrainLuckCard> TrainLuckCards;
        public IList<int> TrainWishCards { get; private set; }
        
        // public SC_TrainAlertReset TrainAlertResetMsg { set; get; }
        public List<PetInfo> HelpPets = new List<PetInfo>();
        private Dictionary<int, int> passPointTimesDict = new Dictionary<int, int>();
        private Dictionary<int, short> currentPathPointDict = new Dictionary<int, short>();

        private short currentPathPointDictCount;
        /// <summary>
        /// {itemId:TrainingUseBuff}
        /// </summary>
        // private Dictionary<int, TrainingUseBuff> useBuffDict = new Dictionary<int, TrainingUseBuff>();
        
        /// <summary>
        /// {itemId:id}
        /// </summary>
        private Dictionary<int, int> useItems = new Dictionary<int, int>();
        /// <summary>
        /// 上阵buff加成属性
        /// {key(高位:pettype,低位:propid):TrainingBuffData}
        /// </summary>
        // private Dictionary<int, TrainingBuffData> usedBuffByPropId = new Dictionary<int, TrainingBuffData>();

        public readonly List<TrainingOpenInfo> OpenMapInfos = new List<TrainingOpenInfo>();

        // public readonly Dictionary<int, TrainingMapPoint> CurrentMapPointDict = new Dictionary<int, TrainingMapPoint>();
        private IList<int> endedMapIds;
        public int RequestOpenMapId;
        
        public int OpenMapId { private set;get; }
        public bool IsLoseGuide;
        /// <summary>
        /// 最后操作点
        /// </summary>
        private int LastOptionPointId;
        /// <summary>
        /// 最后一次通过点
        /// </summary>
        public int LastPassPointId;
        public int LastOptionPassTimes;
        public int LastShowScore { set; get; }
        public int LastBossShowScore { set; get; }
        /// <summary>
        /// 角色行走点
        /// </summary>
        public int MainRoleCurrentPointId;

        public int MainRoleMapId;
        // private long openEndTime;
        private bool isNewHelpPet;
        public Vector3 BuffBtnPos { get; set; }
        public Vector3 BagBtnPos { get; set; }
        public Vector3 TeamBtnPos { get; set; }
        /// <summary>
        /// 处理战斗之后打开事件
        /// </summary>
        private Queue<int> currentCacheEventIds = new Queue<int>();

        public int PassPointId { set; get; } 
        
        public Action OnTrainJoinCallback;
        public Action OnTrainGoing;
        public Action<SC_TrainShop> OnTrainShopInfo;
        public Action OnTrainAlertBuffData;
        // public Action OnTrainAlertResetPoints;
        // public Action<bool> OnTrainResetRet;
        public Action OnTrainBagInfo;
        public Action OnTrainWishInfo;
        public Action<IList<int>> OnTrainWishRoll;
        public Action OnTrainEventReward;
        public Action<SC_TrainAlterItem> OnTrainAlertShop;
        public Action OnTrainNpcEvent;
        public Action<int> OnTrainPassPoint;
        public Action<int> OnTrainChangedTimesPoint;
        public Action OnReqWishCardBagSuccessfully;//获取wishCard信息成功后的回调
        public Action<int> OnSelectWishCard;//打过怪选择wishCard后的回调

        public float fakePlayerBeyondData = -1;//玩家超越其他玩家的数据（客户端假数据）

        public bool IsOpen
        {
            get
            {
                TimeSpan ts;
                for (int i = 0; i < OpenMapInfos.Count; i++)
                {
                    ts = OpenMapInfos[i].EndDateTime - CommonTools.ServerTime;
                    if (ts.TotalSeconds > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        public bool ShowJumpUI = true;
        
        public int OpenIn
        {
            get
            {
                TimeSpan ts;
                for (int i = 0; i < OpenMapInfos.Count; i++)
                {
                    var info = OpenMapInfos[i];
                    ts = info.EndDateTime - CommonTools.ServerTime;
                    if (ts.TotalSeconds > 0)
                    {
                        return info.Info.MapId;
                    }
                }
                return 0;
            }
        }
        
        /// <summary>
        /// 首次打训练场初始化一次
        /// </summary>
        public void InitConfig()
        {
            if (isInitConfig)
            {
                return;
            }

            trainingMapCfgDatas = new Dictionary<int, TrainingMapCfgData>();
            trainingPoints = GameDocument.Instance.ExcelLoader.GetExcelData<TrainingPoint>().ToList();
            buffDisplayCfg = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"];
            trainingMapCfg = GameDocument.Instance.ExcelLoader.GetExcelData<TrainingMap>()["mapId"];
            gameConfig = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_GameConfig>()["id"][1];
            
            rankRewardRangeCfg = GameDocument.Instance.ExcelLoader.GetExcelData<RankRewardRangeConfig>()["id"];
            shopCfg = GameDocument.Instance.ExcelLoader.GetExcelData<TrainingShop>()["id"];
            
            int lastMapId = 0;
            foreach (var point in trainingPoints)
            {
                if (!trainingMapCfgDatas.TryGetValue(point.mapid, out TrainingMapCfgData mapCfgData))
                {
                    mapCfgData = new TrainingMapCfgData(point.mapid);
                    trainingMapCfgDatas.Add(point.mapid,mapCfgData);
                }

                var pointData = mapCfgData.GetOrAddPoint(point);//创建
                
                foreach (var nextId in point.childnode)
                {
                    var nextPointData = mapCfgData.GetOrAddPoint(nextId);
                    nextPointData.AddParentPointId(point.pointid);

                }
                
                AddMapGroup(mapCfgData.GroupIds,point);
            }

            foreach (var mapData in trainingMapCfgDatas)
            {
                foreach (var pointData in mapData.Value.PointIds)
                {
                    if (pointData.Value.PointId > CHANGE_MIN_POINT_ID)
                    {
                        continue;
                    }
                    
                    if (pointData.Value.PointCfg.changepoint.Count > 0)//羁绊关联
                    {
                        var cpPointData = mapData.Value.GetPoint(pointData.Value.PointCfg.changepoint[0]);
                        cpPointData.WhoCpPointId = pointData.Key;
                    }
                    
                    if (pointData.Value.ParentPointIds == null)//遍历出开始点（没有上级的点）
                    {
                        mapData.Value.StartPoints.Add(pointData.Key);
                    }                    
                }
            }
            
            EventManager.Regist(HotfixEventId.FightResultByBattleSubType,OnEventFightResult);
            isInitConfig = true;
        }
        
        /// <summary>
        /// 训练营入口
        /// </summary>
        /// <param name="mapid">默认进入最先开启层</param>
        public void EnterView(int mapid=0)
        {
            if (mapid == 0)
            {
                RequestOpenMapId = OpenIn;
            }
            else
            {
                RequestOpenMapId = mapid;
            }
            ReqTrainJoin(RequestOpenMapId);
        }
        // public bool IsOpenMapId(int mapid)
        // {
        //     if (OpenMapInfos == null)
        //     {
        //         return false;
        //     }
        //     for (int i = 0; i < OpenMapInfos.Count; i++)
        //     {
        //         if (OpenMapInfos[i].Info.MapId != mapid)
        //         {
        //             continue;
        //         }
        //         var ts = OpenMapInfos[i].EndDateTime - CommonTools.ServerTime;
        //         if (ts > TimeSpan.Zero)
        //         {
        //             return true;
        //         }
        //     }
        //
        //     return false;
        // }

        public TrainingOpenInfo GetOpenInfo(int mapid,bool isInfo=false)
        {
            for (int i = 0; i < OpenMapInfos.Count; i++)
            {
                if (OpenMapInfos[i].Info.MapId != mapid)
                {
                    continue;
                }
                var ts = OpenMapInfos[i].EndDateTime - CommonTools.ServerTime;
                if (ts > TimeSpan.Zero || isInfo)
                {
                    return OpenMapInfos[i];
                }
            }

            return null;
        }

        public bool IsEndedMapId(int mapid)
        {
            if (endedMapIds == null)
            {
                return false;
            }
            return endedMapIds.Contains(mapid);
        }
        
        private void OnEventFightResult(object arg1, object arg2)
        {
            BattleSubTypeEnum battleSubType = (BattleSubTypeEnum)arg1;
            if (battleSubType != BattleSubTypeEnum.BsteTraining)
            {
                return;
            }
            PetFightSettleView.FightResult fightResult = (PetFightSettleView.FightResult)arg2;

            IsLoseGuide = fightResult != PetFightSettleView.FightResult.Win;
        }

        public int GetCouplePointId(int pointId)
        {
            var pointData = GetPointData(pointId);
            return pointData.WhoCpPointId;
        }
        /// <summary>
        /// 变身成功返回变身之后的pointId，变身失败是0
        /// </summary>
        public int GetChangedPointId(int pointId)
        {
            // if (IsCurrentPassPath(pointId)&&!isExt)//已通过不变身,未变身不变身
            // {
            //     return 0;
            // }
            
            var cpPointId = GetCouplePointId(pointId);
            if (cpPointId > 0 && IsTriggerCpPassPoint(pointId,cpPointId))
            {
                var whoCfg = GetConfigPoint(OpenMapId, cpPointId);
                return whoCfg.changepoint[1];
            }

            return 0;
        }
        /// <summary>
        /// 是否已经变身
        /// </summary>
        // public bool IsChangePoint(int pointId)
        // {
        //     var cpPointId = GetCouplePointId(pointId);
        //     return cpPointId > 0 && IsCurrentPassPath(cpPointId);
        // }
        
        private void AddMapGroup(Dictionary<int, HashSet<int>> valueGroupIds, TrainingPoint point)
        {
            if (point.pointgroup == 0)
            {
                return;
            }  
            
            if (!valueGroupIds.TryGetValue(point.pointgroup, out HashSet<int> groupIds))
            {
                groupIds = new HashSet<int>();
                valueGroupIds.Add(point.pointgroup, groupIds);
            }

            groupIds.Add(point.pointid);
        }

        public HashSet<int> GetMapGroup(int groupId)
        {
            trainingMapCfgDatas.TryGetValue(OpenMapId, out TrainingMapCfgData mapCfgData);
            mapCfgData.GroupIds.TryGetValue(groupId, out HashSet<int> groupIds);
            return groupIds;
        }
        
        public bool IsBranchCrossroad(int pointId)
        {
            // if (currentPathPointDict.ContainsKey(pointId))
            // {
            //     return false;
            // }
            return TrainInfo.SelectPoint.Contains(pointId);
        }

        /// <summary>
        /// 线路是否已选
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public bool IsSelectBranchWayByGroupId(int groupId)
        {
            foreach (var roadPointId in TrainInfo.SelectPoint)
            {
                var selectPointId = GetBranchSelectWay(roadPointId);
                if (selectPointId > 0)
                {
                    var cfg = GetConfigPoint(OpenMapId, selectPointId);
                    if (cfg.pointgroup == groupId)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        /// <summary>
        /// 已选分支
        /// </summary>
        /// <param name="pointId">路口点id</param>
        /// <returns>0未选/不是分支，大于0分支已选路线</returns>
        public int GetBranchSelectWay(int pointId)
        {
            var cfg = GetConfigPoint(OpenMapId, pointId);
            foreach (var nextId in cfg.childnode)
            {
                if (IsCurrentPassPath(nextId))
                {
                    return nextId;
                }
            }

            return 0;
        }

        public TrainingMap GetMapCfg(int mapid)
        {
            return trainingMapCfg[mapid];
        }
        
        public TrainingMap GetCurrentMapCfg()
        {
            if (OpenMapId == 0)
            {
                return null;
            }

            return trainingMapCfg[OpenMapId];
        }

        public RankRewardRangeConfig GetRankRewardCfg(int mapid, int rank)
        {
            var curMapCfg = GetMapCfg(mapid);
            if (curMapCfg == null)
            {
                return null;
            }

            foreach (var rankRewardId in curMapCfg.rankaward)
            {
                var cfg = rankRewardRangeCfg[rankRewardId];
                if (cfg != null && cfg.rangemin <= rank && rank <= cfg.rangemax)
                {
                    return cfg;
                }
            }

            return null;
        }

        // public TrainingShop GetShopCfg(int id)
        // {
        //     return shopCfg[id];
        // }

        // public BuffConfig GetBuffCfg(int id)
        // {
        //     return LogicConfigManager.Instance.BuffConfig_id[id];
        // }
        
        // public List<TrainingUseBuff> Get
        
        public List<int> GetMapStartPoints(int mapId)
        {
            if (!trainingMapCfgDatas.TryGetValue(mapId,out TrainingMapCfgData mapCfgData))
            {
                return null;
            }

            return mapCfgData.StartPoints;
        }

        public TrainingPointCfgData GetPointData(int pointId,int mapId=0)
        {
            mapId = mapId == 0 ? OpenMapId : mapId;
            if (!trainingMapCfgDatas.TryGetValue(mapId, out TrainingMapCfgData mapCfgData))
            {
                return null;
            }

            return mapCfgData.GetPoint(pointId);
        }
        public TrainingPoint GetConfigPoint(int mapId,int pointId)
        {
            var pointData = GetPointData(pointId);
            if (pointData == null)
            {
                return null;
            }

            return pointData.PointCfg;
        }

        /// <summary>
        /// 查找父节点
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns>当前点父节id，0没有父节点</returns>
        public HashSet<int> GetParentIdsPoint(int pointId)
        {
            var pointData = GetPointData(pointId);
            return pointData.ParentPointIds;
        }

        /// <summary>
        /// 点前置条件 null已满足或者没有前置条件 (exp:前置关卡通关多少星)
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns></returns>
        public List<int> GetPointPrecondition(int pointId)
        {
            var cfg = GetConfigPoint(OpenMapId, pointId);

            if (cfg.prepoint.Count == 0)
            {
                return null;
            }

            foreach (var pre in cfg.prepoint)
            {
                var prePointId = pre[0];
                var prePointPassTimes = pre[1];
                var passTimes = GetPassPointTimes(prePointId);
                if (passTimes < prePointPassTimes)
                {
                    return pre;
                }
            }

            return null;
        }
        /// <summary>
        /// 是否可以前进点，
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns></returns>
        public bool CanNextPoint(int pointId)
        {
            if (IsCurrentPassPath(pointId))
            {
                return false;
            }
            var parentIds = GetParentIdsPoint(pointId);
            if (parentIds == null)
            {
                return false;
            }
            
            foreach (var parentId in parentIds)
            {
                if (IsCurrentPassPath(parentId))
                {
                    return true;
                }
            }

            return false;
        }

        public List<int> GetNextBossPointIds(int pointId)
        {
            // if (!IsCurrentPassPath(pointId))
            // {
            //     return null;
            // }

            List<int> bossIds = null;
            var data = GetPointData(pointId);
            if (data == null)
            {
                Debug.LogError($"{pointId}：配置错误");
                return null;
            }
            for (int i = 0; i < data.PointCfg.childnode.Count; i++)
            {
                var pid = data.PointCfg.childnode[i];
                var nextData = GetPointData(pid);
                if (nextData.PointType == TrainingPointType.BossMonster)
                {
                    if (bossIds == null)
                    {
                        bossIds = new List<int>();                        
                    }
                    bossIds.Add(pid);
                }
            }

            return bossIds;
        }
        
        /// <summary>
        /// 当前路径结束
        /// </summary>
        /// <returns></returns>
        public bool IsCurrentEndPoint()
        {
            var cfg = GetConfigPoint(OpenMapId, TrainInfo.CurrPos);
            if (cfg.childnode.Count > 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 是否触发羁绊
        /// </summary>
        /// <param name="pointId">自己点</param>
        /// <param name="cpPoint">羁绊点</param>
        /// <returns></returns>
        public bool IsTriggerCpPassPoint(int pointId,int cpPoint)
        {
            // 1. cpPassIdx:-1<passIdx:0 true
            // 2. cpPassIdx:0==passIdx:0 false
            // 3. cpPassIdx:0>passIdx:-1 false
            // 4. cpPassIdx:-1>passIdx:-2 true
            // 5. cpPassIdx:-2<passIdx:-1 false
            currentPathPointDict.TryGetValue(cpPoint, out short cpPassIdx);
            currentPathPointDict.TryGetValue(pointId, out short passIdx);

            if (cpPassIdx < 0 && passIdx == 0 ||
                (cpPassIdx < 0 && passIdx < 0 && cpPassIdx > passIdx))
            {
                return true;
            }

            return false;
        }
        
        public bool IsCurrentPassPath(int pointId)
        {
            return currentPathPointDict.ContainsKey(pointId);
        }
        
        public int GetPassPointTimes(int pointId)
        {
            if (passPointTimesDict.ContainsKey(pointId))
            {
                return passPointTimesDict[pointId];
            }
            return 0;
        }
        
        public TrainBloodMonsterBest GetBloodBossInfo(int pointId)
        {
            TrainBloodMonsterBest ret;
            for (int i = 0; i < TrainInfo.Blood.Count; i++)
            {
                ret = TrainInfo.Blood[i];
                if (ret.PointId == pointId)
                {
                    return ret;
                }
            }
            return null;
        }

        #region 当前通过点/攻击次数变化

        public void SetLastOptionPointId(int pointId)
        {
            LastOptionPointId = pointId;
            LastOptionPassTimes = GetPassPointTimes(pointId);
        }

        /// <summary>
        /// 上次通过的点
        /// </summary>
        /// <param name="pointId"></param>
        /// <returns></returns>
        public bool IsChangeTimesLastPointId(int pointId=0)
        {
            if (LastPassPointId == 0 || (pointId != 0 && pointId != LastPassPointId))
            {
                return false;
            }
            
            var curPassTimes = GetPassPointTimes(LastPassPointId);
            return LastOptionPassTimes < curPassTimes;
        }

        #endregion
        
        public Dictionary<int, int> GetUseItems()
        {
            return useItems;
        }

        public bool IsFullUseItems()
        {
            return useItems.Count >= gameConfig.maxtrainuseitemnum;
        }
        // private int OpHightLow(int high, int low)
        // {
        //     int ret = (high << 8)+ low;
        //     return ret;
        // }
        /// <summary>
        /// 使用前检查背包buff是否达到上限
        /// </summary>
        /// <param name="tryUseBuff">尝试使用道具</param>
        /// <returns></returns>
        // private bool CheckBuffFullOfBag(TrainingUseBuff tryUseBuff)
        // {
        //     usedBuffByPropId.Clear();
        //     int usedKey = 0;
        //     var cfg = LogicConfigManager.Instance.TrainingBuffProperty_id[tryUseBuff.BuffDatas[0].PropId];
        //     foreach (var useBuff in useBuffDict)
        //     {
        //         foreach (var buffData in useBuff.Value.BuffDatas)
        //         {
        //             TrainingBuffData data = null;
        //             usedKey = OpHightLow((int)useBuff.Value.BuffPetType, buffData.PropId);
        //             if (!usedBuffByPropId.TryGetValue(usedKey, out data))
        //             {
        //                 data = new TrainingBuffData();
        //                 // data.PropId = buffData.PropId;
        //                 // data.IsPer = buffData.IsPer;
        //                 // data.value = 0.0f;
        //                 usedBuffByPropId.Add(usedKey,data);
        //             }
        //
        //             if (data.UseCount < cfg.max_limit)
        //             {
        //                 data.UseCount += 1;
        //                 // data.value += buffData.value;
        //             }
        //             else
        //             {
        //                 return true;
        //             }
        //         }
        //     }
        //     usedKey = OpHightLow((int)tryUseBuff.BuffPetType, tryUseBuff.BuffDatas[0].PropId);
        //     if (!usedBuffByPropId.TryGetValue(usedKey, out TrainingBuffData usedBuff))
        //     {
        //         return false;
        //     }
        //     
        //     return usedBuff.UseCount + 1 > cfg.max_limit;
        // }

        // public bool TryUseItemOfBag(int itemId)
        // {
        //     if (useBuffDict.ContainsKey(itemId))
        //     {
        //         return false;;
        //     }
        //
        //     var useBuff = new TrainingUseBuff(itemId);
        //     if (CheckBuffFullOfBag(useBuff))
        //     {
        //         return false;
        //     }
        //     useBuffDict.Add(itemId,useBuff);
        //     return true;
        // }

        public bool UseItemOfBag(int itemId,int id)
        {
            if (useItems.ContainsKey(itemId))
            {
                TipsView.ShowTipsView(9424);
                return false;;
            }

            if (IsFullUseItems())
            {
                TipsView.ShowTipsView(1001419);
                return false;
            }
            
            useItems.Add(itemId,id);
            return true;
        }
        public bool CancelUseItemOfBag(int itemId)
        {
            if (!useItems.ContainsKey(itemId))
            {
                return false;;
            }

            useItems.Remove(itemId);
            return true;
        }

        public bool IsUseItemOfBag(TrainBagItemData data,out bool isDiffId)
        {
            isDiffId = false;
            if (useItems.TryGetValue(data.ItemData.ItemId, out int id))
            {
                if (id==data.Id)
                {
                    return true;
                }
                isDiffId = true;
            }

            return false;
        }

        private void OnTrainPathPoint(int pointId)
        {
            PassPointId = pointId;
            OnTrainPassPoint?.Invoke(pointId);
            // Debug.Log($"[Training] PASS pointId={pointId}");
        }

        private void OnTrainPointTimesChanged(int pointId)
        {
            
        }

        /// <summary>
        /// 获取当前层数可获取的最大分数
        /// </summary>
        /// <returns></returns>
        public int GetCurrentTotalScore()
        {
            if (trainingPoints == null || trainingPoints.Count <= 0) return 0;
            int score = 0;
            trainingPoints.ForEach(point =>
            {
                if (point.mapid == OpenMapId)
                {
                    List<int> scores = point.jifen;
                    scores.ForEach(s => score += s);
                }
            });
            return score;
        }

        /// <summary>
        /// 获取当前层，给定阶段下的点的数量
        /// </summary>
        /// <returns></returns>
        public int GetPointCountByLevel(int level)
        {
            if (trainingPoints == null || trainingPoints.Count <= 0) return 0;
            int count = 0;
            trainingPoints.ForEach(point =>
            {
                if (point.mapid == OpenMapId && point.pointlevel == level)
                {
                    count++;
                }
            });
            return count;
        }

        /// <summary>
        /// 查询给定阶段下已通过的点的个数
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public int GetPassedPointCountByLevel(int level)
        {
            var passedPoint = TrainInfo.GoNum;
            int result = 0;
            for (int i = 0, count = passedPoint.Count; i < count; ++i)
            {
                var currentPointId = passedPoint[i].Key;
                TrainingPoint point = trainingPoints.FirstOrDefault(p => p.pointid == currentPointId);
                if (point != null && point.pointlevel == level)
                {
                    result++;
                }
            }
            return result;
        }

        #region 消息协议

        [MessageHandler(MessageId.SC_TrainOpenInfo)]
        private void OnTrainOpenInfo(SC_TrainOpenInfo respose)
        {
            OpenMapInfos.Clear();
            foreach (var info in respose.OpenInfo)
            {
                OpenMapInfos.Add(new TrainingOpenInfo(info));
            }

            endedMapIds = respose.EndedMapId;
            EventManager.Dispatch(HotfixEventId.TrainingOpenInfo);
        }
        
        public void ReqTrainJoin(int mapId)
        {
            CS_TrainJoin request = new CS_TrainJoin();
            request.MapId = mapId;
            MessageSendHelper.Send(request);            
        }

        [MessageHandler(MessageId.SC_TrainJoin)]
        private void OnTrainJoin(SC_TrainJoin response)
        {
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }

            if (response.MapId == 0)
            {
                // GM清理数据
                Reset();                
                return;
            }

            if (response.CurrPos == 0)
            {
                Debug.LogError("训练营服务器错误 currPos=0");
                return;
            }

            // if (LastTrainInfo != null && LastTrainInfo.MapId != response.MapId)
            // {
            //     currentPathPointDict.Clear();
            // }

            LastTrainInfo = TrainInfo;
            TrainInfo = response;
            OpenMapId = TrainInfo.MapId;
            InitHelpPets();
            PathUpdateAll();
            // //通过路径点
            // for (short i = 0; i < TrainInfo.Path.Count; i++)
            // {
            //     var id = TrainInfo.Path[i];
            //     if (LastTrainInfo != null && 
            //         LastTrainInfo.MapId == response.MapId &&
            //         !currentPathPointDict.ContainsKey(id))
            //     {
            //         OnTrainPathPoint(id);
            //     }
            //
            //     currentPathPointDict[id] = (short) -(i+1);
            // }
            //
            // passPointTimesDict.Clear();
            // foreach (var kv in TrainInfo.GoNum)
            // {
            //     passPointTimesDict.Add(kv.Key,kv.Vue);
            // }
            //
            // foreach (var blood in TrainInfo.Blood)
            // {
            //     passPointTimesDict[blood.PointId] = blood.Times;
            // }
            //
            // //特殊处理 未通过，有通过次数
            // if (!IsCurrentPassPath(TrainInfo.CurrPos) && GetPassPointTimes(TrainInfo.CurrPos) > 0)
            // {
            //     passPointTimesDict.Remove(TrainInfo.CurrPos);
            // }            

            if (LastOptionPointId == TrainInfo.CurrPos)//当前通过点
            {
                LastPassPointId = TrainInfo.CurrPos;
                LastOptionPointId = 0;
                if (IsChangeTimesLastPointId())
                {
                    OnTrainChangedTimesPoint?.Invoke(LastPassPointId);
                }
            }
            
            OnTrainJoinCallback?.Invoke();

            if (TrainInfo.EventId > 0)
            {
                OnTrainNpcEvent?.Invoke();
                TrainInfo.EventId = -1;
            }
            if (RequestOpenMapId != 0)
            {
                SceneSwitcher.BeginSwitchUIOnly<TrainingView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
                    async (setProgress) =>
                    {
                        setProgress(1f);
                        RequestOpenMapId = 0;
                        await Awaiters.NextFrame;
                    });
            }

            _ = ReqWishCardBag(null);//刷新训练营wishCard信息
            _ = Send_CS_TrainUpdateTask(OpenMapId);     //请求训练营当前排行榜积分奖励领取数据
        }
        //助阵
        public void InitHelpPets()
        {
            HelpPets.Clear();
            if (TrainInfo.PetList == null)
            {
                return;
            }
            // List<Pet> pets = TrainInfo.PetList.ToList();
            foreach (Pet pet in TrainInfo.PetList)
            {
                AddNewHelpPet(pet);
                if (LastTrainInfo != null && LastTrainInfo.MapId == OpenMapId)
                {
                    var addPet = LastTrainInfo.PetList.FirstOrDefault(s => s.Id == pet.Id);
                    if (addPet == null)
                    {
                        SetNewPetRedPoint(true);
                        List<PetInfo> showInfos = new List<PetInfo>();
                        showInfos.Add(HelpPets[HelpPets.Count-1]);
                        PatrolAwardFlyView.InvokPet(Vector3.zero.SetZ(100),TeamBtnPos,showInfos);
                    }                    
                }
            }
        }
        private void AddNewHelpPet(Pet pet)
        {
            var config = GameDoc.PetViewManager.FindPetCfgByBookId(pet.PetBookId);
            if (config != null)
            {
                var newPet = new PetInfo(pet, config);
                // if (HelpPets.FirstOrDefault(s => s.InsId == pet.Id) != null)//防止重复添加相同的宠物
                // {
                //     Debug.LogError("发现有重复加入助阵宠物id=>" + pet.Id);
                //     return;
                // }
                HelpPets.Add(newPet);
            }
        }

        private void PathUpdateAll()
        {
            if (TrainInfo.UpdateAll)
            {
                currentPathPointDict.Clear();
                passPointTimesDict.Clear();
                currentPathPointDictCount = 0;
            }
            //通过路径点
            for (short i = 0; i < TrainInfo.Path.Count; i++)
            {
                var id = TrainInfo.Path[i];
                // if (LastTrainInfo != null && 
                //     LastTrainInfo.MapId == TrainInfo.MapId &&
                //     !currentPathPointDict.ContainsKey(id))
                // {
                //     OnTrainPathPoint(id);
                // }


                if (!currentPathPointDict.ContainsKey(id))
                {
                    if (!TrainInfo.UpdateAll)
                        OnTrainPathPoint(id);
                    currentPathPointDict[id] = (short) -(currentPathPointDictCount+1);
                    currentPathPointDictCount++;
                }
            }
            
            foreach (var kv in TrainInfo.GoNum)
            {
                if (!passPointTimesDict.ContainsKey(kv.Key))
                {
                    passPointTimesDict.Add(kv.Key,kv.Vue);
                }
                else
                {
                    passPointTimesDict[kv.Key] = kv.Vue;
                }
            }
            
            foreach (var blood in TrainInfo.Blood)
            {
                passPointTimesDict[blood.PointId] = blood.Times;
            }
            
            //特殊处理 未通过，有通过次数
            if (!IsCurrentPassPath(TrainInfo.CurrPos) && GetPassPointTimes(TrainInfo.CurrPos) > 0)
            {
                passPointTimesDict.Remove(TrainInfo.CurrPos);
            }            
        }
        // public void AddMapPointData(int pointId)
        // {
        //     TrainingMapPoint mapPoint = new TrainingMapPoint(OpenMapId, pointId);
        //     CurrentMapPointDict.Add(pointId,mapPoint);
        // }
        //
        // public void ClearMapPoints()
        // {
        //     CurrentMapPointDict.Clear();
        // }
        
        /// <summary>
        /// 移动-可前进可后退（战斗无需调用）
        /// </summary>
        /// <param name="nextId"></param>
        /// <param name="param">助阵之后带选择idx</param>
        public async void ReqTrainGoing(int nextId,int param = 0)
        {
            CS_TrainGoing request = new CS_TrainGoing();
            request.MapId = OpenMapId;
            request.NextId = nextId;
            request.Param = param;
            var response = await MessageSendHelper.CsTraingoing(request);
            if (response.Result == null)
            {
                return;
            }
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            OnTrainGoing?.Invoke();
        }

        public void ReqTrainShop(int tabType)
        {
            CS_TrainShop request = new CS_TrainShop();
            request.MapId = OpenMapId;
            request.Page = 0;
            request.GroupId = tabType;
            MessageSendHelper.Send(request);
        }

        [MessageHandler(MessageId.SC_TrainShop)]
        private void OnTrainShopList(SC_TrainShop response)
        {
            // if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            // {
            //     TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            //     return;
            // }

            OnTrainShopInfo?.Invoke(response);
        }
        public async void ReqTrainShopBuy(int group,int shopIdx,int count,Action<TrainShopItem> callback)
        {
            CS_TrainShopBuy request = new CS_TrainShopBuy();
            request.MapId = OpenMapId;
            request.Group = group;
            request.Pos = shopIdx;
            request.Num = count;
            var response = await MessageSendHelper.CsTrainshopbuy(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            TipsView.ShowTipsView(898);
            callback?.Invoke(response.Item);
            _ = ReqWishCardBag(null);//训练营主界面wishCard信息刷新
        }
        public async void ReqTrainBuffAll(Action<List<int>> callback)
        {
            CS_TrainBuffAll request = new CS_TrainBuffAll();
            request.MapId = OpenMapId;
            var response = await MessageSendHelper.CsTrainbuffall(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            callback?.Invoke(response.Ids.ToList());
        }

        [MessageHandler(MessageId.SC_TrainAlertBuff)]
        private void OnTrainAlertBuff(SC_TrainAlertBuff respose)
        {
            LastTrainAlertBuff = respose;
            OnTrainAlertBuffData?.Invoke();
        }
        public async void ReqTrainAlertBuffChose(int buffId,Action callback)
        {
            CS_TrainAlertBuffChose request = new CS_TrainAlertBuffChose();
            request.MapId = OpenMapId;
            request.BuffId = buffId;
            var response = await MessageSendHelper.CsTrainalertbuffchose(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }

            LastTrainAlertBuff = null;
            callback?.Invoke();
        }
        
        public async void ReqTrainRank(int mapid, Action<SC_TrainRank> callback)
        {
            CS_TrainRank request = new CS_TrainRank();
            request.MapId = mapid;
            var response = await MessageSendHelper.CsTrainrank(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            callback?.Invoke(response);
        }

        public async void ReqTrainHelpPetInfos(int pointId,int itemId,Action<PatrolChamber> callback)
        {
            CS_TrainPetInfo request = new CS_TrainPetInfo();
            request.MapId = OpenMapId;
            if (pointId > 0)
            {
                request.PointId = pointId;
            }else if (itemId > 0)
            {
                request.ItemId = itemId;
            }
            var response = await MessageSendHelper.CsTrainpetinfo(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            callback?.Invoke(response.PetInfo);            
        }

        /// <summary>
        /// 刷新成功推送SC_TrainShop
        /// </summary>
        public async void ReqTrainShopRefresh(int tabIdx)
        {
            CS_TrainShopRefresh request = new CS_TrainShopRefresh()
            {
                MapId = OpenMapId,
                GroupId = tabIdx,
            };
            var response = await MessageSendHelper.CsTrainshoprefresh(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            TipsView.ShowTipsView(1024);
        }

        public void ReqTrainBagInfo()
        {
            CS_TrainBagInfo request = new CS_TrainBagInfo() {MapId = OpenMapId};
            MessageSendHelper.Send(request);
            
            useItems.Clear();
        }
        [MessageHandler(MessageId.SC_TrainBagInfo)]
        private void OnMessageTrainBagInfo(SC_TrainBagInfo response)
        {
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }

            TrainBagInfo = response;
            
            if (TrainBagItemList == null)
            {
                TrainBagItemList = new List<TrainBagItemData>();
            }
            else
            {
                TrainBagItemList.Clear();
            }

            foreach (var buffData in TrainBagInfo.Buff.Buff)
            {
                if (!useItems.ContainsKey(buffData.ItemId))
                {
                    useItems.Add(buffData.ItemId, 0);
                }
            }
            
            int idx = 1;
            foreach (var item in TrainBagInfo.Bag.Item)
            {
                TrainBagItemList.Add(new TrainBagItemData(item,idx));
                if (useItems.TryGetValue(item.ItemId,out int id) && id == 0)
                {
                    useItems[item.ItemId] = idx;
                }

                idx++;
            }

            UpdateFightReadyBuffs();
            EventManager.Dispatch(HotfixEventId.TrainingUsedItemRefresh);
            OnTrainBagInfo?.Invoke();            
        }
        public async void ReqTrainUseItem(int itemId, int param = 0)
        {
            CS_TrainUseItem request = new CS_TrainUseItem();
            request.MapId = OpenMapId;
            request.ItemId = itemId;
            request.Param = param;
            var response = await MessageSendHelper.CsTrainuseitem(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
        }

        /// <summary>
        /// 关闭背包使用
        /// </summary>
        public async void ReqTrainUseBuff()
        {
            var items = new RepeatedField<TrainKV>();
            foreach (var useBuff in useItems)
            {
                TrainKV kv = new TrainKV();
                kv.Key = useBuff.Key;
                kv.Vue = 1;
                items.Add(kv);
            }
            CS_TrainUse request = new CS_TrainUse();
            request.Mapid = OpenMapId;
            request.Items = items;
            
            var response = await MessageSendHelper.CsTrainuse(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }

            UpdateFightReadyBuffs();
            EventManager.Dispatch(HotfixEventId.TrainingUsedItemRefresh);
        }
        
        public async void ReqTrainWish()
        {
            CS_TrainLuckCardPanel request = new CS_TrainLuckCardPanel();
            var response = await MessageSendHelper.CsTrainluckcardpanel(request);
            TrainLuckCards = response.Cards;
            OnTrainWishInfo?.Invoke();
        }

        public async void ReqTrainWishRoll(int type, int num)
        {
            CS_TrainLuckRoll request = new CS_TrainLuckRoll();
            request.Type = type;
            request.Num = num;
            var response = await MessageSendHelper.CsTrainluckroll(request);
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }

            OnTrainWishRoll?.Invoke(response.CardId);
        }

        [MessageHandler(MessageId.SC_FreshTrainLuckCard)]
        private void OnMessageTrainLuckCard(SC_FreshTrainLuckCard response)
        {
            if (TrainLuckCards == null)
            {
                return;
            }
            
            for (int i = 0; i < TrainLuckCards.Count; i++)
            {
                var card = TrainLuckCards[i];
                if (card.Type == response.Card.Type)
                {
                    TrainLuckCards[i] = response.Card;
                    break;
                }
            }
            OnTrainWishInfo?.Invoke();
        }

        [MessageHandler(MessageId.SC_TrainEventReward)]
        private void OnMessageTrainEventReward(SC_TrainEventReward response)
        {
            currentCacheEventIds.Enqueue(response.Id);
            OnTrainEventReward?.Invoke();
        }

        public async ETTask<SC_TrainingCardPanel> ReqWishCardBag(Action callback)
        {
            CS_TrainingCardPanel request = new CS_TrainingCardPanel()
            {
                MapId = OpenMapId
            };
            var response = await MessageSendHelper.CsTrainingcardpanel(request);
            if (response.MapId != OpenMapId)
            {
                return null;
            }
            TrainWishCards = response.Id;
            UpdateFightReadyBuffs();
            callback?.Invoke();
            OnReqWishCardBagSuccessfully?.Invoke();
            return response;
        }
        
        [MessageHandler(MessageId.SC_TrainAlterItem)]
        private void OnMessageTrainAlterItem(SC_TrainAlterItem response)
        {
            if (response.Item.Count == 0) return;
            OnTrainAlertShop?.Invoke(response);
        }

        [MessageHandler(MessageId.SC_TrainAllShop)]
        private void OnMessageTrainAllShop(SC_TrainAllShop response)
        {
            TrainShopOpenList = response.Type;
        }

        [MessageHandler(MessageId.SC_TrainNpcEvent)]
        private void OnMessageTrainNpcEvent(SC_TrainNpcEvent response)
        {
            LastTrainNpcEventId = response.EventId;
            OnTrainNpcEvent?.Invoke();
        }

        public void ReqTrainNpcEventResult(List<int> choices)
        {
            RepeatedField<int> sendChoice = new RepeatedField<int>();
            sendChoice.AddRange(choices);
            CS_TrainNpcEventResult request = new CS_TrainNpcEventResult()
            {
                Choice = sendChoice
            };
            MessageSendHelper.Send(request);
        }
        #endregion

        public int CheckCacheEventRewardId()
        {
            if (currentCacheEventIds.Count == 0)
            {
                return 0;
            }

            return currentCacheEventIds.Dequeue();
            // OnTrainEventReward?.Invoke(evtId);
        }

        // public void ClearCacheEventRewardId()
        // {
        //     currentCacheEventId = 0;
        // }
        
        public override void Reset()
        {
            isInitConfig = false;
            HelpPets.Clear();
            passPointTimesDict.Clear();
            currentPathPointDict.Clear();
            LastTrainInfo = null;
            TrainInfo = null;
            ShowJumpUI = true;
            MainRoleMapId = 0;
            MainRoleCurrentPointId = 0;
            OpenMapInfos.Clear();
            LastTrainAlertBuff = null;
            fakePlayerBeyondData = -1;
            action_ShowMainlineView = null;
            AutoReport = null;
        }

        public void SetNewPetRedPoint(bool isRedPoint)
        {
            // if (isRedPoint == isNewHelpPet)
            // {
            //     return;
            // }
            isNewHelpPet = isRedPoint;
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.TRANINGHELPPET_LEAF);
        }
        public bool IsNewPetRedPoint()
        {
            return isNewHelpPet;
        }

        public async void OnDisplayRewards(List<Reward> list)
        {
            CommGetView.Invoke(list);
            await CommonTools.AwaitViewHide<CommGetView>();
            List<Reward> rewards = new List<Reward>();
            foreach (var reward in list)
            {
                if (reward.RewardType == RewardTypeEnum.RteTrain)
                {
                    rewards.Add(reward);
                }
            }

            if (rewards.Count > 0)
            {
                PatrolAwardFlyView.InvokReward(Vector3.zero.SetZ(100), BagBtnPos, rewards);
            }
        }

        public void ShopWishClose(int shopType)
        {
            for (int i = 0; i < TrainLuckCards.Count; i++)
            {
                var card = TrainLuckCards[i];
                if (card.Type == shopType)
                {
                    TrainLuckCards.Remove(card);
                    break;
                }
            }
            OnTrainWishInfo?.Invoke();
        }

        #region 编队buff加长战斗力

        private List<Vector2Int> fightReadySelfBuffs = new List<Vector2Int>();

        // public long GetSelfPower(List<Vector2Int> buffs)
        // {
        //     readySelfBuffs = buffs;
        //     long power = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteTraining);
        //     readySelfBuffs = null;
        //     return power;
        // }
        private void AddFightReadyBuffs(int buffid)
        {
            fightReadySelfBuffs.Add(new Vector2Int(buffid, 1));
        }

        private void UpdateFightWishCardBuffs()
        {
            if (TrainWishCards == null)
            {
                return;
            }
            
            for (int i = 0; i < TrainWishCards.Count; i++)
            {
                int cardId = TrainWishCards[i];
                var cfg = LogicConfigManager.Instance.TrainingLuck_id[cardId];
                AddFightReadyBuffs(cfg.buff);
            }            
        }

        private void UpdateFightItemBuffs()
        {
            foreach (var item in useItems)
            {
                var itemCfg = LogicConfigManager.Instance.Item_id[item.Key];
                if (itemCfg == null || itemCfg.paramname != ItemParamName.TrainBuff)
                {
                    continue;
                }

                for (int i = 0; i < itemCfg.paramstr.Count; i++)
                {
                    AddFightReadyBuffs(itemCfg.paramstr[i][0]);
                }
            }            
        }
        private void UpdateFightReadyBuffs()
        {
            fightReadySelfBuffs.Clear();
            UpdateFightItemBuffs();
            UpdateFightWishCardBuffs();
        }
        public BattleSubTypeEnum BattleType => BattleSubTypeEnum.BsteTraining;
        public List<Vector2Int> GetSelfBuffs(params string[] parmers)
        {
            return fightReadySelfBuffs;
        }

        #endregion

        #region 奖励总览弹窗

        /// <summary>
        /// 获取已获得的奖励
        /// </summary>
        public async ETTask<List<RewardView>> Send_CS_TrainAwardAll(int mapid)
        {
            CS_TrainAwardAll send = new CS_TrainAwardAll();
            send.MapId = mapid;
            var request = await MessageSendHelper.CsTrainawardall(send);
            List<RewardView> list = new List<RewardView>();
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                for (int i = 0; i < request.Reward.Count; i++)
                {
                    list.Add(new RewardView(request.Reward[i]));
                }
            }
            return list;
        }

        /// <summary>
        /// 获取所有可能获得的奖励
        /// </summary>
        public List<RewardView> GetAllRewards(int mapid)
        {
            if (!isInitConfig)
            {
                InitConfig();
            }
            Dictionary<int, RewardView> rvdic = new Dictionary<int, RewardView>();
            if (trainingMapCfgDatas.ContainsKey(mapid))
            {
                var cfgdata = trainingMapCfgDatas[mapid];
                var points = cfgdata.PointIds.Values.ToList();
                for (int i = 0; i < points.Count; i++)
                {
                    var cfg = points[i].PointCfg;
                    for (int j = 0; j < cfg.awards.Count; j++)
                    {
                        AddRewardToDic(cfg.awards[j], ref rvdic);
                    }
                }
            }
            var list = rvdic.Values.ToList();
            list.Sort((a, b) =>
            {
                return b.Quality.CompareTo(a.Quality);
            });
            return list;
        }

        private void AddRewardToDic(int rewardid, ref Dictionary<int, RewardView> dic)
        {
            var rwcfg = LogicConfigManager.Instance.RewardConfig_rewardid[rewardid];
            if(rwcfg != null)
            {
                for (int i = 0; i < rwcfg.showreward.Count; i++)
                {
                    if (rwcfg.showreward[i].Count < 3)
                    {
                        Debug.LogError($"RewardConfig.id={rewardid} 奖励配置错误");
                        continue;;
                    }
                    var rv = new RewardView(rwcfg.showreward[i]);
                    if (rv.Quality < 4) continue;   //紫色品质以上才显示
                    if (rv.Type == RewardTypeEnum.RteTrain) continue;       //训练营专用的不用展示
                    if (dic.ContainsKey(rv.Id))
                    {
                        dic[rv.Id].Num += rv.Num;
                    }
                    else
                    {
                        dic[rv.Id] = rv;
                    }
                }
            }
        }
        #endregion

        #region 成绩单相关
        public Action action_UpdateReprotAll;
        public Action action_ShowMainlineView;      //显示战役界面时调用，用来处理成绩单弹出
        SC_TrainingReport AutoReport = null;
        Dictionary<int, TrainingReportData> ReportAllDic = new Dictionary<int, TrainingReportData>();
        public List<object> ReportDataList
        {
            get
            {
                List<object> list = new List<object>();
                foreach (var item in ReportAllDic)
                {
                    if (!item.Value.Pass && item.Value.Open)
                    {
                        list.Add(item.Value);
                        list.Add(item.Value.Map);
                    }
                    else
                    {
                        list.Add(item.Value);
                    }
                }
                return list;
            }
        }

        public async ETTask<SC_TrainingMapPanel> Send_CS_TrainingMapPanel()
        {
            CS_TrainingMapPanel send = new CS_TrainingMapPanel();
            var request = await MessageSendHelper.CsTrainingmappanel(send);
            return request;
        }

        [MessageHandler(MessageId.SC_TrainingReport)]
        private void OnSC_TrainingReport(SC_TrainingReport reqeust)
        {
            AutoReport = reqeust;
            var view = GameDocument.Instance.UIManager.GetUIViewShowing<TrainingView>();
            if (view != null)
            {
                view.Hide();
            }
            ShowTrainingReportView();
        }

        /// <summary>
        /// 自动打开成绩单（改成打开信封）
        /// </summary>
        public void ShowTrainingReportView()
        {
            action_ShowMainlineView = ShowTrainingReportView;
            if (GameDoc.UIManager.IsUIViewShowing<MainLineView>())
            {
                if (AutoReport != null)
                {
                    GameDoc.UIManager.ShowUI<TrainingReportOpenView>();
                    //SC_TrainingReport tempReport = AutoReport;
                    //GameDoc.UIManager.ShowUI<TrainingReportView>().Init(tempReport.Report);
                    //AutoReport = null;
                    ////这里回复服务器已处理成绩单弹出
                    //MessageSendHelper.Send(new CS_TrainingReportGet());
                }
            }
        }

        /// <summary>
        /// 确认已经打开成绩单
        /// </summary>
        public void SureOpentReportView()
        {
            action_ShowMainlineView = null;
            SC_TrainingReport tempReport = AutoReport;
            GameDoc.UIManager.ShowUI<TrainingReportView>().Init(tempReport.Report);
            AutoReport = null;
            //这里回复服务器已处理成绩单弹出
            MessageSendHelper.Send(new CS_TrainingReportGet());
        }

        /// <summary>
        /// 打开成绩单总览
        /// </summary>
        public async void ShowTrainingReportAllView()
        {
            if(ReportAllDic.Count == 0)
            {
                var cfglist = GameDoc.ExcelLoader.GetExcelData<TrainingMap>().ToList();
                TrainingMap map;
                for (int i = 0; i < cfglist.Count; i++)
                {
                    map = cfglist[i];
                    TrainingReportData data = new TrainingReportData(map);
                    ReportAllDic[map.mapid] = data;
                }
            }
            else
            {
                foreach (var item in ReportAllDic)
                {
                    item.Value.Reset();
                }
            }
            var request = await Send_CS_TrainingMapPanel();
            TrainMapReport report;
            for (int i = 0; i < request.Report.Count; i++)
            {
                report = request.Report[i];
                if (ReportAllDic.ContainsKey(report.MapId))
                {
                    ReportAllDic[report.MapId].SetReport(report);
                }
                else
                {
                    Debug.LogError("当前数据存储中没有这个key:" + report.MapId);
                }
            }
            GameDoc.UIManager.ShowUI<TrainingReportAllView>();
        }

        /// <summary>
        /// 更改打开状态，如果通过的是不能打开的，直接查看成绩单
        /// </summary>
        public bool ChangeOpen(TrainingReportData data)
        {
            if (data.Pass) return false;
            if (!data.Open)
            {
                ////先关闭其他的(改动  不用关闭其他的)
                //foreach (var item in ReportAllDic)
                //{
                //    if (item.Value.Open)
                //    {
                //        item.Value.Open = false;
                //    }
                //}
                data.Open = true;
            }
            else
            {
                data.Open = false;
            }
            return true;
        }
        #endregion

        #region 训练营排行榜奖励界面数据
        public Action action_UpdateRankRewardInfo;
        public Action action_UPdateRankRewardRedPoint;
        public Dictionary<int, TrainingRankRewardInfo> RankRewardInfoDic { get; private set; }
        public List<TrainingRankRewardInfo> RankRewardInfoList
        {
            get
            {
                return RankRewardInfoDic.Values.ToList();
            }
        }
        public bool ShowRedPoint { get; private set; }

        public async ETTask<bool> Send_CS_TrainUpdateTask(int mapId)
        {
            if (RankRewardInfoDic == null)
            {
                RankRewardInfoDic = new Dictionary<int, TrainingRankRewardInfo>();
            }
            else
            {
                RankRewardInfoDic.Clear();
            }
            if (MapIsOpenOrOpend(mapId))
            {
                CS_TrainUpdateTask send = new CS_TrainUpdateTask();
                send.MapId = mapId;
                var request = await MessageSendHelper.CsTrainupdatetask(send);
                if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    return true;
                }
                else
                {
                    TipsView.ShowTipsView(request.RetCode);
                    return false;
                }
            }
            else
            {
                var _cfg = GameDoc.ExcelLoader.GetExcelData<TrainingMap>()["mapid"][mapId];
                if(_cfg != null)
                {
                    int taskid;
                    for (int i = 0; i < _cfg.scoretasklist.Count; i++)
                    {
                        taskid = _cfg.scoretasklist[i];
                        RankRewardInfoDic[taskid] = new TrainingRankRewardInfo(taskid);
                    }
                }
                CheckRedPointState();
                return true;
            }
        }

        /// <summary>
        /// 检测map是否开启中或开启过
        /// </summary>
        private bool MapIsOpenOrOpend(int mapId)
        {
            TrainingOpenInfo openinfo;
            for (int i = 0; i < OpenMapInfos.Count; i++)
            {
                openinfo = OpenMapInfos[i];
                if(openinfo.Info.MapId == mapId)
                {
                    return true;
                }
            }
            if(endedMapIds != null)
            {
                for (int i = 0; i < endedMapIds.Count; i++)
                {
                    if (endedMapIds[i] == mapId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public async ETTask<bool> Send_CS_TrainGainTaskReward(int mapId, int taskId)
        {
            CS_TrainGainTaskReward send = new CS_TrainGainTaskReward();
            send.MapId = mapId;
            send.TaskId = taskId;
            var request = await MessageSendHelper.CsTraingaintaskreward(send);
            if(request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (RankRewardInfoDic.ContainsKey(taskId))
                {
                    RankRewardInfoDic[taskId].State = MissionStatusEnum.MseFinishedAndClaim;
                }
                CheckRedPointState();
                action_UpdateRankRewardInfo?.Invoke();
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.RetCode);
                return false;
            }
        }

        [MessageHandler(MessageId.SC_TrainUpdateTask)]
        private void OnSC_TrainUpdateTask(SC_TrainUpdateTask request)
        {
            if (RankRewardInfoDic == null) return;
            var list = request.Tasks.ToList();
            TargetMission mission;
            for (int i = 0; i < list.Count; i++)
            {
                mission = list[i];
                RankRewardInfoDic[mission.CfgId] = new TrainingRankRewardInfo(mission);
            }
            CheckRedPointState();
        }

        private void CheckRedPointState()
        {
            bool canget = false;
            foreach (var item in RankRewardInfoDic)
            {
                if(item.Value.State == MissionStatusEnum.MseFinished)
                {
                    canget = true;
                    break;
                }
            }
            ShowRedPoint = canget;
            action_UPdateRankRewardRedPoint?.Invoke();
        }
        #endregion

        #region 训练营祝福卡购买UI展示修改
        [MessageHandler(MessageId.SC_TrainShowCards)]
        private void OnSC_TrainShowCards(SC_TrainShowCards request)
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingBuyCardShowView>().Init(request.CardIds.ToList());
        }
        #endregion
    }

    public class TrainingRankRewardInfo
    {
        public int MaxProgress;
        public int CurProgress;
        public MissionStatusEnum State;
        public Mission Config { get; private set; }
        public List<RewardView> RewardList { get; private set; }
        public TrainingRankRewardInfo(TargetMission info)
        {
            CurProgress = info.Progress;
            State = info.Status;
            Config = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][info.CfgId];
            RewardList = new List<RewardView>();
            if (Config != null)
            {
                MaxProgress = Config.targetcount;
                for (int i = 0; i < Config.finishreward.Count; i++)
                {
                    RewardList.Add(new RewardView(Config.finishreward[i]));
                }
            }
        }

        public TrainingRankRewardInfo(int cfgId)
        {
            CurProgress = 0;
            State = MissionStatusEnum.MseUnFinished;
            Config = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][cfgId];
            RewardList = new List<RewardView>();
            if (Config != null)
            {
                MaxProgress = Config.targetcount;
                for (int i = 0; i < Config.finishreward.Count; i++)
                {
                    RewardList.Add(new RewardView(Config.finishreward[i]));
                }
            }
        }
    }
}