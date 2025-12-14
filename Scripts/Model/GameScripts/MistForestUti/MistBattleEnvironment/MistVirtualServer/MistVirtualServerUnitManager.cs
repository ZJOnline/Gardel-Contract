using System;
using System.Collections.Generic;
using ETModel.Proto;
using Excel;
using Google.Protobuf;

namespace GameClass
{
    /// <summary>
    /// 对象管理
    /// </summary>
    public class MistVirtualServerUnitManager
    {
        private Dictionary<long, MistVirtualServerUnit> unitMetadataDict;
        // private Dictionary<MistUnitTypeEnum, List<object>> unitData;
        private MistBattleVirtualServer server;
        public MistVirtualServerUnitManager(MistBattleVirtualServer s)
        {
            server = s;
            unitMetadataDict = new Dictionary<long, MistVirtualServerUnit>();
            // unitData = new Dictionary<MistUnitTypeEnum, List<object>>();
        }

        public MistVirtualServerUnit GetUnit(long unitId)
        {
            if (unitMetadataDict.TryGetValue(unitId, out MistVirtualServerUnit unit))
                return unit;

            return default;            
        }
        // private int AddUnitData(MistUnitTypeEnum unitTypeEnum, object obj)
        // {
        //     List<object> objs;
        //     if (!unitData.ContainsKey(unitTypeEnum))
        //     {
        //         objs = new List<object>();
        //         unitData[unitTypeEnum] = objs;
        //     }
        //     else
        //     {
        //         unitData.TryGetValue(unitTypeEnum, out objs);
        //     }
        //     objs.Add(obj);
        //     return objs.Count - 1;
        // }
        //
        // private T GetUnitData<T>(MistUnitTypeEnum unitTypeEnum, int idx)
        // {
        //     if (!unitData.TryGetValue(unitTypeEnum, out List<object> objs) || objs.Count > idx)
        //     {
        //         return default(T);
        //     }
        //
        //     return (T) objs[idx];
        // }
        // private void ClearUnitData(MistUnitTypeEnum unitTypeEnum)
        // {
        //     if(unitData.TryGetValue(unitTypeEnum, out List<object> objs))
        //     {
        //         objs.Clear();;
        //     }
        // }
        /// <summary>
        /// 初始创建单元
        /// </summary>
        /// <param name="units"></param>
        public void CreateList(List<UnitMetadata> units)
        {
            if (units == null)
            {
                return;
            }

            foreach (var unitData in units)
            {
                Create(unitData,true);
            }
        }
        public void Create(UnitMetadata unitMetadata,bool isInit=false)
        {
            MistVirtualServerUnit unit = null;
            //支持的类型
            switch (unitMetadata.UnitType)
            {
                case MistUnitTypeEnum.MutBlockGrid:
                    unit = CreateUnit<MistVirtualServerUnitBlockGrid>();
                    break;
                case MistUnitTypeEnum.MutPlayer:
                    unit = CreateUnit<MistVirtualServerUnitPlayer>();
                    break;
                case MistUnitTypeEnum.MutGoblin:
                    unit = CreateUnit<MistVirtualServerUnitGoblin>();
                    break;
                case MistUnitTypeEnum.MutGuardMonster:
                    unit = CreateUnit<MistVirtualServerUnitGuardMonster>();
                    break;
                // case MistUnitTypeEnum.MutBlinkGrid:
                //     break;
                default:
                    unit = CreateUnit<MistVirtualServerUnitNormal>();
                    break;
            }

            unit.SetData(unitMetadata,isInit);
            unitMetadataDict.Add(unit.UnitId, unit);
        }

        public void Create(int unitId,bool isInit=false)
        {
            MistVirtualMapConfig cfg = MistBattleVirtualServer.Instance.GetMapCfg(unitId);
            UnitMetadata unitMetadata = MistBattleVirtualServer.CreateUnitMeta(cfg, server.Env.LocalPlayerId);
            Create(unitMetadata,isInit);
        }
        
        private T CreateUnit<T>() where T : MistVirtualServerUnit
        {
            Type type = typeof (T);
            T unit = (T)Activator.CreateInstance(type);;
            return unit;
        }
        public void Dispose()
        {
            if (unitMetadataDict != null)
            {
                foreach (var unit in unitMetadataDict)
                {
                    unit.Value.Dispose();
                }
            }
        }

        public void CollisionItem(ItemUnit itemUnit,MistUnit toucher)
        {
            // ClearUnitData(itemUnit.UnitType);
            // AddUnitData(itemUnit.UnitType,itemUnit.UnitId);
            // AddUnitData(itemUnit.UnitType,itemUnit.ItemId);
            long itemUnitId = itemUnit.UnitId;
            int itemCfgId = itemUnit.ItemId;
            MistBattleVirtualServer.Instance.BuffMgr.AddBuff(toucher.UnitId,
                MistVirtualServerConstDefine.BUFF_ID_ITEM_PROGRESS,
                null,
                () =>
                {
                    MistBattleVirtualServer.Instance.SC_RemoveObj(itemUnitId);
                    MistBattleVirtualServer.Instance.AddItemAndSkill(itemCfgId);
                });            
        }

        public void CollisionMonster(MonsterUnit monster, MistUnit toucher)
        {
            var fightCfg =
                MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistMonsterFightConfig>()["id"][
                    monster.MonsterFightCfgId];
            
            RemoveUnit(monster.UnitId);

            MistBattleVirtualServer.EnterFightAction.Invoke(fightCfg.fightmakeid[0], 4);
            foreach (var reward in fightCfg.battlereward)
            {
                MistBattleVirtualServer.Instance.AddLootPackItemCount(reward[1], reward[2]);
            }            
        }
        public void CollisionBox(TreasureBoxUnit box, MistUnit toucher)
        {
            long boxUnitId = box.UnitId;
            int boxRewardId = box.BoxRewardId;
            MistBattleVirtualServer.Instance.BuffMgr.AddBuff(toucher.UnitId,
                MistVirtualServerConstDefine.BUFF_ID_BOX_PROGRESS,
                null,
                () =>
                {
                    RemoveUnit(boxUnitId);
                    MistBattleVirtualServer.Instance.AddLootPackItemCount(boxRewardId,1);
                });               
        }

        private void CollisionUnit(MistUnit objUnit, MistUnit toucher)
        {
            if (!unitMetadataDict.TryGetValue(objUnit.UnitId, out MistVirtualServerUnit unit))
            {
                return;
            }
            unit.Collision(toucher.UnitId);
        }
        public void RemoveUnit(long unitId)
        {
            if (!unitMetadataDict.TryGetValue(unitId, out MistVirtualServerUnit unit))
            {
                return;
            }
            unit.RemoveSelf();
            unitMetadataDict.Remove(unitId);
        }

        public void Collision(MistUnit objUnit, MistUnit toucher)
        {
            switch (objUnit)
            {
                case TreasureBoxUnit box:
                    CollisionBox(box, toucher);
                    break;
                case MonsterUnit monster:
                    CollisionMonster(monster, toucher);
                    break;
                case ItemUnit item:
                    CollisionItem(item,toucher);
                    break;
                default:
                    CollisionUnit(objUnit, toucher);
                    break;
            }
        }

        public void SetSnapshot(Event_SendSnapShot snap)
        {
            var unit = GetUnit(snap.SnapShot.UnitId);
            if (unit == null) return;
            unit.SetSnapshot(snap.SnapShot);
        }
    }
}