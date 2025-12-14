using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillConditionEnemyNum : SkillConditionBase
{
    public COMPARE_OP compareOp = COMPARE_OP.Greater;
    public int num;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        compareOp = (COMPARE_OP)json["compareOp"].toInt();
        num = json["num"].toInt();
    }
}
