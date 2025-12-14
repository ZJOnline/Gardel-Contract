using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class AOEEffectInfo : IDeserializeJson
{
    public SKILL_AOE_EFFECT_TYPE aoeEffectType = SKILL_AOE_EFFECT_TYPE.Range;
    public SkillFxInfo skillEffectInfo = new SkillFxInfo();
    public int effectPoint;
    public bool isFollowAOE = true;

    public void FromJsonNode(JsonData json)
    {
        aoeEffectType = (SKILL_AOE_EFFECT_TYPE)json["aoeEffectType"].toInt();
        skillEffectInfo.FromJsonNode(json["skillEffectInfo"]);
        effectPoint = json["effectPoint"].toInt();
        isFollowAOE = json["isFollowAOE"].toBool(true);
    }
}
