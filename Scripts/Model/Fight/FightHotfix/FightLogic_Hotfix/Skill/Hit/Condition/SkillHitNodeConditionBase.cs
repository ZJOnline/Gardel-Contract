using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitNodeConditionBase
{
    public SKILL_HITNODE_CONDITION_TYPE type;
    public virtual void FromJsonNode(JsonData json)
    {
        type = (SKILL_HITNODE_CONDITION_TYPE)json["type"].toInt();
    }

    public static SkillHitNodeConditionBase InstanceSkillHitNodeCondition(SKILL_HITNODE_CONDITION_TYPE type)
    {
        SkillHitNodeConditionBase hitNodeCondition = null;
        switch (type)
        {
            case SKILL_HITNODE_CONDITION_TYPE.IsSkillTarget:
                hitNodeCondition = new SkillHitNodeCondition_IsSkillTarget();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.TargetCamp:
                hitNodeCondition = new SkillHitNodeCondition_TargetCamp();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.CurHpCompare:
                hitNodeCondition = new SkillHitNodeCondition_CurHpCompare();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.PropertyCompare:
                hitNodeCondition = new SkillHitNodeCondition_PropertyCompare();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.OwnSkill:
                hitNodeCondition = new SkillHitNodeCondition_OwnSkill();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.OwnSpecialState:
                hitNodeCondition = new SkillHitNodeCondition_OwnSpecialState();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.OwnBuff:
                hitNodeCondition = new SkillHitNodeCondition_OwnBuff();
                break;
            case SKILL_HITNODE_CONDITION_TYPE.Behind:
                hitNodeCondition = new SkillHitNodeCondition_Behind();
                break;
        }
        hitNodeCondition.type = type;
        return hitNodeCondition;
    }

    public static SkillHitNodeConditionBase InstanceSkillHitNodeCondition(JsonData json)
    {
        var type = (SKILL_HITNODE_CONDITION_TYPE)((int)json["type"]);
        var instance = InstanceSkillHitNodeCondition(type);
        return instance;
    }
}
