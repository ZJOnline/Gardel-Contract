using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillTargetPriorityBase
{
    public SKILL_TARGET_PRIORITY_TYPE priorityType;
    public bool isReverse;

    public virtual void FromJsonNode(JsonData json)
    {
        priorityType = (SKILL_TARGET_PRIORITY_TYPE)((int)json["priorityType"]);
        isReverse = json["isReverse"].toBool();
    }

    public static SkillTargetPriorityBase InstanceSkillTargetPriority(SKILL_TARGET_PRIORITY_TYPE priorityType)
    {
        SkillTargetPriorityBase skillTargetPriority = null;
        switch (priorityType)
        {
            case SKILL_TARGET_PRIORITY_TYPE.Random:
                skillTargetPriority = new SkillTargetPriorityRandom();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.Distance:
                skillTargetPriority = new SkillTargetPriorityDistance();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.CurHp:
                skillTargetPriority = new SkillTargetPriorityCurHp();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.Property:
                skillTargetPriority = new SkillTargetPriorityProperty();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.PetType:
                skillTargetPriority = new SkillTargetPriorityPetType();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.CurHpRate:
                skillTargetPriority = new SkillTargetPriorityCurHpRate();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.DistanceSkillPos:
                skillTargetPriority = new SkillTargetPriorityDistanceSkillPos();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.Concentrated:
                skillTargetPriority = new SkillTargetPriorityConcentrated();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.SpecialState:
                skillTargetPriority = new SkillTargetPrioritySpecialState();
                break;
            case SKILL_TARGET_PRIORITY_TYPE.Front:
                skillTargetPriority = new SkillTargetPriorityFront();
                break;
        }
        skillTargetPriority.priorityType = priorityType;
        return skillTargetPriority;
    }

    public static SkillTargetPriorityBase InstanceSkillTargetPriority(JsonData json)
    {
        var type = (SKILL_TARGET_PRIORITY_TYPE)((int)json["priorityType"]);
        var instance = InstanceSkillTargetPriority(type);
        return instance;
    }
}
