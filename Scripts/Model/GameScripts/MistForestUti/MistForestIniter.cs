using Cinemachine;
using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class MistForestIniter : MonoBehaviour
    {
        public Camera Camera;
        /// <summary> 迷雾效果脚本 </summary>
        public CameraFog CameraFog;
        /// <summary> 地图Prefab根节点 </summary>
        public Transform MapNode;
        /// <summary> 战斗对象根节点 </summary>
        public Transform ActorNode;
        /// <summary> 掉落对象根节点 </summary>
        public Transform DropRewardNode;
        public GameObject DropRewardItemTemplate;
        /// <summary> 摄像机移动区域限制脚本 </summary>
        public CinemachineConfiner CameraConfiner;
        /// <summary> 虚拟摄像机脚本 </summary>
        public CinemachineVirtualCamera VirtualCamera;
        /// <summary> 虚拟摄像机偏移脚本 </summary>
        public CinemachineCameraOffset CameraOffset;

        GameObjectPool _unitViewerPool;
        GameObjectPool _dropRewardPool;

        public Vector2Int MapSize { get; private set; }

        MapBox m_mapBox;
        public Dictionary<MistUnit, UnitViewer> UnitViewDic = new Dictionary<MistUnit, UnitViewer>();

        private void Start()
        {
            _unitViewerPool = GameObjectPool.CreateSetActivePool("UnitViewerPool", transform);
            _dropRewardPool = GameObjectPool.CreateSetActivePool("DropRewardPool", DropRewardNode, false);
        }

        private void Update()
        {
            _updateMistFog();
        }

        public void SetMap(GameObject mapTemplatePrefab, Vector2Int mapSize, string mapPrefabName, List<Vector2Int> safeRegion)
        {
            CameraOffset.m_Offset = Vector3.zero;

            if (m_mapBox != null)
            {
                Destroy(m_mapBox.gameObject);
                m_mapBox = null;
            }

            if (mapTemplatePrefab != null)
            {
                var mapBoxGo = Instantiate(mapTemplatePrefab);
                mapBoxGo.transform.SetParent(MapNode);
                mapBoxGo.transform.localPosition = Vector3.zero;
                mapBoxGo.transform.localScale = Vector3.one;

                m_mapBox = mapBoxGo.GetComponent<MapBox>();
                m_mapBox.InitMap(mapPrefabName, mapSize, safeRegion);
                CameraConfiner.m_BoundingShape2D = m_mapBox.EdgeCollider;
                MapSize = mapSize;
            }
        }

        public BaseCellViewer AddCellViewer(CellObject cellObj, GameObject cellPrefab)
        {
            var go = GameObject.Instantiate(cellPrefab, m_mapBox.ColliderNode);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one;
            var viewer = go.GetComponent<BaseCellViewer>();
            viewer.SetData(cellObj);

            return viewer;
        }

        public UnitViewer AddUnitViewer(MistUnit unit, GameObject unitPrefab)
        {
            if (unitPrefab != null)
            {
                UnitViewer viewer = null;
                unitPrefab = _unitViewerPool.Get(unitPrefab, ActorNode);
                unitPrefab.transform.SetParent(ActorNode);
                unitPrefab.transform.localPosition = Vector3.zero;
                unitPrefab.transform.localScale = Vector3.one;
                viewer = unitPrefab.GetComponent<UnitViewer>();

                if (viewer != null)
                {
                    viewer.Init(unit);
                    UnitViewDic.Add(unit, viewer);
                    return viewer;
                }
                else
                {
                    throw new System.Exception($"创建单位对象失败,{unitPrefab.name}没有挂载正确的脚本");
                }
            }
            return null;
        }

        public async void RemoveUnitViewer(MistUnit removingUnit)
        {
            var viewer = removingUnit.LinkViewer;
            if (viewer != null)
            {
                viewer.Dispose();
                UnitViewDic.Remove(removingUnit);
                await viewer.WaitRemove();

                if (viewer != null)
                {
                    viewer.DataContext = null;
                    _unitViewerPool.Release(viewer.gameObject);
                }
            }
        }

        public void OnExplodeRewards(BattleCMD_ExplodeReward cmd)
        {
            var env = MistBattleEnvironment.Instance;

            Vector2 explodeUnityPos = MistUnit.GridPos2UnityPos(new Vector2Int(cmd.ExplodePos.X, cmd.ExplodePos.Y));
            List<Vector2> effectPosList = new List<Vector2>();

            //掉落单位位置
            foreach (var metaData in cmd.DropObjs)
            {
                var metaPos = metaData.SnapShotData.Pos.ToVector2();
                var gridPos = MistUnit.LogicPos2GridPos(metaPos);
                var unityPos = MistUnit.GridPos2UnityPos(gridPos);
                effectPosList.Add(unityPos);
            }

            //掉落奖励位置
            List<Vector2> dropPosList = new List<Vector2>();
            Vector2Int explodeGridPos = MistUnit.UnityPos2GridPos(explodeUnityPos);
            List<Vector2Int> neighbourList = MistBattleEnvironment.Instance.GetNoObstacleNeighbours(explodeGridPos);
            if (neighbourList.Count == 0)
                neighbourList.Add(explodeGridPos);
            neighbourList = neighbourList.RandomItems(neighbourList.Count);
            foreach (var gridPos in neighbourList)
            {
                dropPosList.Add(MistUnit.GridPos2UnityPos(gridPos));
            }

            effectPosList.AddRange(dropPosList);

            PlayExplodeEffect(explodeUnityPos, effectPosList);

            AddDropRewards(cmd.PlayerUnitId, cmd.DropReward, dropPosList);
            foreach (var metaData in cmd.DropObjs)
            {
                env.UnitSystem.AddNewUnit(metaData);
            }
        }

        private void PlayExplodeEffect(Vector2 explodePos, List<Vector2> effectPosList)
        {
            PlayTempEffect("boss_2_dead_00", explodePos);
            foreach (var pos in effectPosList)
            {
                PlayTempEffect("mist_chuansong", pos);
            }
        }

        private void AddDropRewards(long playerUnitId, MistLootPackItemDict itemDict, List<Vector2> dropPosList)
        {
            if (itemDict != null && itemDict.CarryRewardId != null)
            {
                for (int i = 0, count = itemDict.CarryRewardId.Count; i < count; i++)
                {
                    int id = itemDict.CarryRewardId[i];
                    int num = itemDict.Count[i];
                    int index = i % dropPosList.Count;
                    Vector2 unityPos = dropPosList[index];
                    AddDropReward(id, num, unityPos, playerUnitId);
                }
            }
        }

        private void AddDropReward(int rewardId, int num, Vector2 unityPos, long playerUnitId)
        {
            var go = _dropRewardPool.Get(DropRewardItemTemplate, DropRewardNode);
            MistDropRewardItem item = go.GetComponent<MistDropRewardItem>();
            item.SetData(rewardId, num, unityPos, playerUnitId, RemoveDropReward);
        }

        private void RemoveDropReward(MistDropRewardItem dropRewardItem)
        {
            _dropRewardPool.Release(dropRewardItem.gameObject);
        }

        void _updateMistFog()
        {
            if (this.Camera != null)
            {
                CameraFog.ClearLightPos();

                if (MistBattleEnvironment.Instance != null)
                {
                    foreach (var unitId in MistBattleEnvironment.Instance.VisionTarget)
                    {
                        var unit = MistBattleEnvironment.Instance.UnitSystem.GetPlayerUnitByPlayerId(unitId);
                        if (unit != null)
                        {
                            var screenPos = this.Camera.WorldToScreenPoint(unit.UnityPosition);
                            CameraFog.AddLightPos(screenPos, unit.LightRange);
                        }
                    }
                }
            }
        }

        private async void PlayTempEffect(string effectName, Vector3 pos, float duration = 0)
        {
            var go = MistBattleEnvironment.MistEffectGetter(effectName);
            if (go == null)
                return;
            go.SetActive(false);
            go.SetActive(true);
            go.transform.parent = MapNode;
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one;
            await (duration > 0 ? duration : 2f);
            ReleaseEffect(go);
        }

        protected void ReleaseEffect(GameObject go)
        {
            if (MistBattleEnvironment.Instance != null)
            {
                MistBattleEnvironment.EffectReleaser(go);
            }
            else
            {
                Destroy(go);
            }
        }
    }
}
