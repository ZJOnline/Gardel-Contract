using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventHitSelf : SkillEventBase
{
    public SkillHitBaseNode hitNode = SkillHitBaseNode.InstanceHitNode(SKILL_HIT_NODE_TYPE.ActionHit);
    public bool isEndCancel; //技能结束时是否取消此效果

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        hitNode = SkillHitBaseNode.InstanceHitNode(json["hitNode"]);
        isEndCancel = json["isEndCancel"].toBool();
    }
}
