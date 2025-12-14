using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using LitJson;

public class SkillEventChain : SkillEventBase
{
    public ChainInfo chainInfo = new ChainInfo();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        chainInfo.FromJsonNode(json["chainInfo"]);
    }
}
