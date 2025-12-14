using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public class LogicAOEData : LogicDataBase
    {
        /// <summary>
        /// 技能ID
        /// </summary>
        public int skillId;
        /// <summary>
        /// 技能等级
        /// </summary>
        public int skillLv;
        /// <summary>
        /// 释放者
        /// </summary>
        public LogicLiveObject caster;
        /// <summary>
        /// 释放者阵营
        /// </summary>
        public CampEnum casterCamp;
        /// <summary>
        /// AOE配置
        /// </summary>
        public AOEInfo aoeInfo;
        /// <summary>
        /// 固定位置
        /// </summary>
        public FixVector3? fixedLocation;
        /// <summary>
        /// 固定的定位
        /// </summary>
        //public AOELocation? fixedLocation;
        /// <summary>
        /// AOE的触发者,null:则为Caster
        /// </summary>
        //public EntityBase trigger;
        /// <summary>
        /// 是否忽略触发者
        /// </summary>
        //public bool ignoreTrigger;
        /// <summary>
        /// 伤害的来源
        /// </summary>
        //public FightExt.DamageSourceType sourceType;


        /// <summary>
        /// 只命中一个有效目标的GID
        /// </summary>
        //public long SingleTargetGID;
        /// <summary>
        /// 只命中一个有效目标时，是否包含施放者自身
        /// </summary>
        //public bool SingleTargetAndSelf;

        public override LogicObjectType type => LogicObjectType.AOE;
    }
}
