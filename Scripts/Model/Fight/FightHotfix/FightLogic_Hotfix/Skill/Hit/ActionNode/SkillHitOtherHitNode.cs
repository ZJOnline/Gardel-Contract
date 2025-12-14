using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillHitOtherHitNode : SkillHitActionNode
{
    //其他技能
    public int skillId;
    //技能效果索引
    public int abilityIndex;
    public SkillBodyFxInfo bodyEffectInfo = new SkillBodyFxInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        skillId = json["skillId"].toInt();
        abilityIndex = json["abilityIndex"].toInt();
        bodyEffectInfo.FromJsonNode(json["bodyEffectInfo"]);
    }
}
