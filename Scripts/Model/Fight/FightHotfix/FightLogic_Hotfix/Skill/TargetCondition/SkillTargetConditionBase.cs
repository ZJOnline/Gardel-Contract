using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillTargetConditionBase : IDeserializeJson
{
    public SKILL_TARGET_CONDITION_TYPE type; 
    public virtual void FromJsonNode(JsonData json)
    {
        type = (SKILL_TARGET_CONDITION_TYPE)json["type"].toInt();
    }

    protected virtual void FromConfig(List<int> config)
    {

    }

    public static SkillTargetConditionBase InstanceSkillTargetCondition(SKILL_TARGET_CONDITION_TYPE type)
    {
        SkillTargetConditionBase targetCondition = null;
        switch (type)
        {
            case SKILL_TARGET_CONDITION_TYPE.Camp:
                targetCondition = new SkillTargetCondition_Camp();
                break;
            case SKILL_TARGET_CONDITION_TYPE.CurHp:
                targetCondition = new SkillTargetCondition_CurHp();
                break;
            case SKILL_TARGET_CONDITION_TYPE.Property:
                targetCondition = new SkillTargetCondition_Property();
                break;
            case SKILL_TARGET_CONDITION_TYPE.SpecialState:
                targetCondition = new SkillTargetCondition_SpecialState();
                break;
            case SKILL_TARGET_CONDITION_TYPE.Buff:
                targetCondition = new SkillTargetCondition_Buff();
                break;
            case SKILL_TARGET_CONDITION_TYPE.HasBuffByBenefitType:
                targetCondition = new SkillTargetCondition_HasBuffByBenefitType();
                break;
            case SKILL_TARGET_CONDITION_TYPE.HasBuffByControlType:
                targetCondition = new SkillTargetCondition_HasBuffByControlType();
                break;
            case SKILL_TARGET_CONDITION_TYPE.Boss:
                targetCondition = new SkillTargetCondition_Boss();
                break;
            case SKILL_TARGET_CONDITION_TYPE.Distance:
                targetCondition = new SkillTargetCondition_Distance();
                break;
            case SKILL_TARGET_CONDITION_TYPE.DistanceSkillPos:
                targetCondition = new SkillTargetCondition_DistanceSkillPos();
                break;
        }
        targetCondition.type = type;
        return targetCondition;
    }

    public static SkillTargetConditionBase InstanceSkillTargetCondition(JsonData json)
    {
        var type = (SKILL_TARGET_CONDITION_TYPE)((int)json["type"]);
        var instance = InstanceSkillTargetCondition(type);
        return instance;
    }

    public static SkillTargetConditionBase InstanceSkillTargetCondition(List<int> config)
    {
        var type = (SKILL_TARGET_CONDITION_TYPE)config[0];
        var instance = InstanceSkillTargetCondition(type);
        instance.FromConfig(config);
        return instance;
    }
}
