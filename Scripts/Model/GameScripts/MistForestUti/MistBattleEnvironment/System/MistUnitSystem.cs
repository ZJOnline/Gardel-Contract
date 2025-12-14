using ETModel;
using ETModel.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameClass
{

    public class MistUnitSystem : MistSystemBase
    {
        /// <summary> 当新的单位被创建时触发 </summary>
        public event Action<MistUnit> OnUnitAdd;
        /// <summary> 当一个单位被移除时触发 </summary>
        public event Action<MistUnit> OnRemoveUnit;
        /// <summary> 当一个单位因服务器指令而被移除时触发 </summary>
        public event Action<MistUnit> OnRemoveUnitByServerCommand;

        private Dictionary<long, MistUnit> unitDict_ID = new Dictionary<long, MistUnit>();
        private Dictionary<long, PlayerUnit> unitDict_PlayerId = new Dictionary<long, PlayerUnit>();
        private Dictionary<long, MistUnit> unitDict_ShowInMiniMap = new Dictionary<long, MistUnit>();
        private Dictionary<Collider2D, MistUnit> m_colliderUnitDic = new Dictionary<Collider2D, MistUnit>();
        private List<MistUnit> unitList = new List<MistUnit>(100);
        public MistUnitPool UnitPool = new MistUnitPool();
        public Dictionary<MistUnit, UnitViewer> UnitViewDictRef;

        public PlayerUnit LocalPlayer { get; private set; }
        public ActivityBossUnit ActivityBossUnit { get; private set; }
        public MistUnit EliteMonsterUnit { get; private set; }
        public List<MistUnit> GuideTaskUnitList { get; private set; }

        public MistUnitSystem(MistBattleEnvironment env) : base(env)
        {
            GuideTaskUnitList = new List<MistUnit>();
        }

        public override void Reactive()
        {
            m_colliderUnitDic.Clear();
            GuideTaskUnitList.Clear();
        }

        protected override void OnDispose()
        {
            LocalPlayer = null;
            ActivityBossUnit = null;
            EliteMonsterUnit = null;
            m_colliderUnitDic.Clear();
            OnUnitAdd = null;
            OnRemoveUnit = null;
            UnitPool.Dispose();
        }

        public void Update()
        {
            for (int i = 0; i < unitList.Count; i++)
            {
                unitList[i].Update();
                UpdateMistRegionVisual(unitList[i], _env.VisionTarget);
            }
        }

        private void UpdateMistRegionVisual(MistUnit unit, long[] visualTargetIds)
        {
            if (MistBattleEnvironment.MistCamera == null) return;
            bool isSeen = false;
            for (int i = 0; i < visualTargetIds.Length; i++)
            {
                var player = GetPlayerUnitByPlayerId(visualTargetIds[i]);
                if (player != null)
                {
                    isSeen = unit.IsInMistRegion(player, player.LightRange);
                    if (isSeen) break;
                }
            }
            unit.CanLocalPlayerSee = isSeen;
        }

        public void FillUnitDict(List<UnitMetadata> unitListInfo)
        {
            foreach (var id in unitDict_ID.Keys.ToList())
            {
                RemoveUnit(id);
            }

            //找出本机玩家UnitId
            long localPlayerUnitId = 0;
            foreach (var unit in unitListInfo)
            {
                if (unit.UnitType == MistUnitTypeEnum.MutPlayer)
                {
                    if (_env.GetProperty(unit, MistUnitPropTypeEnum.MuptPlayerId) == _env.LocalPlayerId)
                    {
                        localPlayerUnitId = _env.GetProperty(unit, MistUnitPropTypeEnum.MuptUnitId);
                        break;
                    }
                }
            }

            //只添加本机玩家能看到的单位
            foreach (var unit in unitListInfo)
            {
                long visiblePlayerUnitId = _env.GetProperty(unit, MistUnitPropTypeEnum.MuptVisiblePlayerUnitId);
                if (visiblePlayerUnitId <= 0 || visiblePlayerUnitId == localPlayerUnitId)
                {
                    AddNewUnit(unit);
                }
            }

            LocalPlayer = unitDict_PlayerId[_env.LocalPlayerId];
            EventManager.Dispatch(EventId.OnMistLocalPlayerCreate);
        }

        public void AddNewUnit(UnitMetadata meta)
        {
            var newUnitInstance = UnitPool.CreateUnit(meta);
            if (newUnitInstance != null)
            {
                long unitId = newUnitInstance.UnitId;
                if (unitDict_ID.ContainsKey(unitId))
                    return;

                unitDict_ID.Add(unitId, newUnitInstance);
                unitList.Add(newUnitInstance);

                if (newUnitInstance is PlayerUnit playerU)
                {
                    if (!unitDict_PlayerId.ContainsKey(playerU.PlayerId))
                    {
                        unitDict_PlayerId.Add(playerU.PlayerId, playerU);
                    }
                }
                else if (newUnitInstance is ActivityBossUnit activityBossUnit)
                {
                    ActivityBossUnit = activityBossUnit;
                }
                else if (newUnitInstance is WolfUnit wolf)
                {
                    _env.WolfSystem.AddWolf(wolf);
                }
                else if (newUnitInstance.UnitType == MistUnitTypeEnum.MutEliteMonster)
                {
                    EliteMonsterUnit = newUnitInstance;
                }

                if (newUnitInstance.IsShowInMiniMap)
                {
                    if (!unitDict_ShowInMiniMap.ContainsKey(unitId))
                    {
                        unitDict_ShowInMiniMap.Add(unitId, newUnitInstance);
                        EventManager.Dispatch(EventId.OnMistAddMiniMapUnit, unitId);
                    }
                }

                if (newUnitInstance.IsGuideTaskUnit)
                {
                    GuideTaskUnitList.Add(newUnitInstance);
                    EventManager.Dispatch(EventId.OnMistNBTaskUnitAddOrRemove);
                }

                OnUnitAdd?.Invoke(newUnitInstance);
            }
        }

        public void RemoveUnit(long unitId, bool isRemoveByCmd = false)
        {
            var removingUnit = GetUnitById(unitId);
            if (removingUnit != null)
            {
                if (removingUnit is PlayerUnit playerU)
                {
                    unitDict_PlayerId.Remove(playerU.PlayerId);
                }
                else if (removingUnit is ActivityBossUnit)
                {
                    ActivityBossUnit = null;
                    EventManager.Dispatch(EventId.OnMistActivityBossRemoved);
                }
                else if (removingUnit is WolfUnit wolf)
                {
                    _env.WolfSystem.RemoveWolf(wolf);
                }
                else if (removingUnit.UnitType == MistUnitTypeEnum.MutEliteMonster)
                {
                    if (EliteMonsterUnit != null && removingUnit.UnitId == EliteMonsterUnit.UnitId)
                        EliteMonsterUnit = null;
                }

                if (removingUnit.IsShowInMiniMap)
                {
                    unitDict_ShowInMiniMap.Remove(unitId);
                    EventManager.Dispatch(EventId.OnMistRemoveMiniMapUnit, unitId);
                }

                if (removingUnit.IsGuideTaskUnit)
                {
                    GuideTaskUnitList.Remove(removingUnit);
                    EventManager.Dispatch(EventId.OnMistNBTaskUnitAddOrRemove);
                }

                unitList.Remove(removingUnit);
                unitDict_ID.Remove(unitId);

                OnRemoveUnit?.Invoke(removingUnit);
                if (isRemoveByCmd)
                    OnRemoveUnitByServerCommand?.Invoke(removingUnit);

                UnitPool.ReleaseUnit(removingUnit);
            }
        }

        public bool IsRemoved(MistUnit unit)
        {
            return !unitDict_ID.ContainsKey(unit.UnitId);
        }



        public MistUnit GetUnitById(long unitId)
        {
            if (unitDict_ID.TryGetValue(unitId, out MistUnit value))
                return value;

            return default;
        }

        public List<MistUnit> GetAllUnit()
        {
            return unitDict_ID.Values.ToList();
        }

        public PlayerUnit GetPlayerUnitByPlayerId(long playerId)
        {
            if (unitDict_PlayerId.TryGetValue(playerId, out PlayerUnit value))
                return value;

            return default;
        }

        public int GetPlayerUnitIndex(PlayerUnit player)
        {
            return unitDict_PlayerId.Values.ToList().IndexOf(player);
        }
        public void AddCollider(Collider2D collider, MistUnit unit)
        {
            m_colliderUnitDic[collider] = unit;
        }

        public void RemoveCollider(Collider2D collider)
        {
            m_colliderUnitDic.Remove(collider);
        }

        public MistUnit GetUnitByCollider(Collider2D collider)
        {
            if (collider == null || m_colliderUnitDic == null) return default;
            if (m_colliderUnitDic.TryGetValue(collider, out MistUnit value))
            {
                return value;
            }
            return default;
        }

        public UnitViewer GetViewerByUnit(MistUnit unit)
        {
            if (UnitViewDictRef == null) return default;
            if (UnitViewDictRef.TryGetValue(unit, out UnitViewer viewer))
            {
                return viewer;
            }
            return default;
        }


        public Dictionary<long, MistUnit> GetAllUnitsShowInMiniMap()
        {
            return unitDict_ShowInMiniMap;
        }

        public void PrintUnitProperties(long unitId)
        {
            var target = GetUnitById(unitId);
            if (target != null)
            {
                Debug.Log($"Print target properties [{target.UnitId}]");
                foreach (var property in target.GetProperties())
                {
                    Debug.Log($"    PropType:[{property.Key}],Value:[{property.Value}]");
                }
            }
        }
    }

}