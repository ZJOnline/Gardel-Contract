using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitHitNode : SkillHitActionNode
{
    //技能效果索引
    public int abilityIndex;
    public SkillBodyFxInfo bodyEffectInfo = new SkillBodyFxInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        abilityIndex = json["abilityIndex"].toInt();
        bodyEffectInfo.FromJsonNode(json["bodyEffectInfo"]);
    }
}
