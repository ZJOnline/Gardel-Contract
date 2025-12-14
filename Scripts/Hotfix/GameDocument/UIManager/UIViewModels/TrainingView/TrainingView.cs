using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GameClass.UI;
using GPCommon;
using UnityEngine.Events;
using Random = UnityEngine.Random;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    [UIViewModel("TrainingView", EnumUIType.Page)]
    public partial class TrainingView : UIViewModelBase, IUILateUpdator,IRevertableUI
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Patrol;
        
        private TrainingManager mgr;
        private TrainingViewMapPoint mapPoint;
        
        // private Dictionary<int, TrainingViewPoint> createdPointDict = new Dictionary<int, TrainingViewPoint>();

        /// <summary>
        /// {高低位key:列表分支路线pointid}
        /// </summary>
        // private readonly Dictionary<Vector2Int, List<TrainingViewRoad>> createdRoadDict = new Dictionary<Vector2Int, List<TrainingViewRoad>>();

        public Transform PointParentTrans;
        public Transform RoadParentTrans;
        public GameObject EmptyGameObject;
        private bool isCreatedMap = false;
        private Vector2 maxPointPos;
        private Vector3 minNextLevelPointPos;
        public RectTransform ViewportRectTransform;
        private GameObjectPool objectPool;
        // private int curLevel;
        private int roleWalkToPointId;
        private bool isRoleWalkToBossPointId;
        private int curOpenMapIndex;
        /// <summary>
        /// 评分列表
        /// </summary>
        private List<TrainingRatePoint> ratePoints = new List<TrainingRatePoint>();

        /// <summary>
        /// 现存训练营mapid，不包含完成
        /// </summary>
        private List<int> openMapIds = new List<int>();
        private HashSet<int> nextPoints = new HashSet<int>();
        private Timer curCloseCdTimer;
        private Timer transferTimer;
        private float lastScrollTime;
        private bool isInitMapScene = true;

        private int[] wishCardsGrade = new int[3] { 0, 0, 0 };
        private bool isPlayAnimHitting;

        private TrainingPointReward TrainingPointReward;
        private HashSet<UIControllerBase> poolWillRelease = new HashSet<UIControllerBase>();
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            PointParentTrans = TrainingViewPoint.gameObject.transform.parent;
            RoadParentTrans = TrainingViewRoad.gameObject.transform.parent;
            
            mgr.InitConfig();
            mapPoint = new TrainingViewMapPoint(this);
                
            back_ButtonEx.onClick.AddListener(OnClickBack);
            PetBtn_ButtonEx.onClick.AddListener(OnClickPetTeam);
            BuffBtn_ButtonEx.onClick.AddListener(OnClickBuffList);
            ShopBtn_ButtonEx.onClick.AddListener(OnClickShop);
            BagBtn_ButtonEx.onClick.AddListener(OnClickBag);
            RankBtn_ButtonEx.onClick.AddListener(OnClickRank);
            LastLayerBtn_ButtonEx.onClick.AddListener(OnClickLastLayer);
            NextLayerBtn_ButtonEx.onClick.AddListener(OnClickNextLayer);
            ReportBtn_ButtonEx.onClick.AddListener(mgr.ShowTrainingReportAllView);
            RewardBtn_ButtonEx.onClick.AddListener(() => { GameDocument.Instance.UIManager.ShowUI<TrainingRewardView>(); });
            
            ScrollView_ScrollRect.onValueChanged.AddListener(OnScrollChanged);
            FlyScoreIcon.gameObject.SetActiveEx(false);
            
            TrainingViewPoint.gameObject.SetActiveEx(false);    
            TrainingViewRoad.gameObject.SetActiveEx(false);
            LinePoint.gameObject.SetActiveEx(false);
            LockVFX.gameObject.SetActiveEx(false);

            ViewportRectTransform = ViewportFix.transform as RectTransform;

            EmptyGameObject = new GameObject("[Create.EmptyGameObject]",typeof(RectTransform));
            EmptyGameObject.SetParent(PointParentTrans);
            EmptyGameObject.transform.localScale = Vector3.one;
            
            Timer_DelayAction(0.1f,() =>
            {
                mgr.BuffBtnPos = BuffBtn_ButtonEx.gameObject.transform.position;
                mgr.BagBtnPos = BagBtn_ButtonEx.gameObject.transform.position;
                mgr.TeamBtnPos = PetBtn_ButtonEx.gameObject.transform.position;
            });
            objectPool = GameObjectPool.CreateSetActivePool("TrainingView",gameObject.transform);
            UIPoolItem.GetPrfabNameFunc = OnUIPoolPrefab;
            UIPoolItem.gameObject.SetActive(false);
            
            RoleCtrl.OnRoleMoveComplete = OnRoleMoveComplete;
        }
        
        protected override void OnShow()
        {
            TrainingConst.START_POSY =
                (ScrollView_ScrollRect.content.sizeDelta.y -
                 TrainingConst.POINT_COLUMN_COUNT * (TrainingConst.POINT_COLUMN_SPACE + 30)) / 2 +
                TrainingConst.POINT_SIZE.y;
            isInitMapScene = true;
            
            mgr.OnTrainJoinCallback += OnTrainJoin;
            mgr.OnTrainGoing += OnTrainGoing;
            mgr.OnTrainAlertBuffData += OnTrainAlertBuffData;
            mgr.OnTrainEventReward += OnTrainEventReward;
            mgr.OnTrainAlertShop += OnTrainAlertShop;
            mgr.OnTrainNpcEvent += OnTrainNpcEvent;
            mgr.OnTrainPassPoint += OnTrainPassPoint;
            mgr.OnTrainChangedTimesPoint += OnTrainChangedTimesPoint;
            // mgr.OnTrainShopInfo += OnTrainShopInfo;
            // mgr.OnTrainAlertResetPoints += OnTrainAlertResetPoints;
            // mgr.OnTrainResetRet += OnTrainResetRet;
            mgr.OnReqWishCardBagSuccessfully += OnRefreshWishCardInfo;
            mgr.OnSelectWishCard += OnSelectWishCard;
            mgr.action_UPdateRankRewardRedPoint += OnUpdateRankRewardRedPoint;
            EventManager.Regist(HotfixEventId.FightResultByBattleSubType,OnEventFightResult);

            PatrolAwardFlyView.Open();
            SetOpenMapId(mgr.OpenMapId);
            OnTrainAlertBuffData();
            OnTrainNpcEvent();
            OnTrainJoin();
            CheckLayerBtn();
            // CheckAlertReset();
            // await Awaiters.NextFrame;
            CheckCloseCdTimer();
            CheckAllMapTimer();
            lastScrollTime = Time.time;

            OnRefreshWishCardInfo();
            OnUpdateRankRewardRedPoint();
        }

        private void OnScrollChanged(Vector2 pos)
        {
            if (Time.time - lastScrollTime < 0.1f)
            {
                return;
            }

            lastScrollTime = Time.time;
            UpdateViewportPointUI();
        }
        
        private void OnEventFightResult(object arg1, object arg2)
        {
            BattleSubTypeEnum battleSubType = (BattleSubTypeEnum)arg1;
            if (battleSubType != BattleSubTypeEnum.BsteTraining)
            {
                return;
            }
            PetFightSettleView.FightResult fightResult = (PetFightSettleView.FightResult)arg2;

            mgr.IsLoseGuide = fightResult != PetFightSettleView.FightResult.Win;
            // CheckLoseGuide();
        }

        private void UpdateViewportPointUI()
        {
            mapPoint.UpdateViewportMapPoint();
        }
        private void CheckLayerBtn()
        {
            if (openMapIds.Count < 2)
            {
                LastLayerBtn_ButtonEx.gameObject.SetActiveEx(false);
                NextLayerBtn_ButtonEx.gameObject.SetActiveEx(false);
                return;
            }
            LastLayerBtn_ButtonEx.gameObject.SetActiveEx(curOpenMapIndex - 1 >= 0);
            NextLayerBtn_ButtonEx.gameObject.SetActiveEx(curOpenMapIndex + 1 < mgr.OpenMapInfos.Count);
        }

        private void CheckAllMapTimer()
        {
            openMapIds.Clear();
            var now = CommonTools.ServerTime;
            for (int i = 0; i < mgr.OpenMapInfos.Count; i++)
            {
                var info = mgr.OpenMapInfos[i];
                if (info.EndDateTime - now > TimeSpan.Zero)
                {
                    openMapIds.Add(info.Info.MapId);
                    if (info.Info.MapId == mgr.OpenMapId)
                    {
                        curOpenMapIndex = i;
                    }
                }
            }
            CheckLayerBtn();
        }
        
        private void CheckCloseCdTimer()
        {
            CheckAllMapTimer();
            var info = mgr.GetOpenInfo(mgr.OpenMapId);

            bool isCdTime = false;
            DateTime now = CommonTools.ServerTime;
            if (info != null)
            {
                var cdTime = info.EndDateTime - now;
                if (cdTime > TimeSpan.Zero)
                {
                    CloseCdText_Text.color = cdTime.Days > 0 ? Color.green : Color.red;
                    CloseCdText_Text.text = cdTime.ToStr(ShowTimeType.AutoHMS);
                }
                else
                {
                    CurrentTimeout();
                    return;
                }
            }
            else
            {
                CurrentTimeout();
                return;                
            }
            
            if (curCloseCdTimer == null)
            {
                curCloseCdTimer = Timer_EndlessRepeat(1, CheckCloseCdTimer);
            }
        }
        
        private void CurrentTimeout()
        {
            curCloseCdTimer?.TryKill();
            curCloseCdTimer = null;

            MessageBox.Invoke(null, GameDocument.Instance.StrLib[16024], MessageBox.MessageBoxStyleFlag.BTN_OK,
                (it) => Hide());
        }
        
        private void SetRatePointData()
        {
            ratePoints.Clear();
            var cfg = LogicConfigManager.Instance.TrainingMap_mapid[mgr.OpenMapId];
            var rateChars = cfg.reportchars.Split(',');
            for (int i = cfg.reportcard.Count- 1; i >= 0; i--)
            {
                var score = cfg.reportcard[i];
                var s = rateChars[i];
                ratePoints.Add(new TrainingRatePoint(score,s));
            }
            //再加一个TrainingRatePoint，score值为当前层的所有点的积分总和，但不显示在进度条上
            int maxScore = mgr.GetCurrentTotalScore();
            if (maxScore > 0)
            {
                ratePoints.Add(new TrainingRatePoint(maxScore, rateChars[0]));//符号就用第一个，不显示anyway ;D
            }
        }

        private void ReqTrainingLayer(int index)
        {
            curOpenMapIndex = index;
            if (curOpenMapIndex < 0)
                curOpenMapIndex = 0;
            else if (curOpenMapIndex >= openMapIds.Count)
            {
                curOpenMapIndex = openMapIds.Count - 1;
            }      
            mgr.ReqTrainJoin(openMapIds[curOpenMapIndex]);
            CheckLayerBtn();
        }

        private void SetOpenMapId(int mapid)
        {
            for (int i = 0; i < mgr.OpenMapInfos.Count; i++)
            {
                if (mgr.OpenMapInfos[i].Info.MapId == mapid)
                {
                    curOpenMapIndex = i;                    
                    break;
                }
            }
            // SetOpenMap(curOpenMapIndex);
        }
        
        // public void SetOpenMap(int index)
        // {
        //     curOpenMapIndex = index;
        //     ReqTrainingLayer(curOpenMapIndex);
        // }

        #region 对象池

        public TrainingViewRoad PoolGetRoad()
        {
            // return UIPoolItem.CreateItem<TrainingViewRoad>(this, RoadParentTrans);
            var go = objectPool.Get(TrainingViewRoad.gameObject, RoadParentTrans);
            go.SetActiveEx(true);
            return go.GetController<TrainingViewRoad>(this);
        }

        // public UIEffectObject PoolGetUIEffect(string effectName, Transform parent)
        // {
        //     return CreateUIEffect(effectName, parent);
        // }
        //
        // public void PoolRemoveUIEffect(UIEffectObject effectObject)
        // {
        //     ReleaseUIEffect(effectObject);
        // }

        private string OnUIPoolPrefab(Type t, object obj)
        {
            if (t == typeof(TrainingViewPoint))
            {
                return UIControllerBase.AssetList.TrainingViewPoint;
            }
            if(t == typeof(TrainingViewRoad))
            {
                return UIControllerBase.AssetList.TrainingViewRoad;
            }

            return string.Empty;
        }
        
        public TrainingViewPoint PoolGetPoint()
        {
            // return UIPoolItem.CreateItem<TrainingViewPoint>(this, PointParentTrans);
            
            var go = objectPool.Get(TrainingViewPoint.gameObject, PointParentTrans);
            go.SetActiveEx(true);
            return go.GetController<TrainingViewPoint>(this);            
        }

        public TrainingPointReward PoolGetPointReward()
        {
            if (TrainingPointReward == null)
            {
                TrainingPointReward = CreateChildController<TrainingPointReward>(UIControllerBase.AssetList.TrainingPointReward,PointRewards.transform);
                TrainingPointReward.gameObject.SetActiveEx(false);
            }
            
            var go = objectPool.Get(TrainingPointReward.gameObject, PointRewards.transform);
            go.SetActiveEx(true);
            return go.GetController<TrainingPointReward>(this);
        }

        public void PoolWillRelease(UIControllerBase target)
        {
            poolWillRelease.Add(target);
        }
        
        public void PoolRelease(UIControllerBase target)
        {
            if (target == null)
            {
                return;
            }
            // UIPoolItem.ReleaseItem(target,this);
            objectPool.Release(target.gameObject);
        }
        #endregion

        private void OnClickBack()
        {
            Hide();
            curOpenMapIndex = -1;
        }
        private void OnClickRank()
        {
            // mgr.ReqTrainRank(OnTrainRank);
            //if (DebugConsole.HasSetup)
            //{
            //    var point = GetViewPoint(1070);
            //    point?.BloodBossScoreText_RollNumberText.SetNumber(mgr.TrainInfo.Jifen -= 300, null);
            //    mgr.LastBossShowScore = mgr.TrainInfo.Jifen;
            //    return;
            //}
            GameDocument.Instance.UIManager.ShowUI<TrainingRankView>().SetData(mgr.OpenMapId);
        }
        
        private void OnClickBag()
        {
            // mgr.ReqTrainAwardAll(OnTrainAwardAll);
            GameDocument.Instance.UIManager.ShowUI<TrainingBagView>();
        }

        private void OnClickShop()
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingViewShop>();
        }
        
        private void OnClickBuffList()
        {
            mgr.ReqWishCardBag(OnTrainWishCardBag);
            // mgr.ReqTrainBuffAll(OnTrainBuffAll);
        }

        private void OnClickLastLayer()
        {
            ReqTrainingLayer(curOpenMapIndex - 1);
        }

        private void OnClickNextLayer()
        {
            ReqTrainingLayer(curOpenMapIndex + 1);
        }
        private void OnTrainWishCardBag()
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingAllWishCardView>();
        }

        private void OnClickPetTeam()
        {
            mgr.SetNewPetRedPoint(false);
            GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(BattleSubTypeEnum.BsteTraining);
        }

        // private void OnTrainRank(List<TrainRankInfo> infos)
        // {
        //     
        // }
        
        // private void OnTrainBuffAll(List<int> buffIds)
        // {
        //     GameDocument.Instance.UIManager.ShowUI<TrainingBuffInfoView>().SetBuff(buffIds);
        // }

        // private void OnTrainAwardAll(List<RewardView> rewards)
        // {
        //     ShowAwardView.Invoke(rewards);
        // }
        // private void OnTrainShopInfo(SC_TrainShop msg)
        // {
        //     GameDocument.Instance.UIManager.ShowUI<TrainingViewShop>().SetData(msg.Item);
        // }

        #region 创建地图

        private int GetHighBit(int v)
        {
            return v >> 16;
        }

        private int GetLowBit(int v)
        {
            return v & 0xffff;
        }

        // private int GetHighLow(int high, int low)
        // {
        //     return high << 16 | low;
        // }
        //
        // private void GetBitStartAndEnd(int v,out int startId,out int endId)
        // {
        //     startId = v >> 16;
        //     endId = v & 0xffff;
        // }
        
        // private void CreateLine(int startId, int endId)
        // {
        //     // var key = GetHighLow(startId, endId);
        //     var key = new Vector2Int(startId, endId);
        //     if (createdRoadDict.ContainsKey(key))
        //     {
        //         return;
        //     }
        //
        //     // createdRoadDict[key] = true;
        //     var sCfg = mgr.GetConfigPoint(mgr.OpenMapId, startId);
        //     var eCfg = mgr.GetConfigPoint(mgr.OpenMapId, endId);
        //
        //     CreateRoad(key,sCfg.position, eCfg.position);
        // }
        //
        // private void CreateRoad(Vector2Int roadKey, List<int> startPos, List<int> endPos)
        // {
        //     if (startPos.Count != 2 || endPos.Count != 2)
        //     {
        //         Debug.LogError($"TrainingPoint.position {roadKey.x}、{roadKey.y} 坐标缺参数");
        //         return;
        //     }
        //
        //     Vector3 start = new Vector3(TrainingConst.START_POSX + startPos[0] * TrainingConst.POINT_ROW_SPACE,
        //         TrainingConst.START_POSY + (startPos[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);
        //     Vector3 end = new Vector3(TrainingConst.START_POSX + endPos[0] * TrainingConst.POINT_ROW_SPACE,
        //         TrainingConst.START_POSY + (endPos[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);            
        //     Vector3 v3Len = end - start;
        //     float s2eLen = v3Len.magnitude;
        //     float showLen = s2eLen - TrainingConst.POINT_SIZE.x;
        //     Vector3 dirNormal = v3Len.normalized;
        //     
        //     int roadCount = Mathf.FloorToInt(showLen / TrainingConst.ROAD_SIZE.x);
        //     float roadStartX = showLen % TrainingConst.ROAD_SIZE.x / 2 + TrainingConst.ROAD_SIZE.x / 2;
        //
        //     // start.x += roadStartX;
        //     start = start + dirNormal * (roadStartX + TrainingConst.POINT_SIZE.x / 2);
        //
        //     List<TrainingViewRoad> roads;
        //     if (!createdRoadDict.TryGetValue(roadKey, out roads))
        //     {
        //         roads = new List<TrainingViewRoad>();
        //         createdRoadDict.Add(roadKey,roads);
        //     }
        //     else
        //     {
        //         for (int i = 0; i < roads.Count; i++)
        //         {
        //             // roads[i].OnHide();
        //             PoolRelease(roads[i].gameObject);
        //         }
        //         roads.Clear();
        //     }
        //     
        //     for (int i = 0; i < roadCount; i++)
        //     {
        //         var road = PoolGetRoad();
        //         road.SetData(i,roadCount);
        //         // start.x += ROAD_SIZE.x;
        //         road.gameObject.transform.localPosition = start + i * dirNormal * TrainingConst.ROAD_SIZE.x;
        //         
        //         roads.Add(road);
        //     }
        // }
        
        // private void CreateLine(List<int> startPos,List<int> endPos)
        // {
        //     Vector3 start = new Vector3(START_POSX + startPos[0]*ROW_SPACE, START_POSY + startPos[1]*COLUMN_SPACE);
        //     Vector3 end = new Vector3(START_POSX + endPos[0]*ROW_SPACE, START_POSY + endPos[1]*COLUMN_SPACE);
        //     var go = GameObject.Instantiate(LinePoint.gameObject, LinePoint.gameObject.transform.parent);
        //     go.SetActiveEx(true);
        //     var rectTransform = go.transform as RectTransform;
        //     rectTransform.localPosition = start;
        //     var targetDir = end - start;
        //     var angle = Vector3.Angle(targetDir, Vector3.down);
        //     rectTransform.Rotate(Vector3.forward,angle);
        //     var length = Mathf.Abs(targetDir.magnitude);
        //     rectTransform.SetRectTransHeightSize(length);
        // }
        // private void CreatePointByCfg(TrainingPointCfgData pointData)
        // {
        //     var cfg = pointData.PointCfg;
        //     var trainingViewPoint = PoolGetPoint();            
        //     createdPointDict[cfg.pointid] = trainingViewPoint;
        //
        //     // var go = GameObject.Instantiate(TrainingViewPoint.gameObject, TrainingViewPoint.gameObject.transform.parent);
        //     // var rect = go.transform as RectTransform;
        //     var pos = new Vector3(TrainingConst.START_POSX + cfg.position[0] * TrainingConst.POINT_ROW_SPACE,
        //         TrainingConst.START_POSY + (cfg.position[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);
        //     trainingViewPoint.gameObject.transform.localPosition = pos;
        //
        //     maxPointPos.x = Mathf.Max(maxPointPos.x, pos.x);
        //     maxPointPos.y = Mathf.Max(maxPointPos.y, pos.y);
        //
        //     if (cfg.pointlevel > curLevel && minNextLevelPointPos.Equals(Vector3.zero))
        //     {
        //         minNextLevelPointPos = pos;
        //     }
        //
        //     trainingViewPoint.OnClickPoint += OnClickViewPoint;
        //     trainingViewPoint.OnCreateBossPoint = OnCreateBossViewPoint;
        //     trainingViewPoint.SetInfo(pointData);
        // }

        // public TrainingViewPoint CreateBossPointExtend(TrainingPointCfgData pointData)
        // {
        //     var cfg = pointData.PointCfg;
        //     if (createdPointDict.TryGetValue(TrainingManager.DYNAMIC_BOSS_POINT_ID + cfg.pointid, out TrainingViewPoint viewPoint))
        //     {
        //         PoolRelease(viewPoint.gameObject);
        //     }
        //     var trainingViewPoint = PoolGetPoint();            
        //     createdPointDict[TrainingManager.DYNAMIC_BOSS_POINT_ID + cfg.pointid] = trainingViewPoint;
        //
        //     trainingViewPoint.OnClickPoint += OnClickViewPoint;
        //     trainingViewPoint.OnCreateBossPoint = OnCreateBossViewPoint;            
        //     // var go = GameObject.Instantiate(TrainingViewPoint.gameObject, TrainingViewPoint.gameObject.transform.parent);
        //     trainingViewPoint.SetInfo(pointData,true);
        //     // var rect = go.transform as RectTransform;
        //     // var pos = new Vector3(START_POSX + cfg.position[0] * ROW_SPACE, START_POSY + (cfg.position[1] - 0) * COLUMN_SPACE);
        //     // trainingViewPoint.gameObject.transform.localPosition = pos;
        //
        //     // maxPointPos.x = Mathf.Max(maxPointPos.x, pos.x);
        //     // maxPointPos.y = Mathf.Max(maxPointPos.y, pos.y);
        //
        //     // if (cfg.pointlevel > curLevel && minNextLevelPointPos.Equals(Vector3.zero))
        //     // {
        //     //     minNextLevelPointPos = pos;
        //     // }            
        //     return trainingViewPoint;
        // }
        
        // private void CreatePoint(int id,int parentId=0)
        // {
        //     var pointData = mgr.GetPointData(id, mgr.OpenMapId);
        //     
        //     // var cfg = mgr.GetConfigPoint(mgr.OpenMapId, id);
        //     if (pointData.PointCfg.pointlevel > curLevel + 1)
        //     {
        //         return;
        //     }
        //     if (createdPointDict.ContainsKey(id))
        //     {
        //         var point = createdPointDict[id];
        //         var pos = point.gameObject.transform.localPosition;
        //         
        //         maxPointPos.x = Math.Max(maxPointPos.x, pos.x);
        //         maxPointPos.y = Math.Max(maxPointPos.y, pos.y);
        //         
        //         foreach (var pointId in pointData.PointCfg.childnode)
        //         {
        //             CreateLine(id, pointId);
        //             CreatePoint(pointId,id);
        //         }
        //         return;
        //     }
        //     
        //     CreatePointByCfg(pointData);
        //     
        //     foreach (var pointId in pointData.PointCfg.childnode)
        //     {
        //         CreateLine(id, pointId);
        //         CreatePoint(pointId,id);
        //     }
        // }
        
        // private void CreateMap()
        // {
        //     minNextLevelPointPos = Vector3.zero;
        //     maxPointPos = Vector2.zero;
        //     
        //     var startPoints = mgr.GetMapStartPoints(mgr.OpenMapId);
        //     foreach (var startPointId in startPoints)
        //     {
        //         CreatePoint(startPointId);
        //     }
        //
        //     if (minNextLevelPointPos.Equals(Vector3.zero))
        //     {
        //         ScrollView_ScrollRect.content.SetRectTransWidthSize(maxPointPos.x + TrainingConst.START_POSX);
        //         LockVFX.gameObject.SetActiveEx(false);
        //     }
        //     else
        //     {
        //         LockVFX.gameObject.SetActiveEx(true);
        //         ScrollView_ScrollRect.content.SetRectTransWidthSize(minNextLevelPointPos.x + TrainingConst.POINT_ROW_SPACE * 3);
        //         Vector3 pos = new Vector3(minNextLevelPointPos.x + 300, ScrollView_ScrollRect.content.rect.height / 2);
        //         LockVFX.gameObject.transform.localPosition = pos;
        //     }
        // }

        // private Vector3 GetPointPosition(List<int> position)
        // {
        //     var pos = new Vector3
        //     {
        //         x = TrainingConst.START_POSX + position[0] * TrainingConst.POINT_ROW_SPACE,
        //         y = TrainingConst.START_POSY + position[1] * TrainingConst.POINT_COLUMN_SPACE
        //     };
        //     return pos;
        // }
        
        public void SetScrollRectWidth(int width)
        {
            ScrollView_ScrollRect.content.SetRectTransWidthSize(width);
            LockVFX.gameObject.SetActiveEx(false);            
        }
        
        public TrainingViewPoint GetViewPoint(int pointId)
        {
            return mapPoint.GetViewPoint(pointId);
        }
        private void InitRolePosition()
        {
            var pointCfgData = mgr.GetPointData(mgr.MainRoleCurrentPointId);
            
            if (pointCfgData == null)
            {
                return;
            }
            
            EmptyGameObject.gameObject.transform.localPosition = pointCfgData.PointPos;
            MoveToScreenCenter(EmptyGameObject.gameObject.transform);
            
            RoleCtrl.LocalPosition = mapPoint.GetPosition(mgr.MainRoleCurrentPointId);
        }
        #endregion
        
        private void MainRoleMoveToPoint(int pointId, float duration=TrainingConst.MAIN_ROLE_MOVE_DURATION)
        {
            TrainingViewPoint point = GetViewPoint(pointId);
            if (point == null)
            {
                return;
            }
            
            RoleCtrl.WalkTo(mapPoint.GetPosition(mgr.MainRoleCurrentPointId, pointId),duration);
            // if (duration == 0)
            // {
            //     StartFlag.transform.localPosition = point.gameObject.transform.localPosition;
            //     OnCompletedMainRoleMove();
            // }
            // else
            // {
            //     mainRole.PlayWalk();
            //     StartFlag.transform.DOLocalMove(point.gameObject.transform.localPosition, duration)
            //         .OnComplete(OnCompletedMainRoleMove);
            // }

            MoveToScreenCenter(point.gameObject.transform, duration);            
            // MoveToScreenCenter(point.gameObject.transform, duration);            
        }

        private async void MailRoleTransfterToPoint(int pointId)
        {
            TrainingViewPoint point = GetViewPoint(pointId);
            if (point == null)
            {
                return;
            }
            transferTimer?.TryKill();
            var transferEffect1 = CreateUIEffect(UIEffectloader.ui_xlc_chuansong_001,TransferVFX.transform);
            transferEffect1.gameObject.transform.position = RoleCtrl.gameObject.transform.position; 
            
            RoleCtrl.TransferTo(mapPoint.GetPosition(pointId),1.3f);
            await Awaiters.Seconds(1.1f);
            
            var transferEffect2 = CreateUIEffect(UIEffectloader.ui_xlc_chuansong_001,TransferVFX.transform);
            transferEffect2.gameObject.transform.position = point.gameObject.transform.position;
            
            MoveToScreenCenter(point.gameObject.transform, 0.3f);
            await Awaiters.Seconds(2.5f);
            ReleaseUIEffect(transferEffect1);
            ReleaseUIEffect(transferEffect2);
        }
        
        void MoveToScreenCenter(Transform item, float time = 0, float delayTime = 0)
        {
            if (item == null)
                return;
            Vector3 localPos = MapContent.transform.ParentMoveByChildScreenCenter(item);
            localPos.y -= 35;
            localPos.x = Mathf.Round(localPos.x);//修正精度问题
            // RectTransform rectrans = MapContent.transform as RectTransform;
            if (time == 0)
            {
                MapContent.transform.localPosition = localPos;
                return;
            }

            MapContent.transform.DOLocalMove(localPos, time).SetDelay(delayTime);
        }

        // private void ClearMap()
        // {
        //     mapPoint.ClearMap();
        //     foreach (var pointView in createdPointDict)
        //     {
        //         PoolRelease(pointView.Value.gameObject);
        //     }
        //     createdPointDict.Clear();   
        //     
        //     foreach (var road in createdRoadDict)
        //     {
        //         for (int i = 0; i < road.Value.Count; i++)
        //         {
        //             PoolRelease(road.Value[i].gameObject);
        //             // road.Value[i].OnHide();
        //         }
        //     }      
        //     
        //     createdRoadDict.Clear();
        //     mgr.RequestOpenMapId = 0;
        // }


        public void FlyScoreAnim(int fromPointId)
        {
            var point = mapPoint.GetViewPoint(fromPointId);
            if (point == null || mgr.LastShowScore == mgr.TrainInfo.Jifen)
            {
                return;
            }
            
            FlyScoreIcon.gameObject.SetActiveEx(true);
            FlyScoreIcon.transform.position = point.ClickBtn_ButtonEx.transform.position;
            FlyScoreIcon.transform.DOMove(ScoreImage.transform.position, 1).OnComplete(OnScoreFlyAnimComplete);
        }

        private void OnScoreFlyAnimComplete()
        {
            ScoreText_Animation.Play();
            SetScore(mgr.TrainInfo.Jifen);            
            FlyScoreIcon.gameObject.SetActiveEx(false);
        }
        
        private string OnScoreFormatFunc(long arg)
        {
            return "x" + arg;
        }

        private void SetScore(int score,bool isRoll=true)
        {
            mgr.LastShowScore = score;
            ScoreText_RollNumberText.IsPlayRoll = isRoll;
            
            if (!isRoll)
            {
                ScoreText_RollNumberText.SetNumber(score, OnScoreFormatFunc);
                return;
            }
            ScoreText_RollNumberText.SetNumber(score, OnScoreFormatFunc);
        }
        
        #region 成功回调消息
        private void OnTrainJoin()
        {
            bool isReload = mgr.MainRoleMapId != mgr.OpenMapId || isInitMapScene;
            bool isUnlockLevel = mapPoint.CurLevel != mgr.TrainInfo.CurLevel;
            if (mgr.MainRoleMapId != mgr.OpenMapId)
            {
                mgr.MainRoleCurrentPointId = 0;
            }

            if (isUnlockLevel || isReload)
            {
                mgr.MainRoleCurrentPointId =
                    mgr.MainRoleCurrentPointId == 0 ? mgr.TrainInfo.CurrPos : mgr.MainRoleCurrentPointId;

                mapPoint.CurLevel = mgr.TrainInfo.CurLevel;
                mgr.MainRoleMapId = mgr.OpenMapId;
                mapPoint.CreateMap();
            }

            // if (curLevel != mgr.TrainInfo.CurLevel || isChangeMap)
            // {
            //     mgr.MainRoleMapId = mgr.OpenMapId;
            //     curLevel = mgr.TrainInfo.CurLevel;
            //
            //     if (isChangeMap) ClearMap();
            //     CreateMap();
            //     mapPoint.CreateMap();
            // }

            if (isReload)
            {
                SetRatePointData();
                PointAndProgressPanel.InitAwards<TrainingRatePoint, TrainingRatePointItem>(
                    mgr.TrainInfo.Jifen,ratePoints);
                mapPoint.RefreshPointStatus();
            }
            else if (PointAndProgressPanel.PointValue != mgr.TrainInfo.Jifen)
            {
                PointAndProgressPanel.UpdateView<TrainingRatePoint, TrainingRatePointItem>(
                    mgr.TrainInfo.Jifen,ratePoints);
            }
            
            // if (isChangeMap)
            // {
            //     InitRolePosition();
            // }
            
            if (mgr.MainRoleCurrentPointId == mgr.TrainInfo.CurrPos) //boss点列表
            {
                var bossPointIds = mgr.GetNextBossPointIds(mgr.TrainInfo.CurrPos);
                if (bossPointIds!=null)
                {
                    for (int i = 0; i < bossPointIds.Count; i++)
                    {
                        var bossId = bossPointIds[i];
                        var bossView = GetViewPoint(bossId);
                        if (!bossView?.IsPassPoint ?? false)
                        {
                            bossView.ReadyStarAction();
                        }
                    }
                }
            }

            CheckEventReward();
            CheckBranchWayMsgTips();
            if (mgr.RequestOpenMapId != 0)
            {
                SetScore(mgr.TrainInfo.Jifen,false);
                //自动打开奖励预览界面
                GameDocument.Instance.UIManager.ShowUI<TrainingRewardView>();
            }
            
            isInitMapScene = false;
            AfterUpdatePoint(isUnlockLevel,isReload);

            //排行 => 超越玩家的比率
            float playerBeyoundData = GetPlayerBeyondData(mgr.TrainInfo.PlayerRank);
            if (playerBeyoundData < 100f)
            {
                //返回100的时候就不计算小数了，float类型的坑
                playerBeyoundData = (float)(playerBeyoundData - playerBeyoundData % 0.1);//保留一位小数
            }
            SurpassText_LocalizationText.text = String.Format(GameDocument.Instance.StrLib[200036], (playerBeyoundData + "%").SetColor(Color.green));
        }
        
        private void AfterUpdatePoint(bool isUnlockLevel, bool isReload)
        {
            if (isUnlockLevel || isReload)
            {
                var pointCfgData = mgr.GetPointData(mgr.MainRoleCurrentPointId);

                if (pointCfgData == null)
                {
                    return;
                }
                
                RoleCtrl.LocalPosition = pointCfgData.PointPos;
                MoveToScreenCenter(RoleCtrl.gameObject.transform);
                // InitRolePosition();
                UpdateViewportPointUI();
                RoleCtrl.LocalPosition = mapPoint.GetPosition(mgr.MainRoleCurrentPointId);
                // MoveToScreenCenter(RoleCtrl.gameObject.transform);
                Timer_DelayAction(0.05f,UpdateViewportPointUI);
            }

            mapPoint.BranchWay();
            CheckLastPassPointId();            
        }
        private void OnTrainGoing()
        {
            // RefreshStartFlag();
        }
        private async void OnTrainAlertBuffData()
        {
            if (mgr.LastTrainAlertBuff == null)
            {
                return;
            }
            await Awaiters.Until(IsCurrentShowingResultUI);
            if (mgr.LastTrainAlertBuff == null)
            {
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<TrainingViewSelectBuff>().SetData(mgr.LastTrainAlertBuff.BuffIds.ToList());
            // mgr.LastTrainAlertBuff = null;
        }

        private async void OnTrainEventReward()
        {
            await Awaiters.Until(() =>
            {
                return IsCurrentShowingResultUI() &&
                       GameDocument.Instance.UIManager.GetUIViewShowing<TrainingEventTipView>() == null;
            });
            CheckEventReward();
        }

        private void OnTrainAlertShop(SC_TrainAlterItem msg)
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingViewTempShop>().SetData(msg);
        }

        private void OnTrainNpcEvent()
        {
            if (mgr.LastTrainNpcEventId == -1)
            {
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<TrainingNpcEventTipsView>().SetData(mgr.LastTrainNpcEventId);
            mgr.LastTrainNpcEventId = -1;
        }

        private void OnTrainPassPoint(int pointId)
        {
            
        }

        private void OnTrainChangedTimesPoint(int pointId)
        {
            
        }
        #endregion

        public void CheckEventReward()
        {
            var evtId = mgr.CheckCacheEventRewardId();
            if (evtId == 0)
            {
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<TrainingEventTipView>().SetData(evtId);
        }

        private void CheckBranchWayMsgTips()
        {
            if (!mgr.IsBranchCrossroad(mgr.TrainInfo.CurrPos))
            {
                return;
            }

            var selectPointId = mgr.GetBranchSelectWay(mgr.TrainInfo.CurrPos);
            if (selectPointId > 0)
            {
                return;
            }
            
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], 
                GameDocument.Instance.StrLib[9444],
                MessageBox.MessageBoxStyleFlag.BTN_OK, 
                null,
                GameDocument.Instance.StrLib[1]);
        }
        
        private async void CheckChangedPointScreenMove()
        {
            var pointData = mgr.GetPointData(mgr.PassPointId);
            if (pointData == null || pointData.CpPointId == 0 || mgr.IsCurrentPassPath(pointData.CpPointId) ||
                mgr.GetChangedPointId(pointData.CpPointId) == 0)
            {
                return;
            }

            await Awaiters.Until(IsPopupUI);
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
                return;

            ScreenMoveToPoint(pointData.CpPointId,0.5f);

            await Awaiters.Seconds(2.5f);
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
                return;

            MoveToScreenCenter(RoleCtrl.gameObject.transform, 0.5f);
        }
        
        private async void CheckLastPassPointId()
        {
            if (!mgr.IsChangeTimesLastPointId())
            {
                if (!isPlayAnimHitting)
                {
                    SetScore(mgr.TrainInfo.Jifen,false);
                }
                // mgr.LastPassPointId = 0;
                return;
            }

            CheckChangedPointScreenMove();
            var pointView = GetViewPoint(mgr.LastPassPointId);
            if (!pointView?.PointType.IsMonster() ?? true)
            {
                mapPoint.RefreshPointStatus();
                // if (pointView.PointType == TrainingPointType.Buff)
                // {
                //     
                // }
                mgr.LastPassPointId = 0;
                return;
            }
            
            SetScore(mgr.LastShowScore,false);
            if (pointView.PointType == TrainingPointType.BloodBoss)
            {
                pointView.BossRollScore(mgr.LastBossShowScore, false);
            }
            
            isPlayAnimHitting = true;
            mgr.LastPassPointId = 0;
            
            await Awaiters.Seconds(0.1f);
            await Awaiters.Until(IsPopupUI);
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
                return;
            pointView.PlayHitAnim();
            await Awaiters.Seconds(1.1f);
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
                return;
            isPlayAnimHitting = false;
            FlyScoreAnim(mgr.MainRoleCurrentPointId);
            RoleCtrl.WalkTo(mapPoint.GetPosition(mgr.MainRoleCurrentPointId),0.5f);
            mapPoint.RefreshPointStatus();
            // RefreshPointStatus();
        }
        
        private bool IsCurrentShowingResultUI()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewShowing<PetFightSettleView>();
            return view == null;            
        }

        private bool IsPopupUI()
        {
            UIObject view = GameDocument.Instance.UIManager.GetUIViewShowing<PetFightSettleView>();

            if (view == null)
            {
                view = GameDocument.Instance.UIManager.GetUIViewShowing<TrainingViewSelectBuff>();
            }

            if (view == null)
            {
                view = GameDocument.Instance.UIManager.GetUIViewShowing<TrainingEventTipView>();
            }
            return view == null;
        }
        
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.FightResultByBattleSubType,OnEventFightResult);
            
            mgr.OnTrainJoinCallback -= OnTrainJoin;
            mgr.OnTrainGoing -= OnTrainGoing;
            mgr.OnTrainAlertBuffData -= OnTrainAlertBuffData;
            mgr.OnTrainEventReward -= OnTrainEventReward;
            mgr.OnTrainAlertShop -= OnTrainAlertShop;
            mgr.OnTrainNpcEvent -= OnTrainNpcEvent;
            mgr.OnTrainPassPoint -= OnTrainPassPoint;
            mgr.OnTrainChangedTimesPoint -= OnTrainChangedTimesPoint;
            // mgr.OnTrainShopInfo -= OnTrainShopInfo;
            // mgr.OnTrainAlertResetPoints -= OnTrainAlertResetPoints;
            // mgr.OnTrainResetRet -= OnTrainResetRet;

            // mgr.TrainAlertResetMsg = null;
            mgr.OnReqWishCardBagSuccessfully -= OnRefreshWishCardInfo;
            mgr.OnSelectWishCard -= OnSelectWishCard;
            mgr.action_UPdateRankRewardRedPoint -= OnUpdateRankRewardRedPoint;
            curCloseCdTimer?.TryKill();
            curCloseCdTimer = null;
            isPlayAnimHitting = false;
            // foreach (var roads in createdRoadDict)
            // {
            //     for (int i = 0; i < roads.Value.Count; i++)
            //     {
            //         roads.Value[i].OnHide();
            //     }
            // }
            
            PatrolAwardFlyView.Close();
        }

        // protected override void OnDispose()
        // {
        //     createdPointDict.Clear();
        //     createdRoadDict.Clear();
        // }

        public void OnClickViewPoint(TrainingViewPoint pointView)
        {
            if (RoleCtrl.IsMoving() || isPlayAnimHitting)
            {
                return;
            }

            var pointId = pointView.PointId;
            // var isPass = mgr.IsCurrentPassPath(pointId);
            // var isNext = mgr.CanNextPoint(pointId);
            // if (!(pointView.IsPassPoint|| (!pointView.IsPassPoint && pointView.IsBossExtend)|| isNext))
            // {
            //     TipsView.ShowTipsView(9412);
            //     return;
            // }
            // if (pointId == mgr.MainRoleCurrentPointId)
            // {
            //     return;
            // }
            if (mgr.MainRoleCurrentPointId == pointId)
            {
                // var point = GetViewPoint(mgr.MainRoleCurrentPointId);
                // if (point == null)
                // {
                //     return;
                // }
                pointView.Execute();
                return;
            }
            
            var bossInfo = mgr.GetBloodBossInfo(pointId);
            if (bossInfo != null)
            {
                mgr.LastBossShowScore = bossInfo.Jifen;
            }
            else
            {
                mgr.LastBossShowScore = 0;
            }
            
            roleWalkToPointId = pointId;
            isRoleWalkToBossPointId = pointView.IsBossExtend;
            var pointData = mgr.GetPointData(pointId);
            if (pointData.IsNearPointId(mgr.MainRoleCurrentPointId))
            {
                RoleWalkTo(pointId);
            }
            else
            {
                RoleTransferTo(pointId);
            }
            if (!pointView.IsPassPoint && pointView.PointType == TrainingPointType.BossMonster)
            {
                pointView.PlayActionAnim(TrainingPointSayAction.Say1StarAction);
            }
            
            // mainRoleLastPointId
            // mainRole.gameObject.transform.DOMove()
        }

        // public void OnCreateBossViewPoint(TrainingViewPoint pointView)
        // {
        //     pointView.BossPointView = CreateBossPointExtend(pointView.PointCfgData);
        // }
        
        private void RoleWalkTo(int pointId)
        {
            MainRoleMoveToPoint(pointId);
        }
        private void RoleTransferTo(int pointId)
        {
            MailRoleTransfterToPoint(pointId);
        }
        private void OnRoleMoveComplete(bool isTransfer)
        {
            if (roleWalkToPointId == 0)
            {
                return;
            }
            mgr.MainRoleCurrentPointId = roleWalkToPointId;
            var point = GetViewPoint(roleWalkToPointId);
            if (point == null)
            {
                return;
            }

            if (isRoleWalkToBossPointId && point.BossPointView != null)
            {
                point.BossPointView.Execute();
            }
            else
            {
                point.Execute();
            }

            roleWalkToPointId = 0;
            isRoleWalkToBossPointId = false;
            // MoveToScreenCenter(point.gameObject.transform, 0.2f);
        }

        /// <summary>
        /// 镜头移动到某个pointid
        /// </summary>
        /// <param name="pointId">点位id</param>
        /// <param name="duration">移动持续时间(秒)</param>
        public async void ScreenMoveToPoint(int pointId, float duration)
        {
            var pointCfgData = mgr.GetPointData(pointId);
            // TrainingViewPoint point = GetViewPoint(pointId);
            if (pointCfgData == null)
            {
                return;
            }

            EmptyGameObject.transform.localPosition = pointCfgData.PointPos;
            MoveToScreenCenter(EmptyGameObject.transform, duration);
            await Awaiters.Seconds(duration);
        }

        private void AddWishCardGrade(int grade)
        {
            switch (grade)
            {
                case 1:
                    wishCardsGrade[0]++;
                    break;
                case 2:
                    wishCardsGrade[1]++;
                    break;
                default:
                    wishCardsGrade[2]++;
                    break;
            }            
        }
        public void RevertUI()
        {
            mgr.ReqTrainJoin(mgr.OpenMapId);
        }

        /// <summary>
        /// 更新训练营主界面buff卡信息
        /// </summary>
        private void OnRefreshWishCardInfo()
        {
            if (mgr.TrainWishCards == null)
            {
                return;
            }
            IList<int> wishCards = mgr.TrainWishCards;

            //重置卡片信息
            for (int i = 0; i < wishCardsGrade.Length; i++)
            {
                wishCardsGrade[i] = 0;
            }
            //查询卡片信息
            for (int i = 0; i < wishCards.Count; i++)
            {
                var trainingLuckConfig = LogicConfigManager.Instance.TrainingLuck_id[wishCards[i]];
                AddWishCardGrade(trainingLuckConfig.grade);
            }
            //设置卡片信息
            //数组QualityTexts_Text存放的品质从大到小
            for (int j = QualityTexts_Text.Count - 1; j >= 0; j--)
            {
                QualityTexts_Text[j].text = $"x{wishCardsGrade[wishCardsGrade.Length - 1 - j]}";
            }
        }
        /// <summary>
        /// 过关后选择wishCard后的回调，更新训练营主界面wishCard信息
        /// </summary>
        /// <param name="cardId"></param>
        private void OnSelectWishCard(int cardId)
        {
            if (cardId <= 0) return;
            int grade = LogicConfigManager.Instance.TrainingLuck_id[cardId].grade;
            AddWishCardGrade(grade);
            for (int j = QualityTexts_Text.Count - 1; j >= 0; j--)
            {
                QualityTexts_Text[j].text = $"x{wishCardsGrade[wishCardsGrade.Length - 1 - j]}";
            }
        }

        /// <summary>
        /// 根据玩家排名获取超越多少玩家的数据（客户端假数据）
        /// </summary>
        /// <param name="rank"></param>
        /// <returns></returns>
        private float GetPlayerBeyondData(int rank)
        {
            if (rank < 0)
            {
                Debug.LogWarning($"玩家 rank 排名为 {rank}");
                return -1;
            }

            List<List<int>> randomSeeds = mgr.GetCurrentMapCfg().rankplayerbeyonddata;

            //检查玩家是否上榜
            List<int> lastSeed = randomSeeds[randomSeeds.Count - 1];
            bool onRank = false;//是否上榜
            if (lastSeed != null && rank > 0)
            {
                onRank = rank <= lastSeed[1];
            }

            if (onRank)
            {
                //玩家上榜，直接取 randomSeeds 的数据来算

                //检查玩家排名在哪个 randomSeed 区间中
                for (int i = 0, count = randomSeeds.Count; i < count; i++)
                {
                    List<int> currentSeed = randomSeeds[i];
                    if (currentSeed[0] <= rank && currentSeed[1] >= rank)
                    {
                        return Random.Range((float)currentSeed[2], (float)currentSeed[3]) / 10;
                    }
                }
            }
            else
            {
                //玩家未上榜，三种情况 1：玩家处于1阶段 2：处于2阶段 3：大于2阶段

                int currentLevel = mgr.TrainInfo.CurLevel;
                var passedPoints = mgr.TrainInfo.GoNum;//已通过的点
                if (passedPoints.count == 1)
                {
                    //刚开始训练场，即只通过一个点，特殊处理
                    return 0;
                }
                float result = 0;
                if (currentLevel == 1)
                {
                    int firstLevelMaxPoint = mgr.GetPointCountByLevel(1);//当前层第一阶段的点的总个数
                    List<int> levelSeed = mgr.GetCurrentMapCfg().unrankplayerbeyonddata1;
                    float valuePerPoint = (float)levelSeed[1] / firstLevelMaxPoint;//每个点平均分到的进度
                    result = valuePerPoint * passedPoints.count;
                    return result / 10;
                }
                else if (currentLevel == 2)
                {
                    int firstLevelMaxPoint = mgr.GetPointCountByLevel(1);//当前层第一阶段的点的总个数
                    int secondLevelMaxPoint = mgr.GetPointCountByLevel(2);//第二阶段

                    int firstPassedCount = mgr.GetPassedPointCountByLevel(1);//已通过的第一阶段的点的个数
                    int secondPassedCount = mgr.GetPassedPointCountByLevel(2);//第二阶段

                    List<int> levelSeed = mgr.GetCurrentMapCfg().unrankplayerbeyonddata1;
                    float valuePerFirstPoint = levelSeed[1] / firstLevelMaxPoint;//一阶段每个点平均分到的进度
                    float valuePerSecondPoint = (levelSeed[3] - levelSeed[1]) / secondLevelMaxPoint;//二阶段每个点平均分到的进度

                    result = valuePerFirstPoint * firstPassedCount + valuePerSecondPoint * secondPassedCount;
                    return result / 10;
                }
                else if (currentLevel >= 3)
                {
                    List<int> levelSeed = mgr.GetCurrentMapCfg().unrankplayerbeyonddata2;
                    //本次登录第一次到三阶段以上且未上榜，则先定为区间最小值；后续在区间中取随机值（新的值不能小于旧的值，若随机到小于的值则此次不更新）
                    float currentFakeData = mgr.fakePlayerBeyondData;
                    if ((int)currentFakeData == -1)
                    {
                        result = levelSeed[0];
                        return result / 10;
                    }
                    else
                    {
                        float temp = Random.Range(currentFakeData, levelSeed[1]);
                        if (temp > currentFakeData)
                        {
                            currentFakeData = temp;
                            return currentFakeData / 10;
                        }
                        else
                        {
                            return currentFakeData / 10;
                        }
                    }
                }
            }
            return -1;
        }

        private void OnUpdateRankRewardRedPoint()
        {
            RankRedPoint.gameObject.SetActive(mgr.ShowRedPoint);
        }

        private void PoolWillReleaseAll()
        {
            if (poolWillRelease.Count == 0)
            {
                return;
            }
            foreach (var ctrl in poolWillRelease)
            {
                PoolRelease(ctrl);
            }
            poolWillRelease.Clear();            
        }

        public void OnLateUpdate()
        {
            PoolWillReleaseAll();
        }
    }
}
