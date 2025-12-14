using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventSummon : SkillEventBase
{
    public int summonCfgId;
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        summonCfgId = json["summonCfgId"].toInt();
    }
}
