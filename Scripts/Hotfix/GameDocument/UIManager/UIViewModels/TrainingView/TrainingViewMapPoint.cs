using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    // public class TrainingMapInfo
    // {
    //     public Vector3 MinNextLevelPointPos { set; get; }
    //     public Vector3 MaxPointPos { set; get; }
    // }
    
    public class TrainingViewMapPoint
    {
        private TrainingView mainView;
        private TrainingManager mgr;
        public int CurLevel { set; get; }
        public Vector3 MINNextLevelPointPos;
        public Vector2 MAXPointPos;
        private readonly Dictionary<int, TrainingViewPoint> createdPointDict = new Dictionary<int, TrainingViewPoint>();
        /// <summary>
        /// {x:startid,y:endid.}
        /// </summary>
        private readonly Dictionary<Vector2Int, List<TrainingViewRoad>> createdRoadDict = new Dictionary<Vector2Int, List<TrainingViewRoad>>();

        private readonly HashSet<Vector2Int> createRoadList = new HashSet<Vector2Int>();
        private readonly List<TrainingPointCfgData> createPointList = new List<TrainingPointCfgData>();
        private readonly Dictionary<int, bool> createPointDict = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> branchWayPointDict = new Dictionary<int, bool>();
        private HashSet<int> nextPoints = new HashSet<int>();
        private bool isChangedPoint = false;
        public TrainingViewMapPoint(TrainingView view)
        {
            mainView = view;
            mgr = GameDocument.Instance.TrainingManager;
        }

        public void Reset()
        {
            CurLevel = 0;
            
        }
        
        private void AddRoadLine(int startId, int endId)
        {
            var key = new Vector2Int(startId, endId);
            createRoadList.Add(key);
        }
        
        private void AddPoint(int id)
        {
            if (createPointDict.ContainsKey(id))
            {
                return;
            }
            var pointData = mgr.GetPointData(id);
            var pos = pointData.PointPos;
            
            if (pointData.PointCfg.pointlevel > CurLevel && MINNextLevelPointPos == Vector3.zero)
            {
                MINNextLevelPointPos = pos;
            }
            
            if (pointData.PointCfg.pointlevel > CurLevel + 1)
            {
                return;
            }
            
            createPointList.Add(pointData);
            createPointDict.Add(id,true);
            MAXPointPos.x = Mathf.Max(MAXPointPos.x, pos.x);
            MAXPointPos.y = Mathf.Max(MAXPointPos.y, pos.y);

            var childNode = pointData.PointCfg.childnode;
            for (int i = 0; i < childNode.Count; i++)
            {
                var pointId = childNode[i];
                AddRoadLine(id, pointId);
                AddPoint(pointId);                
            }
        }
        
        public void CreateMap()
        {
            ClearMap();
            var startPoints = mgr.GetMapStartPoints(mgr.OpenMapId);
            foreach (var startPointId in startPoints)
            {
                AddPoint(startPointId);
            }
            CreateUnlockMap();
        }

        private void CreatePointView(TrainingPointCfgData pointCfgData)
        {
            if (!IsScreenContain(pointCfgData.PointPos) || branchWayPointDict.ContainsKey(pointCfgData.PointId))
            {
                RemovePointView(pointCfgData.PointId);
                return;
            }
            
            if (createdPointDict.TryGetValue(pointCfgData.PointId,out TrainingViewPoint viewPoint))
            {
                return;
            }

            isChangedPoint = true;
            
            var trainingViewPoint = mainView.PoolGetPoint();            
            createdPointDict[pointCfgData.PointCfg.pointid] = trainingViewPoint;
            
            trainingViewPoint.gameObject.transform.localPosition = pointCfgData.PointPos;
            
            trainingViewPoint.OnClickPoint = mainView.OnClickViewPoint;
            trainingViewPoint.OnCreateBossPoint = OnCreateBossViewPoint;
            trainingViewPoint.MainView = mainView;
            trainingViewPoint.SetInfo(pointCfgData);            
        }

        private void RemoveRoadGroupView(Vector2Int v)
        {
            if (!createdRoadDict.TryGetValue(v,out List<TrainingViewRoad> roads))
            {
                return;
            }

            for (int i = 0; i < roads.Count; i++)
            {
                var road = roads[i];
                mainView.PoolRelease(road);
            }
            roads.Clear();
            createdRoadDict.Remove(v);
        }
        private void RemovePointView(int pointId)
        {
            if (!createdPointDict.TryGetValue(pointId,out TrainingViewPoint viewPoint))
            {
                return;
            }          

            if (viewPoint.BossPointView != null)
            {
                // Debug.Log($"[Training] RemovePointView {pointId},{viewPoint.BossPointView.PointId},{GetBossExtendId(pointId)}");
                
                mainView.PoolRelease(viewPoint.BossPointView);
                createdPointDict.Remove(GetBossExtendId(pointId));
                viewPoint.BossPointView = null;
                
            }
            
            mainView.PoolRelease(viewPoint);
            createdPointDict.Remove(pointId);            
        }
        
        public void UpdateViewportMapPoint()
        {
            isChangedPoint = false;
            for (int i = 0; i < createPointList.Count; i++)
            {
                CreatePointView(createPointList[i]);
            }
            
            CreateMapRoad();

            if (isChangedPoint)
            {
                RefreshPointStatus(true);
            }
        }
        
        public TrainingViewPoint GetViewPoint(int pointId)
        {
            TrainingViewPoint point;
            if (createdPointDict.TryGetValue(pointId, out point))
            {
                return point;
            }

            return null;
        }
        
        private TrainingRoadGroup GetRoadGroupInfo(Vector2Int groupKey)
        {
            TrainingRoadGroup roadGroup = new TrainingRoadGroup()
            {
                GroupKey = groupKey,
                RoadGroupPosList = new List<Vector3>()
            };
            var startPos = mgr.GetPointData(groupKey.x).PointCfg.position;
            var endPos = mgr.GetPointData(groupKey.y).PointCfg.position;
            if (startPos.Count != 2 || endPos.Count != 2)
            {
                Debug.LogError($"TrainingPoint.position {groupKey.x}、{groupKey.y} 坐标缺参数");
                return null;
            }

            GetRoadGroupList(startPos, endPos, roadGroup.RoadGroupPosList);
            return roadGroup;
        }
        private void GetRoadGroupList(List<int> startPos, List<int> endPos, List<Vector3> outPos)
        {
            Vector3 start = new Vector3(TrainingConst.START_POSX + startPos[0] * TrainingConst.POINT_ROW_SPACE,
                TrainingConst.START_POSY + (startPos[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);
            Vector3 end = new Vector3(TrainingConst.START_POSX + endPos[0] * TrainingConst.POINT_ROW_SPACE,
                TrainingConst.START_POSY + (endPos[1] - 0) * TrainingConst.POINT_COLUMN_SPACE);            
            Vector3 v3Len = end - start;
            float s2eLen = v3Len.magnitude;
            float showLen = s2eLen - TrainingConst.POINT_SIZE.x;
            Vector3 dirNormal = v3Len.normalized;
            
            int roadCount = Mathf.FloorToInt(showLen / TrainingConst.ROAD_SIZE.x);
            float roadStartX = showLen % TrainingConst.ROAD_SIZE.x / 2 + TrainingConst.ROAD_SIZE.x / 2;
            
            start = start + dirNormal * (roadStartX + TrainingConst.POINT_SIZE.x / 2);
            
            for (int i = 0; i < roadCount; i++)
            {
                Vector3 localPos = start + i * dirNormal * TrainingConst.ROAD_SIZE.x;
                outPos.Add(localPos);
            }            
        }

        private bool IsRoadGroupContain(Vector3 startPos,Vector3 endPos)
        {
            return IsScreenContain(startPos) || IsScreenContain(endPos);
        }

        private bool IsBranchHideRoadGroup(Vector2Int v)
        {
            return branchWayPointDict.ContainsKey(v.x) || branchWayPointDict.ContainsKey(v.y);
        }
        
        private void CreateRoadView(TrainingRoadGroup group)
        {
            List<TrainingViewRoad> roads = new List<TrainingViewRoad>();
            createdRoadDict.Add(group.GroupKey,roads);
            Vector3 pos;
            for (int i = 0; i < group.RoadGroupPosList.Count; i++)
            {
                pos = group.RoadGroupPosList[i];
                
                var road = mainView.PoolGetRoad();
                road.SetData(group,i);
                road.gameObject.transform.localPosition = pos;
            
                roads.Add(road);
            }
        }
        
        private void CreateRoadGroupView(Vector2Int v)
        {
            if (IsBranchHideRoadGroup(v))
            {
                return;
            }
            
            bool inViewport = false;
            if (createdRoadDict.TryGetValue(v, out List<TrainingViewRoad> roads))
            {
                inViewport = IsRoadGroupContain(roads[0].gameObject.transform.localPosition,
                    roads[roads.Count - 1].gameObject.transform.localPosition);
                
                if (inViewport == false)
                {
                    RemoveRoadGroupView(v);
                }                
                return;
            }

            var groupInfo = GetRoadGroupInfo(v);
            if (groupInfo.RoadGroupPosList.Count == 0) return;
            
            inViewport = IsRoadGroupContain(groupInfo.RoadGroupPosList[0],
                groupInfo.RoadGroupPosList[groupInfo.RoadGroupPosList.Count - 1]);
            
            if (inViewport == false)
            {
                return;
            }

            CreateRoadView(groupInfo);
        }
        
        private void CreateMapRoad()
        {
            foreach (var v in createRoadList)
            {
                CreateRoadGroupView(v);
            }
        }
        
        public void RefreshPointStatus(bool isNotRefresh = false)
        {
            nextPoints.Clear();
            var ids = createdPointDict.Keys.ToList();
            for (int i = 0; i < ids.Count; i++)
            {
                var point = createdPointDict[ids[i]];
                if (!isNotRefresh)
                {
                    point.RefreshUI();
                }
                
                if (point.IsNextPoint)
                {
                    nextPoints.Add(ids[i]);
                }                
            }

            RefreshRoadStatus();
        }
        
        private void RefreshRoadStatus()
        {
            bool isPassStart, isPassEnd;
            foreach (var road in createdRoadDict)
            {
                isPassStart = mgr.IsCurrentPassPath(road.Key.x);
                isPassEnd = mgr.IsCurrentPassPath(road.Key.y);
                if ( isPassStart && !isPassEnd && nextPoints.Contains(road.Key.y))
                {
                    for (int i = 0; i < road.Value.Count; i++)
                    {
                        road.Value[i].SetNextPassStatus();
                    }
                }else if (isPassStart && isPassEnd)
                {
                    for (int i = 0; i < road.Value.Count; i++)
                    {
                        road.Value[i].SetUnlockStatus();
                    }
                }
                else
                {
                    for (int i = 0; i < road.Value.Count; i++)
                    {
                        road.Value[i].SetLockStatus();
                    }
                }
            }            
        }
        
        private void CreateUnlockMap()
        {
            // mainView.SetScrollRectWidth();
            if (MINNextLevelPointPos.Equals(Vector3.zero))
            {
                mainView.ScrollView_ScrollRect.content.SetRectTransWidthSize(MAXPointPos.x + TrainingConst.START_POSX + 300);
                mainView.LockVFX.gameObject.SetActiveEx(false);
            }
            else
            {
                mainView.LockVFX.gameObject.SetActiveEx(true);
                mainView.ScrollView_ScrollRect.content.SetRectTransWidthSize(MINNextLevelPointPos.x + TrainingConst.POINT_ROW_SPACE * 3);
                Vector3 pos = new Vector3(MINNextLevelPointPos.x + 300, mainView.ScrollView_ScrollRect.content.rect.height / 2);
                mainView.LockVFX.gameObject.transform.localPosition = pos;
            }            
        }
        
        /// <summary>
        /// 分支路线处理
        /// </summary>
        public void BranchWay()
        {
            branchWayPointDict.Clear();
            
            foreach (var pointId in mgr.TrainInfo.SelectPoint)
            {
                var selectPointId = mgr.GetBranchSelectWay(pointId);
                if (selectPointId == 0)
                {
                    continue;
                }
                var cfg = mgr.GetConfigPoint(mgr.OpenMapId, pointId);
                // var selectCfg = mgr.GetConfigPoint(mgr.OpenMapId, selectPointId);
                foreach (var nextId in cfg.childnode)
                {
                    if (nextId != selectPointId)
                    {
                        BranchWayHide(nextId);
                    }
                }
            }
        }
        
        private void BranchWayHide(int pointId)
        {
            var branchCfg = mgr.GetConfigPoint(mgr.OpenMapId, pointId);
            var groupIds = mgr.GetMapGroup(branchCfg.pointgroup);
            if (groupIds == null)
            {
                return;
            }

            var roadKeys = createdRoadDict.Keys.ToList();
            foreach (var groupPointId in groupIds)
            {
                branchWayPointDict.Add(groupPointId,true);
                RemovePointView(groupPointId);

                for (int i = 0; i < roadKeys.Count; i++)
                {
                    if (roadKeys[i].x == groupPointId || roadKeys[i].y == groupPointId)
                    {
                        RemoveRoadGroupView(roadKeys[i]);
                    }
                }
            }
        }
        
        // private TrainingViewPoint CreatePointView(TrainingPointCfgData pointData)
        // {
        //     var cfg = pointData.PointCfg;
        //     var trainingViewPoint = mainView.PoolGetPoint();            
        //     createdPointDict[cfg.pointid] = trainingViewPoint;
        //     trainingViewPoint.OnClickPoint += mainView.OnClickViewPoint;
        //     trainingViewPoint.OnCreateBossPoint = mainView.OnCreateBossViewPoint;
        //     trainingViewPoint.SetInfo(pointData);
        //
        //     return trainingViewPoint;
        // }
        
        private void OnCreateBossViewPoint(TrainingViewPoint pointView)
        {
            pointView.BossPointView = CreateBossPointExtend(pointView.PointCfgData);
        }
        
        private int GetBossExtendId(int pointId)
        {
            return TrainingManager.DYNAMIC_BOSS_POINT_ID + pointId;
        }
        private TrainingViewPoint CreateBossPointExtend(TrainingPointCfgData pointData)
        {
            var cfg = pointData.PointCfg;
            if (createdPointDict.TryGetValue(GetBossExtendId(cfg.pointid), out TrainingViewPoint viewPoint))
            {
                // mainView.PoolRelease(viewPoint);
            }
            else
            {
                viewPoint = mainView.PoolGetPoint();
                createdPointDict[GetBossExtendId(cfg.pointid)] = viewPoint;
                viewPoint.OnClickPoint = mainView.OnClickViewPoint;
                viewPoint.OnCreateBossPoint = OnCreateBossViewPoint;
                viewPoint.MainView = mainView;
            }
            
            viewPoint.SetInfo(pointData,true);
        
            return viewPoint;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pos">本地坐标</param>
        /// <returns></returns>
        public bool IsScreenContain(Vector3 pos)
        {
            pos = mainView.PointParentTrans.TransformPoint(pos);
            return MonoCommonTools.IsContain(mainView.ViewportRectTransform, pos);
        }

        public Vector3 GetPosition(int pointId)
        {
            // TrainingViewPoint point = GetViewPoint(pointId);
            TrainingPointCfgData pointCfgData = mgr.GetPointData(pointId);
            if (pointCfgData == null)
            {
                return Vector3.zero;
            }
            
            if (mgr.IsCurrentPassPath(pointId))
            {
                return pointCfgData.PointPos;
            }

            var changedPointId = mgr.GetChangedPointId(pointId);
            if (changedPointId > 0)
            {
                TrainingPointCfgData changeCfgData = mgr.GetPointData(changedPointId);
                if (!(changeCfgData.PointType.IsMonster()||
                      changeCfgData.PointType == TrainingPointType.NpcEvent))
                {
                    return pointCfgData.PointPos;
                }
            } else if (!(pointCfgData.PointType.IsMonster()||
                    pointCfgData.PointType == TrainingPointType.NpcEvent))
            {
                return pointCfgData.PointPos;
            }

            foreach (var id in pointCfgData.ParentPointIds)
            {
                if (mgr.IsCurrentPassPath(id))
                {
                    return GetPosition(id, pointId);
                }
            }

            return pointCfgData.PointPos;
        }
        
        public Vector3 GetPosition(int fromPointId, int toPointId)
        {
            TrainingPointCfgData pointCfgData = mgr.GetPointData(toPointId);
            if (pointCfgData == null)
            {
                return Vector3.zero;
            }
            
            if (mgr.IsCurrentPassPath(toPointId))
            {
                return pointCfgData.PointPos;
            }
            
            var changedPointId = mgr.GetChangedPointId(toPointId);
            if (changedPointId > 0)
            {
                TrainingPointCfgData changeCfgData = mgr.GetPointData(changedPointId);
                if (!(changeCfgData.PointType.IsMonster()||
                      changeCfgData.PointType == TrainingPointType.NpcEvent))
                {
                    return pointCfgData.PointPos;
                }
            } else if (!(pointCfgData.PointType.IsMonster()||
                         pointCfgData.PointType == TrainingPointType.NpcEvent))
            {
                return pointCfgData.PointPos;
            }
            
            var key = Vector2Int.zero;
            key.x = fromPointId;
            key.y = toPointId;
            if (!createdRoadDict.TryGetValue(key, out var roads) || roads.Count == 0)
            {
                key.y = fromPointId;
                key.x = toPointId;
                if (!createdRoadDict.TryGetValue(key, out roads) || roads.Count == 0)
                {
                    return Vector3.zero;
                }
            }
            var roadView = roads[roads.Count - 1];
            // Vector3 localPos = Vector3.zero;
            
            // mainView.PointParentTrans
            // return localPos;
            return roadView.gameObject.transform.localPosition;
        }
        public void ClearMap()
        {
            MINNextLevelPointPos = Vector3.zero;
            MAXPointPos = Vector2.zero;

            foreach (var pointView in createdPointDict)
            {
                if (pointView.Value.BossPointView != null)
                {
                    mainView.PoolRelease(pointView.Value.BossPointView);
                    pointView.Value.BossPointView = null;
                }
                mainView.PoolRelease(pointView.Value);
            }
            
            foreach (var road in createdRoadDict)
            {
                for (int i = 0; i < road.Value.Count; i++)
                {
                    mainView.PoolRelease(road.Value[i]);
                }
            }      
            
            createdRoadDict.Clear();
            createRoadList.Clear();
            createPointList.Clear();
            createPointDict.Clear();
            createdRoadDict.Clear();
            createdPointDict.Clear();
        }
    }
}