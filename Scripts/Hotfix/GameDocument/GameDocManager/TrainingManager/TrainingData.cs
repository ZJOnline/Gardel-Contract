using System;
using System.Collections.Generic;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public sealed class TrainingConst
    {
        /// <summary>
        /// 行
        /// </summary>
        public const int POINT_ROW_SPACE = 250;
        /// <summary>
        /// 列
        /// </summary>
        public const int POINT_COLUMN_SPACE = 205;

        public const int POINT_COLUMN_COUNT = 7;
    
        public static float START_POSX = 180;
        public static float START_POSY = 65;
        public const float MAIN_ROLE_MOVE_DURATION = 1.0f;
        public static readonly Vector2 POINT_SIZE = new Vector2(131,113);
        public static readonly Vector2 ROAD_SIZE = new Vector2(55,50);        
    }
    public class TrainingBuffData
    {
        public int BuffId;
        public int PropId;
        public float Value;
        /// <summary>
        /// 是否是百分比
        /// </summary>
        public bool IsPer;

        #region 可选变量
        public int UseCount;
        public PetType BuffPetType;
        public List<TrainingBuffData> BuffDatas { private set; get; }
        #endregion

        public TrainingBuffData(int buffId)
        {
            AddBuff(buffId);
        }
        public TrainingBuffData()
        {
        }

        public TrainingBuffData(int buffId, List<float> rawData) :
            this(buffId, (int)rawData[2], rawData[3], rawData[4] >= 1)
        {
        }

        public TrainingBuffData(int buffId, int att, float value, bool isPerValue)
        {
            PropId = att;
            Value = value;
            IsPer = isPerValue;
            BuffId = buffId;
        }

        public TrainingBuffData Clone()
        {
            var newClone = new TrainingBuffData(BuffId,PropId,Value,IsPer);
            return newClone;
        }
        
        private void AddBuff(int buffId)
        {
            var buff = LogicConfigManager.Instance.BuffConfig_id[buffId];
            var buffCond = LogicConfigManager.Instance.BuffCondition_id[buffId];
            if (buff==null)
            {
                Debug.LogError("添加Buff错误 id:" + buffId);
                return;;
            }

            if (buffCond != null)
            {
                BuffPetType = (PetType) buffCond.pettype;
            }
            else
            {
                BuffPetType = PetType.All;
            }

            if (buff.addcmd.Count == 0)
            {
                return;
            }
            BuffDatas = new List<TrainingBuffData>();
            foreach (var rawData in buff.addcmd)
            {
                TrainingBuffData data = new TrainingBuffData(buffId,rawData);
                data.BuffPetType = BuffPetType;
                BuffDatas.Add(data);
            }

            PropId = BuffDatas[0].PropId;
            Value = BuffDatas[0].Value;
            IsPer = BuffDatas[0].IsPer;
        }
    }    
    /// <summary>
    /// 使用buff道具数据
    /// </summary>
    public class TrainingUseBuff
    {
        public int ItemId { get; }
        public PetType BuffPetType { private set;get; }
        public readonly List<TrainingBuffData> BuffDatas = new List<TrainingBuffData>();

        public TrainingUseBuff(int itemId)
        {
            ItemId = itemId;
            
            var item = LogicConfigManager.Instance.Item_id[itemId];
            if (item == null || item.paramname != ItemParamName.TrainBuff || item.paramstr.Count == 0)
            {
                Debug.LogError("道具参数错误 id:" + itemId);
                return;
            }

            foreach (var param in item.paramstr)
            {
                int buffId = param[0];
                AddBuff(buffId);            
            }
        }
        private void AddBuff(int buffId)
        {
            var buff = LogicConfigManager.Instance.BuffConfig_id[buffId];
            var buffCond = LogicConfigManager.Instance.BuffCondition_id[buffId];
            if (buff==null)
            {
                Debug.LogError("添加Buff错误 id:" + buffId);
                return;;
            }

            if (buffCond != null)
            {
                BuffPetType = (PetType) buffCond.pettype;
            }
            else
            {
                BuffPetType = PetType.All;
            }

            foreach (var rawData in buff.addcmd)
            {
                TrainingBuffData data = new TrainingBuffData(buffId,rawData);
                data.BuffPetType = BuffPetType;
                BuffDatas.Add(data);
            }            
        }

        // private void AddData(int buffId,List<float> rawData)
        // {
        //     TrainingBuffData data = new TrainingBuffData()
        //     {
        //         BuffId = buffId,
        //         IsPer = rawData[4] >= 1,
        //         PropId = (int)rawData[2],
        //         value = rawData[3],
        //     };
        //
        //     BuffDatas.Add(data);
        // }
    }

    /// <summary>
    /// 魔灵种族加成
    /// </summary>
    public class TrainingBuffPetType
    {
        public PetType BuffPetType;
        public List<TrainingBuffData> BuffDataProps = new List<TrainingBuffData>();
        /// <summary>
        /// {buffid:有效叠加次数} 叠加使用
        /// </summary>
        private Dictionary<int, int> buffUsedCount = new Dictionary<int, int>();

        public TrainingBuffPetType(PetType petType)
        {
            BuffPetType = petType;
        }
        public void AddBuff(int buffId)
        {
            var buff = LogicConfigManager.Instance.BuffConfig_id[buffId];
            if (buff==null)
            {
                Debug.LogError("添加Buff错误 id:" + buffId);
                return;;
            }

            if (buff.maxstackcount == 0)
            {
                return;
            }
            
            if (buffUsedCount.TryGetValue(buffId, out int usedCount))
            {
                if (usedCount >= buff.maxstackcount)//已达上限
                {
                    return;
                }
                usedCount += 1;
            }
            else
            {
                usedCount = 1;
            }

            buffUsedCount[buffId] = usedCount;
            // buff.maxstackcount
                
            foreach (var rawData in buff.addcmd)
            {
                if (rawData[0] != 5)
                {
                    continue;
                }

                TrainingBuffData data = new TrainingBuffData(buffId, rawData);
                MergeBuff(data);
            }
        }

        private void MergeBuff(TrainingBuffData mergeBuff)
        {
            bool merged = false;
            for (int i = 0; i < BuffDataProps.Count; i++)
            {
                var buff = BuffDataProps[i];
                if (mergeBuff.IsPer == buff.IsPer && mergeBuff.PropId == buff.PropId)
                {
                    buff.Value += mergeBuff.Value;
                    merged = true;
                    break;
                }
            }

            if (!merged)
            {
                BuffDataProps.Add(mergeBuff);
            }
        }
    }

    public class TrainingMapCfgData
    {
        public int MapId { get; }
        public readonly Dictionary<int, TrainingPointCfgData> PointIds = new Dictionary<int, TrainingPointCfgData>();
        public readonly List<int> StartPoints = new List<int>();
        public readonly Dictionary<int, HashSet<int>> GroupIds = new Dictionary<int, HashSet<int>>();

        public TrainingMapCfgData(int mapId)
        {
            MapId = mapId;
        }

        public TrainingPointCfgData GetPoint(int pointId)
        {
            if (PointIds.TryGetValue(pointId, out TrainingPointCfgData cfgData))
            {
                return cfgData;
            }

            return null;
        }
        public TrainingPointCfgData GetOrAddPoint(int pointId)
        {
            if (PointIds.TryGetValue(pointId, out TrainingPointCfgData cfgData))
            {
                return cfgData;
            }

            cfgData = new TrainingPointCfgData(pointId);
            PointIds.Add(pointId,cfgData);
            return cfgData;
        }

        public TrainingPointCfgData GetOrAddPoint(TrainingPoint point)
        {
            if (PointIds.TryGetValue(point.pointid, out TrainingPointCfgData cfgData))
            {
                return cfgData;
            }

            cfgData = new TrainingPointCfgData(point);
            PointIds.Add(point.pointid,cfgData);
            return cfgData;            
        }
    }
    public class TrainingPointCfgData
    {
        public int PointId { get; }
        public TrainingPoint PointCfg { get; }

        private Vector3 pointPos_ = Vector3.zero;

        public Vector3 PointPos
        {
            get
            {
                if (pointPos_.x == 0 && pointPos_.y==0)
                {
                    pointPos_.x = TrainingConst.START_POSX + PointCfg.position[0] * TrainingConst.POINT_ROW_SPACE;
                    pointPos_.y = TrainingConst.START_POSY + PointCfg.position[1] * TrainingConst.POINT_COLUMN_SPACE;
                }
                return pointPos_;
            }
        } 
        
        public TrainingPointType PointType => (TrainingPointType) PointCfg.type;
        /// <summary>
        /// 羁绊-我把谁改变了
        /// </summary>
        public int CpPointId => PointCfg.changepoint.Count > 0 ? PointCfg.changepoint[0] : 0;
        /// <summary>
        /// 羁绊-我把谁变成了谁
        /// </summary>
        public int CpChangePointId => PointCfg.changepoint.Count > 0 ? PointCfg.changepoint[1] : 0;
        /// <summary>
        /// 羁绊-谁把我变强了
        /// </summary>
        public int WhoCpPointId;
        /// <summary>
        /// 变强之后战斗列表
        /// </summary>
        // public List<int> CpFightMakeIds { private set; get; }
        
        // public HashSet<int> NearPointIds { private set;get; }
        /// <summary>
        /// 父点id列表
        /// </summary>
        public HashSet<int> ParentPointIds { private set;get; }
        // public TrainingPoint ChangePointCfg;
        
        private Dictionary<TrainingPointSayAction, int> sayActionDict; 
        
        public TrainingPointCfgData(int pointId)
        {
            PointId = pointId;
            PointCfg = LogicConfigManager.Instance.TrainingPoint_pointid[pointId];
            Init();
        }

        public TrainingPointCfgData(TrainingPoint trainingPoint)
        {
            PointId = trainingPoint.pointid;
            PointCfg = trainingPoint;
            PointCfg.saycondition = new List<List<int>>();
            Init();
        }

        private void Init()
        {
            // PointPos = new Vector3(TrainingConst.START_POSX + PointCfg.position[0] * TrainingConst.POINT_ROW_SPACE,
            //     TrainingConst.START_POSY + (PointCfg.position[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);

            // PointPos = new Vector3(PointCfg.position[0] * TrainingConst.POINT_ROW_SPACE,
            //     PointCfg.position[1] * TrainingConst.POINT_COLUMN_SPACE);
        }
        /// <summary>
        ///      4
        ///        ↘      
        /// 1 → 2 → 3
        /// =======2未通过 其他都通过=========
        /// 是否是目标点的附近点
        /// </summary>
        /// <param name="pointId">当前点</param>
        /// <returns></returns>
        public bool IsNearPointId(int pointId)
        {
            var isCurrPass = GameDocument.Instance.TrainingManager.IsCurrentPassPath(pointId);
            var isTargetPass = GameDocument.Instance.TrainingManager.IsCurrentPassPath(PointId); 
            if (!isCurrPass && 
                !isTargetPass)
            {
                return false;
            }
            //2 -> 3
            if (ParentPointIds != null && ParentPointIds.Contains(pointId))
            {
                return isCurrPass;
            }

            //3 -> 4 or 3 -> 2
            if (PointCfg.childnode.Count > 0 && PointCfg.childnode.Contains(pointId))
            {
                return isTargetPass;
            }
            return false;
        }
        
        // public void AddNearPointId(int pointId)
        // {
        //     if (NearPointIds == null)
        //     {
        //         NearPointIds = new HashSet<int>();
        //     }
        //
        //     NearPointIds.Add(pointId);
        // }
        public void AddParentPointId(int pointId)
        {
            if (ParentPointIds == null)
            {
                ParentPointIds = new HashSet<int>();
            }

            ParentPointIds.Add(pointId);
        }

        public int GetSayId(TrainingPointSayAction action)
        {
            if (sayActionDict == null)
            {
                sayActionDict = new Dictionary<TrainingPointSayAction, int>();
                for (int i = 0; i < PointCfg.saycondition.Count; i++)
                {
                    var cond = PointCfg.saycondition[i];
                    TrainingPointSayAction sayAction = (TrainingPointSayAction) cond[0];
                    sayActionDict.Add(sayAction,cond[1]);
                }
            }

            sayActionDict.TryGetValue(action, out int sayId);
            return sayId;
        }
    }

    public class TrainingOpenInfo
    {
        public TrainOpenInfo Info { get; }
        public DateTime EndDateTime { get; }

        public TrainingOpenInfo(TrainOpenInfo openInfo)
        {
            Info = openInfo;
            EndDateTime = CommonTools.BaseTime.AddMilliseconds(Info.EndTime);
        }
    }

    public class TrainingRatePoint : IPoint
    {
        public int Point { get; }
        public string RateChar { get; }
        
        public TrainingRatePoint(int score, string rateChar)
        {
            Point = score;
            RateChar = rateChar;
        }
    }
    
    public class TrainingReportData
    {
        public TrainingMap Map;
        public bool Pass;
        public TrainMapReport Report;
        public bool Open;

        public TrainingReportData(TrainingMap map)
        {
            Map = map;
            Pass = false;
            Report = null;
            Open = false;
        }

        public void SetReport(TrainMapReport report)
        {
            Pass = true;
            Report = report;
        }

        /// <summary>
        /// 还原为初始状态
        /// </summary>
        public void Reset()
        {
            Pass = false;
            Report = null;
            Open = false;
        }
    }

    public class TrainBagItemData
    {
        public TrainItemData ItemData { get; } 
        public int Id { get; }

        public TrainBagItemData(TrainItemData data, int id)
        {
            ItemData = data;
            Id = id;
        }
    }

    public class TrainingRoadGroup
    {
        public Vector2Int GroupKey { set;get; }
        public List<Vector3> RoadGroupPosList { set; get; }
        public bool IsLock { set; get; }
        public bool IsNext { set; get; }
    }

    // public class TrainingMapPoint
    // {
    //     private TrainingManager mgr => GameDocument.Instance.TrainingManager;
    //     public TrainingPointType PointType => (TrainingPointType) CfgInfo.type;
    //     public int PointId => OriginCfg?.pointid ?? 0;
    //     public int MapId => OriginCfg?.mapid ?? 0;
    //     public bool IsChangePoint => OriginCfg.pointid != CfgInfo.pointid;
    //     
    //     public TrainingPoint CfgInfo { set; get; }
    //     public TrainingPoint OriginCfg => PointCfgData?.PointCfg;
    //     public bool IsPassPoint { set; get; }
    //     public bool IsNextPoint { set; get; }
    //     public int PassTimes { set; get; }
    //     public bool IsBossExtend { set; get; }
    //     public bool IsBranchWayHide { set; get; }
    //     public bool IsPlayAnimHitting { set; get; }
    //     public TrainingPointCfgData PointCfgData { set; get; }
    //     
    //     public TrainingMapPoint(int mapId,int pointId)
    //     { 
    //         PointCfgData = mgr.GetPointData(pointId, mapId);
    //         CfgInfo = OriginCfg;
    //         SetState();
    //     }
    //
    //     public void BranchWayHide()
    //     {
    //         IsBranchWayHide = true;
    //     }
    //     
    //     public void SetState()
    //     {
    //         SetChangePoint();
    //         SetPassState();
    //     }
    //     
    //     private void SetChangePoint()
    //     {
    //         int changePointId = mgr.GetChangedPointId(PointId);
    //         if (changePointId == 0)
    //         {
    //             return;
    //         }
    //
    //         var cfg = mgr.GetConfigPoint(MapId, changePointId);
    //         if (cfg == null)
    //         {
    //             Debug.LogError("变身失败 未找到pointId=" + changePointId);
    //         }
    //         else
    //         {
    //             CfgInfo = cfg;
    //         }
    //     }
    //     private void SetPassState()
    //     {
    //         PassTimes = mgr.GetPassPointTimes(PointId);
    //         IsPassPoint = mgr.IsCurrentPassPath(PointId);
    //         IsNextPoint = mgr.CanNextPoint(PointId);
    //         IsPlayAnimHitting = PointType.IsMonster() && mgr.IsChangeTimesLastPointId(PointId);
    //         
    //         switch (PointType)
    //         {
    //             case TrainingPointType.BloodBoss:
    //                 var maxTimes = CfgInfo.bloodmonster[1];
    //                 
    //                 if (IsPassPoint)
    //                 {
    //                     IsNextPoint = maxTimes <= 0 || (PassTimes >= 1 && PassTimes < maxTimes);
    //                     IsPassPoint = !(maxTimes <= 0) || maxTimes > 0 && PassTimes >= maxTimes;
    //                 }
    //                 break;
    //             case TrainingPointType.BossMonster:
    //                 if (!IsBossExtend)
    //                 {
    //                     IsPassPoint = PassTimes >= 1;
    //                     if (IsPlayAnimHitting)
    //                     {
    //                         IsPlayAnimHitting = PassTimes == 1;
    //                     }
    //                 }
    //                 else
    //                 {
    //                     IsPassPoint = PassTimes >= CfgInfo.fightmakeid.Count;
    //                     if (IsPlayAnimHitting)
    //                     {
    //                         IsPlayAnimHitting = PassTimes > 1;
    //                     }                        
    //                 }
    //                 if (!IsNextPoint)
    //                 {
    //                     IsNextPoint = PassTimes >= 1 && PassTimes < CfgInfo.fightmakeid.Count;
    //                 }
    //                 break;
    //         }
    //     }        
    // }
    
    public enum TrainingPointType
    {
        ///普通怪点
        NormalMonster = 0,
        ///精英怪
        AdvanceMonster = 1,
        ///boss怪
        BossMonster = 2,
        ///Buff点
        Buff = 3,
        ///助阵魔灵
        Pet = 4,
        ///宝箱
        Box = 5,
        ///空点
        Empty = 6,
        ///限时祝福卡商店
        WishShop = 7,
        ///祝福卡3选1
        WishCard = 8,
        ///福利商店
        WelfareShop = 9,
        ///Npc对话事件
        NpcEvent = 10,
        ///挑战BOSS以伤害换算积分
        BloodBoss = 11,
        ///分叉路口
        ForkRoad = 12,
    }

    public enum TrainingPointSayAction
    {
        None = 0,
        /// <summary>
        /// 1星触发
        /// </summary>
        Say1StarAction = 1,
        /// <summary>
        /// 2星触发
        /// </summary>
        Say2StarAction = 2,
        /// <summary>
        /// 3星触发
        /// </summary>
        Say3StarAction = 3,
        /// <summary>
        /// 通过羁绊变身触发
        /// </summary>
        ChangePointAction = 4,
    }
}