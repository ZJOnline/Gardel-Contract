using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Skill
{
    /// <summary>
    /// 宠物技能数据
    /// </summary>
    public struct PetSkillData
    {
        public int skillId;
        public int skillLevel;
    }

    /// <summary>
    /// 技能效果数据
    /// </summary>
    public struct SkillEffectInfo
    {
        public SkillEffectBase skillEffect;
        public SkillBodyFxInfo bodyEffectInfo;
    }

    /// <summary>
    /// 技能命中数据
    /// </summary>
    public struct SkillHitInfo
    {
        public LogicLiveObject target;
        public List<SkillEffectInfo> skillEffectInfoList;
    }

    /// <summary>
    /// 宠物技能类型
    /// </summary>
    public enum SkillType
    {
        Passive = 0,//被动
        Active = 1,//主动
    }

    /// <summary>
    /// 宠物技能类别
    /// </summary>
    public enum SkillKindEnum
    {
        None,
        GeneralAttack,//普攻
        Ultimate,//必杀技
        Born,//出场技
        Evolution,//进化技
    }

    /// <summary>
    /// 技能标签（位操作）
    /// </summary>
    public enum SkillFlag
    {
        Range = 1,//范围技
    }

    public class SkillReleaseData
    {
        public LogicSkill logicSkill;
        public LogicLiveObject target;
    }
}
