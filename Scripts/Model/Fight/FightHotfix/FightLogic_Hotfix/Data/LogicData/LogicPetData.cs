using Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public class LogicPetData : LogicLiveData
    {
        public string petIndex;//正数为服务端传的玩家宠物索引，负数为怪物索引
        public int onBattleIndex;//上场顺序
        public int petCfgId;
        public int petLevel;//等级
        public int petRarity;//品质
        public int petUpLvl;//觉醒
        public int petEvolutionLvl;//进化
        public bool isBoss;
        public string GemId;
        public int name;
        public List<int> initBuffList;
        public Fix64 scale = Fix64.One;
        public long ability;//战力
        /// <summary>
        /// 0 普通 1 助阵
        /// </summary>
        public int petType;

        /// <summary>
        /// 初始属性值
        /// </summary>
        public Dictionary<AttributeEnum, Fix64> initProValueDic = new Dictionary<AttributeEnum, Fix64>();
        /// <summary> 
        /// 初始属性百分比
        /// </summary>
        public Dictionary<AttributeEnum, Fix64> initProPersentDic = new Dictionary<AttributeEnum, Fix64>();
        /// <summary>
        /// 初始血量比例
        /// </summary>
        public Fix64 initCurHpRate = Fix64.One;

        public override LogicObjectType type => LogicObjectType.Pet;

        public bool HasBornSkill()
        {
            foreach (var skillData in skillList)
            {
                PetSkillConfig skillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[skillData.skillId];
                if (skillConfig.kind == (int)SkillKindEnum.Born)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
