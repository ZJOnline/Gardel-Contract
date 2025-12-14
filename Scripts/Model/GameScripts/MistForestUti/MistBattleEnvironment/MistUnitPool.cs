using Assets.Scripts.Model.GameScripts;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class MistUnitPool
    {
        Dictionary<MistUnitTypeEnum, ObjectPool<MistUnit, NetPropertyMeta>> _poolDic;

        public MistUnitPool()
        {
            _poolDic = new Dictionary<MistUnitTypeEnum, ObjectPool<MistUnit, NetPropertyMeta>>();
        }

        private ObjectPool<MistUnit, NetPropertyMeta> GetPool(MistUnitTypeEnum unitType)
        {
            if (!_poolDic.TryGetValue(unitType, out ObjectPool<MistUnit, NetPropertyMeta> pool))
            {
                pool = CreatePool(unitType);
                _poolDic[unitType] = pool;
            }
            return pool;
        }

        private ObjectPool<MistUnit, NetPropertyMeta> CreatePool(MistUnitTypeEnum unitType)
        {
            var pool = new ObjectPool<MistUnit, NetPropertyMeta>(
                (metaData) =>
                {
                    switch (unitType)
                    {
                        case MistUnitTypeEnum.MutPlayer:
                            return new PlayerUnit(metaData);
                        case MistUnitTypeEnum.MutBuilding:
                            return new BuildingUnit(metaData);
                        case MistUnitTypeEnum.MutItem:
                            return new ItemUnit(metaData);
                        case MistUnitTypeEnum.MutKey:
                            return new KeyUnit(metaData);
                        case MistUnitTypeEnum.MutMonster:
                            return new MonsterUnit(metaData);
                        case MistUnitTypeEnum.MutGhost:
                            return new GhostUnit(metaData);
                        case MistUnitTypeEnum.MutPosObj:
                            return new PosUnit(metaData);
                        case MistUnitTypeEnum.MutTrap:
                            return new TrapUnit(metaData);
                        case MistUnitTypeEnum.MutTreasureBag:
                            return new TreasureBagUnit(metaData);
                        case MistUnitTypeEnum.MutTreasureBox:
                            return new TreasureBoxUnit(metaData);
                        case MistUnitTypeEnum.MutCage:
                            return new MagicCage(metaData);
                        case MistUnitTypeEnum.MutBlockGrid:
                            return new BlockGridUnit(metaData);
                        case MistUnitTypeEnum.MutSelfChooseBox:
                            return new SelfChooseBoxUnit(metaData);
                        case MistUnitTypeEnum.MutSealBox:
                        case MistUnitTypeEnum.MutDecipheringBox:
                        case MistUnitTypeEnum.MutMagicBox:
                        case MistUnitTypeEnum.MutCrystalBox:
                        case MistUnitTypeEnum.MutMagicCycleBox:
                            return new CommonBoxUnit(metaData);
                        case MistUnitTypeEnum.MutGoblin:
                            return new GoblinUnit(metaData);
                        case MistUnitTypeEnum.MutMagicGuard:
                            return new MagicGuardUnit(metaData);
                        case MistUnitTypeEnum.MutBossSlime:
                            return new BossSlimeUnit(metaData);
                        case MistUnitTypeEnum.MutSlimeMonster:
                            return new SlimeMonsterUnit(metaData);
                        case MistUnitTypeEnum.MutGuardMonster:
                            return new GuardMonsterUnit(metaData);
                        case MistUnitTypeEnum.MutBossGargoyle:
                            return new BossGargoyleUnit(metaData);
                        case MistUnitTypeEnum.MutBossSkeletonKing:
                            return new BossSkeletonKingUnit(metaData);
                        case MistUnitTypeEnum.MutBossManEater:
                            return new BossManEaterUnit(metaData);
                        case MistUnitTypeEnum.MutManEaterPhantom:
                            return new ManEaterPhantomUnit(metaData);
                        case MistUnitTypeEnum.MutEliteDoorKeeper:
                            return new EliteDoorKeeperUnit(metaData);
                        case MistUnitTypeEnum.MutDriftSand:
                            return new DriftSandUnit(metaData);
                        case MistUnitTypeEnum.MutWindSand:
                            return new WindSandUnit(metaData);
                        case MistUnitTypeEnum.MutOasis:
                            return new OasisUnit(metaData);
                        case MistUnitTypeEnum.MutNpc:
                            return new NPCUnit(metaData);
                        case MistUnitTypeEnum.MutSealColumn:
                            return new SealColumnUnit(metaData);
                        case MistUnitTypeEnum.MutDecipheringColumn:
                            return new DecipheringColumnUnit(metaData);
                        case MistUnitTypeEnum.MutWolf:
                            return new WolfUnit(metaData);
                        case MistUnitTypeEnum.MutBusinessMan:
                            return new BusinessManUnit(metaData);
                        case MistUnitTypeEnum.MutMagicCycle:
                            return new MagicCircleUnit(metaData);
                        case MistUnitTypeEnum.MutVolcanoStone:
                            return new VolcanoStoneUnit(metaData);
                        case MistUnitTypeEnum.MutMazeDoor:
                            return new MazeDoorUnit(metaData);
                        case MistUnitTypeEnum.MutFateDoor:
                            return new FateDoorUnit(metaData);
                        case MistUnitTypeEnum.MutClientUnit:
                            MistClientUnitTypeEnum clientType = (MistClientUnitTypeEnum)metaData.GetPropertyValue(MistUnitPropTypeEnum.MuptUnitConfigId);
                            if (clientType == MistClientUnitTypeEnum.McutNewbieTaskNpc)
                            {
                                return new NewbieTaskNpcUnit(metaData);
                            }
                            else
                            {
                                return new MistClientUnit(metaData);
                            }
                    }
                    var config = LogicConfigManager.Instance.GetExcelData<MistUnitTypeConfig>()["unittype"][(int)unitType];
                    if (config != null && config.ismovable)
                    {
                        return new MovableUnit(metaData);
                    }
                    else
                    {
                        return new MistUnit(metaData);
                    }
                });
            return pool;
        }

        private NetPropertyMeta cachePropertyMeta;
        public MistUnit CreateUnit(UnitMetadata meta)
        {
            if (cachePropertyMeta == null)
                cachePropertyMeta = new NetPropertyMeta(meta);
            else
                cachePropertyMeta.Parse(meta);

            var pool = GetPool(meta.UnitType);
            MistUnit unitObj = pool.Get(cachePropertyMeta);

            return unitObj;
        }

        public void ReleaseUnit(MistUnit unit)
        {
            GetPool(unit.UnitType).Dismiss(unit);
        }


        public void Dispose()
        {
            foreach (var kv in _poolDic)
            {
                kv.Value.Release();
            }
            _poolDic.Clear();
        }
    }
}
