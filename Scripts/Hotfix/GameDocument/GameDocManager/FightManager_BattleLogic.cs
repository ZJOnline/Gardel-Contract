using ETHotfix.Proto;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf.Collections;
using System.Collections.Generic;
/// <summary>
/// BattleLogic相关接口（当前战斗逻辑）
/// </summary>
namespace ETHotfix.GameManager
{
    public partial class FightManager
    {
        private BattleLogic BattleLogic
        {
            get
            {
                if (_fightLogic == null || _fightLogic.BattleLogic == null)
                    return null;
                return _fightLogic.BattleLogic;
            }
        }


        #region 基础战斗接口
        public bool IsCurBattle(long battleId)
        {
            return IsInBattle && BattleId == battleId;
        }
        //是否在战斗中（战斗可能结束了）
        public bool IsInBattle => BattleLogic != null;
        //是否正在战斗（战斗未结束）
        public bool IsFighting { get => BattleLogic != null && !BattleLogic.IsFinish; }
        //战斗逻辑开始
        public bool IsFightStart => BattleLogic != null && BattleLogic.IsStart;
        //战斗倒计时完
        public bool IsFightReady => BattleLogic != null && BattleLogic.IsReady;
        //战斗结束
        public bool IsFinish => IsInBattle && BattleLogic.IsFinish;
        /// <summary> 标识该战斗是否是回放 </summary>
        public bool IsPlayback => BattleLogic.PlayMode == BattlePlayMode.ClientPlayback || BattleLogic.PlayMode == BattlePlayMode.ServerPlayback;
        public bool IsClientBattle => IsInBattle && BattleLogic.FightStartData.isClientBattle;
        public long BattleId => BattleLogic != null ? BattleLogic.BattleId : 0;
        public BattlePlayMode PlayMode => BattleLogic == null ? BattlePlayMode.Normal : BattleLogic.PlayMode;
        //战斗类型
        public C_BattleTypeEnum BattleType => BattleLogic == null ? C_BattleTypeEnum.PVE : BattleLogic.BattleType;
        //玩法类型
        public BattleSubTypeEnum BattleSubType => BattleLogic == null ? BattleSubTypeEnum.BsteNull : (BattleSubTypeEnum)BattleLogic.BattleSubType;
        //规则类型
        public BattleRuleEnum BattleRuleType => BattleLogic.BattleRuleType;
        public CampEnum SelfCamp => BattleLogic.SelfCamp;
        public CampEnum EnemyCamp => BattleLogic.EnemyCamp;
        //已战斗的时间(不包括倒计时）
        public float BattleTime => BattleLogic == null ? 0 : (float)BattleLogic.BattleTime;
        //战斗剩余准备时间
        public float BattleReadyLeftTime => BattleLogic == null ? 0 : (float)BattleLogic.BattleReadyLeftTime;
        //战斗剩余时间
        public float BattleLeftTime => BattleLogic == null ? 0 : (float)BattleLogic.BattleLeftTime;
        public FightMake CurFightMakeCfg => BattleLogic?.FightMakeConfig;
        public FightMapConfig CurFightMapCfg => BattleLogic?.MapConfig;
        public int BattleAudioId => BattleLogic == null ? 0 : BattleLogic.MapConfig.audioid;
        // 己方宠物上场剩余cd
        public float SelfDropPetCDTick => BattleLogic == null ? 0 : (float)BattleLogic.SelfDropPetCDTick;
        // 宠物上场总cd
        public float DropPetCD => BattleLogic == null ? 0 : (float)BattleLogic.DragDropPetCD;
        //剩余怪物数量
        public int LeftMonsterCount => BattleLogic.LeftMonsterCount;
        public List<LogicLiveObject> GetAllLiveObject()
        {
            return BattleLogic.AllLiveObjects.ToList();
        }
        #endregion


        #region 双方阵营数据接口
        public C_BattlePlayerInfo SelfPlayerInfo => BattleLogic == null ? null : BattleLogic.GetSelfPlayerInfo();
        public C_BattlePlayerInfo EnemyPlayerInfo => BattleLogic == null ? null : BattleLogic.GetEnemyPlayerInfo();
        /// <summary>
        /// 个人基础信息
        /// </summary>
        public C_PlayerBaseInfo SelfPlayerBaseInfo => BattleLogic.SelfPlayerBaseInfo;
        /// <summary>
        /// 敌方基础信息
        /// </summary>
        public C_PlayerBaseInfo EnemyPlayerBaseInfo => BattleLogic.EnemyPlayerBaseInfo;

        //己方基地当前血量
        public int SelfCurHp
        {
            get
            {
                var selfBasement = BattleLogic.SelfBasement;
                if (selfBasement != null)
                {
                    return (int)selfBasement.CurHp;
                }
                else
                {
                    return 1;
                }
            }
        }
        //己方基地最大血量
        public int SelfMaxHp
        {
            get
            {
                var selfBasement = BattleLogic.SelfBasement;
                if (selfBasement != null)
                {
                    return (int)selfBasement.MaxHp;
                }
                else
                {
                    return 1;
                }
            }
        }

        //敌方基地或Boss当前血量
        public long EnemyCurHp
        {
            get
            {
                if (BattleLogic.EnemyHasBasement)
                {
                    return (long)BattleLogic.EnemyBasement.CurHp;
                }
                else
                {
                    return (long)BattleLogic.BossCurHp;
                }
            }
        }

        //敌方基地或Boss最大血量
        public long EnemyMaxHp
        {
            get
            {
                if (BattleLogic.EnemyHasBasement)
                {
                    return (long)BattleLogic.EnemyBasement.MaxHp;
                }
                else
                {
                    return (long)BattleLogic.BossMaxHp;
                }
            }
        }

        //羁绊（<阵营，<种族，羁绊等阶>>)
        public Dictionary<CampEnum, Dictionary<int, int>> BattleBondDic => BattleLogic.BondComponent.BondDic;
        //羁绊（<阵营，<种族，宠物数量>>)
        public Dictionary<CampEnum, Dictionary<int, int>> PetRaceNumDic => BattleLogic.BondComponent.PetRaceNumDic;

        //显示在战斗界面上的阵营buff  <阵营,<buffId,buff层数>>
        public Dictionary<CampEnum, Dictionary<int, int>> DisplayBuffDic => BattleLogic.DisplayBuffDic;
        public HashSet<string> BuffFightUIEffectSet => BattleLogic.BuffFightUIEffectSet;

        public List<IBasePet> SelfBasePetList => GetBasePetList(BattleLogic.SelfCamp);
        public List<IBasePet> EnemyBasePetList => GetBasePetList(BattleLogic.EnemyCamp);

        private List<IBasePet> GetBasePetList(CampEnum camp)
        {
            List<IBasePet> list = new List<IBasePet>();
            var petList = BattleLogic.AllPetDataDic[camp];
            foreach (var logicPetData in petList)
            {
                PetDisplay basePet = new PetDisplay(logicPetData.petCfgId, logicPetData.petLevel, logicPetData.petRarity, logicPetData.petUpLvl, logicPetData.petEvolutionLvl);
                list.Add(basePet);
            }
            return list;
        }

        public List<LogicPet> GetOnBattlePetList(CampEnum camp)
        {
            return BattleLogic.GetOnBattlePetList(camp);
        }

        public int GetOnBattlePetMaxNum(CampEnum camp)
        {
            return BattleLogic.GetOnBattlePetMaxNum(camp);
        }
        #endregion



        #region 己方独有数据
        //是否拥有助阵宠物
        public bool HasFriendPets => BattleLogic.SelfHasFriendPets;
        public bool IsUsedFriendPets => BattleLogic.SelfIsUsedFriendPets;
        public List<PetSkillData> SelfPlayerSkillList => BattleLogic.SelfPlayerSkillList;
        public bool IsSelfPlayerSkillCanUse(int skillId)
        {
            return BattleLogic == null ? false : BattleLogic.IsSelfPlayerSkillCanUse(skillId);
        }
        /// <summary>
        /// 获取自己所有的卡牌数据列表
        /// </summary>
        /// <returns></returns>
        public List<PetFight_CardItem.ICardItemData> GetSelfAllCardDataList()
        {
            List<PetFight_CardItem.ICardItemData> cardList = new List<PetFight_CardItem.ICardItemData>();
            if (IsFighting)
            {
                var allCards = BattleLogic.SelfAllCardList;
                var remainCards = BattleLogic.SelfRemainCardList;
                Dictionary<string, LogicPet> logicPetDic = new Dictionary<string, LogicPet>();
                var allLiveObjects = BattleLogic.AllLiveObjects;
                for (int i = 0, count = allLiveObjects.Count; i < count; i++)
                {
                    LogicLiveObject liveObjcet = allLiveObjects.GetValueByIndex(i);
                    if (liveObjcet.LogicObjectType == LogicObjectType.Pet && liveObjcet.Camp == BattleLogic.SelfCamp)
                    {
                        LogicPet logicPet = liveObjcet as LogicPet;
                        logicPetDic[logicPet.PetIndex] = logicPet;
                    }
                }
                if (allCards != null)
                {
                    for (int i = 0, count = allCards.Count; i < count; i++)
                    {
                        LogicPetData data = allCards[i];
                        CardStateEnum state = CardStateEnum.StandBy;
                        if (!remainCards.Contains(data))
                        {
                            if (logicPetDic.TryGetValue(data.petIndex, out LogicPet logicPet))
                            {
                                state = logicPet.IsDead ? CardStateEnum.Dead : CardStateEnum.Battle;
                            }
                            else
                            {
                                state = CardStateEnum.Dead;
                            }
                        }
                        CardItemData cardData = new CardItemData(
                            data.petIndex,
                            data.petCfgId,
                            data.petLevel,
                            data.petRarity,
                            data.GemId,
                            data.petEvolutionLvl,
                            data.petType,
                            state,
                            data.HasBornSkill());
                        cardList.Add(cardData);
                    }
                }
            }
            return cardList;
        }

        /// <summary>
        /// 己方可上阵魔灵数量
        /// </summary>
        public int SelfCanDropPetNum => BattleLogic.SelfCanDropPetNum;
        /// <summary>
        /// 己方当前场上魔灵数
        /// </summary>
        public int SelfOnBattlePetNum => BattleLogic.SelfOnBattlePetNum;
        /// <summary>
        /// 己方剩余卡牌数量
        /// </summary>
        public int SelfRemainCardNum => BattleLogic.SelfRemainCardCount;
        #endregion


        #region 结算相关接口
        //胜利阵营
        public int WinCamp => BattleLogic.WinCamp;
        public RepeatedField<SC_FrameData> KeyFrames => BattleLogic.KeyFrames;
        //活动boss总伤害
        public Fix64 ActivityBossTotalDmg => BattleLogic.ActivityBossTotalDmg;
        public CS_BattleResult GetBattleResult()
        {
            CS_BattleResult tos = FightDataUtil.GetBattleResult(BattleLogic);
            return tos;
        }
        private BattleResultEnum WinCampToResult(WinCampEnum winCamp)
        {
            if (BattleLogic == null)
            {
                return BattleResultEnum.Null;
            }
            else
            {
                return BattleLogic.WinCampToResult(winCamp);
            }
        }

        public WinCampEnum ResultToWinCamp(BattleResultEnum result)
        {
            if (BattleLogic == null)
            {
                return WinCampEnum.Null;
            }
            else
            {
                return BattleLogic.ResultToWinCamp(result);
            }
        }

        /// <summary>
        /// 星级评价
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, bool> GetStarDic()
        {
            return BattleLogic == null ? null : BattleLogic.GetStarDic();
        }

        public int GetStarNum()
        {
            return BattleLogic.GetStarNum();
        }
        #endregion


        #region Misc
        //是否显示敌方血条
        public bool NeedShowEnemyHpBar => BattleLogic.EnemyHasBasement || BattleLogic.HasBoss;
        //战斗是否能操作
        public bool BattleCanManual
        {
            get
            {
                return IsInBattle && BattleLogic.CanManual(BattleLogic.SelfCamp);
            }
        }

        /// <summary>
        /// 当前战斗胜利条件描述
        /// </summary>
        /// <returns></returns>
        public string GetCurBattleWinDesc()
        {
            int fightMakeId = BattleLogic.FightStartData.fightMakeId;
            return _fightConfigManager.GetWinConditionDes(fightMakeId);
        }

        public string GetCurBattleName()
        {
            int fightMakeId = BattleLogic.FightStartData.fightMakeId;
            return _fightConfigManager.GetFightMakeName(fightMakeId);
        }
        #endregion
    }
}