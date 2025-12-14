using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace FightLogic_Hotfix.Scripts.Data
{
    public class FightStartData
    {
        /// <summary>
        /// 播放模式
        /// </summary>
        public BattlePlayMode playMode;
        /// <summary>
        /// 是否是纯客户端战斗
        /// </summary>
        public bool isClientBattle;
        /// <summary>
        /// 战斗id
        /// </summary>
        public long battleId;
        /// <summary>
        /// 己方阵营
        /// </summary>
        public CampEnum camp;
        /// <summary>
        /// 战斗类型
        /// </summary>
        public C_BattleTypeEnum battleType;
        /// <summary>
        /// 战斗子类型（对应BattleSubTypeEnum）
        /// </summary>
        public int battleSubType;
        /// <summary>
        /// 玩法类型
        /// </summary>
        public BattleRuleEnum ruleType;
        /// <summary>
        /// 战斗配置id
        /// </summary>
        public int fightMakeId;
        /// <summary>
        /// 玩家数据
        /// </summary>
        public List<C_BattlePlayerInfo> playerInfoList;
        /// <summary>
        /// 战斗结算参数
        /// </summary>
        public RepeatedField<FightParamTypeEnum> fightParams;
        /// <summary>
        /// 随机种子
        /// </summary>
        public long randSeed;
        /// <summary>
        /// 阵营额外数据
        /// </summary>
        public Dictionary<CampEnum, C_CampExtendInfo> campExtendInfo;
        /// <summary>
        /// 怪物剩余阵容
        /// </summary>
        public Dictionary<string, C_BattleRemainPet> remainMonsters;
        /// <summary>
        /// 怪物动态等级
        /// </summary>
        public int monsterDynamicLvl;
        /// <summary>
        /// 是否自动战斗
        /// </summary>
        public bool openExternalAuto;
        /// <summary>
        /// 操作关键帧，用于验证或回放
        /// </summary>
        public Dictionary<int, SC_FrameData> frameDic;
        /// <summary>
        /// 结束帧
        /// </summary>
        public int endFrameIndex;
        /// <summary>
        /// 首场客户端战斗id
        /// </summary>
        public int virtualFightId;

        public bool SetKeyFrames(RepeatedField<SC_FrameData> keyFrames)
        {
            if (frameDic == null)
            {
                frameDic = new Dictionary<int, SC_FrameData>();
                SC_FrameData frameData;
                for (var i = 0; i < keyFrames.Count; i++)
                {
                    frameData = keyFrames[i];
                    frameDic[frameData.FrameIndex] = frameData;
                }
                return true;
            }
            return false;
        }
    }

    public class C_BattlePlayerInfo
    {
        public C_PlayerBaseInfo playerBaseInfo;//玩家基础数据
        public Dictionary<int, long> playerExtDataDict;//玩家额外数据(key为PlayerExtDataEnum)
        public CampEnum camp;
        public bool isInternalAuto;//是否托管
        public List<PetSkillData> playerSkillList;
        public List<LogicPetData> petList;
        public List<LogicPetData> friendHelpPets;
    }

    public class C_PlayerBaseInfo
    {
        public string playerId;
        public string playerName;
        public int level;
        public int avatar;
        public int avatarBorder;
        public int avatarBorderRank;
        public int titleId;
        public int playerNameId;
        public int newTitleId;
    }

    public class C_CampExtendInfo
    {
        /// <summary>
        /// 宠物附加属性
        /// </summary>
        public Dictionary<int, Fix64> extendProp;
        /// <summary>
        /// 宠物附加buff
        /// </summary>
        public DictList<int, int> extendBuff;
        /// <summary>
        /// 限制同时上场宠物数量
        /// </summary>
        public int OnBattlePetMaxNum;
    }

    public class C_BattleRemainPet
    {
        public string petId;
        public CampEnum camp;
        public Fix64 remainHpRate;//剩余血量比例
    }

    public enum CampEnum
    {
        None = -1,
        Blue = 1,//左
        Red = 2,//右
    }

    //与BattleTypeEnum对应
    public enum C_BattleTypeEnum
    {
        Null = 0,
        PVE = 1,
        PVP = 2,
    }

    //宠物属性，与FightAttribute配置对应
    public enum AttributeEnum
    {
        [Description("攻击")]
        Attack = 1,
        [Description("防御")]
        Defensive = 2,
        [Description("血量")]
        Health = 3,//宠物最大血量
        [Description("暴击")]
        Critical = 4,
        [Description("暴伤")]
        CriticalPower = 5,
        [Description("命中")]
        Accuracy = 6,
        [Description("闪避")]
        Miss = 7,
        [Description("移速")]
        Speed = 8,
        [Description("攻速")]
        AttackSpeed = 9,
        [Description("受击者免伤比")]
        DefReduceDmg = 10,
        [Description("攻击者增伤比")]
        AtkAddDmg = 11,
        [Description("治疗比")]
        Cure = 12,
        [Description("被治疗比")]
        Cured = 13,
        [Description("吸血比")]
        Suck = 14,
        [Description("反伤比")]
        Rebound = 15,
        [Description("无视防御比")]
        IgnorDefense = 16,
        [Description("抗暴击")]
        AntiCritical = 17,
        [Description("免暴伤")]
        AntiCriticalPower = 18,
        [Description("韧性")]
        Tenacity = 19,
        [Description("受击致死伤害转化率")]
        DefendSublethalDamage = 20,
        [Description("攻击致死伤害转化率")]
        AttackSublethalDamage = 21,
        [Description("受伤回复魔晶值效果提升率")]
        ReduceSkillCdPerHitedRate = 22,
        [Description("魔晶值积攒速度提升率")]
        UltimateSkillCdRate = 23,
        [Description("范围技能攻击伤害增伤率")]
        RangeSkillAtkAddDmg = 24,
        [Description("范围技能受击伤害增伤率")]
        RangeSkillDefAddDmg = 25,
        [Description("必命中")]
        MustAccuracy = 26,
        [Description("抗必命中")]
        AntiMustAccuracy = 27,
        [Description("战斗天平:暴击")]
        BalanceCritical = 104,
        [Description("战斗天平:暴伤")]
        BalanceCriticalPower = 105,
        [Description("战斗天平:闪避")]
        BalanceMiss = 107,
    }


}
