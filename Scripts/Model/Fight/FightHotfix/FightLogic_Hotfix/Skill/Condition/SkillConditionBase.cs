using ETHotfix;
using ETModel;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;

/// <summary>
/// 技能释放条件
/// </summary>
public class SkillConditionBase : ISkillNodeData
{
    public SKILL_CONDITION_TYPE conditionType;

    public virtual void FromJsonNode(JsonData json)
    {
        conditionType = (SKILL_CONDITION_TYPE)((int)json["conditionType"]);
    }

    public static SkillConditionBase InstanceSkillCondition(SKILL_CONDITION_TYPE conditionType)
    {
        SkillConditionBase skillCondition = null;
        switch (conditionType)
        {
            case SKILL_CONDITION_TYPE.And:
                skillCondition = new SkillConditionAnd();
                break;
            case SKILL_CONDITION_TYPE.Or:
                skillCondition = new SkillConditionOr();
                break;
            case SKILL_CONDITION_TYPE.None:
                skillCondition = new SkillConditionNone();
                break;
            case SKILL_CONDITION_TYPE.Odds:
                skillCondition = new SkillConditionOdds();
                break;
            case SKILL_CONDITION_TYPE.CurHp:
                skillCondition = new SkillConditionCurHp();
                break;
            case SKILL_CONDITION_TYPE.ReserveBullet:
                skillCondition = new SkillConditionReserveBullet();
                break;
            case SKILL_CONDITION_TYPE.EnemyNum:
                skillCondition = new SkillConditionEnemyNum();
                break;
            default:
                Log.Error($"no instance for {conditionType}");
                break;
        }
        skillCondition.conditionType = conditionType;
        return skillCondition;
    }

    public static SkillConditionBase InstanceSkillCondition(JsonData json)
    {
        var type = (SKILL_CONDITION_TYPE)((int)json["conditionType"]);
        var instance = InstanceSkillCondition(type);
        instance.FromJsonNode(json);
        return instance;
    }
}
