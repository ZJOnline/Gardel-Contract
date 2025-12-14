using LitJson;
using System.Collections.Generic;

public class SkillHitConditionNode : SkillHitControlNode
{
    public List<SkillHitNodeConditionBase> conditionList = new List<SkillHitNodeConditionBase>();
    public SkillHitBaseNode matchNode;
    public SkillHitBaseNode unMatchNode;

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);

        conditionList.Clear();
        var conditionListJson = json["conditionList"];
        for (var i = 0; i < conditionListJson.Count; i++)
        {
            var condition = SkillHitNodeConditionBase.InstanceSkillHitNodeCondition(conditionListJson[i]);
            condition.FromJsonNode(conditionListJson[i]);
            conditionList.Add(condition);
        }

        matchNode = InstanceHitNode(json["matchNode"]);
        unMatchNode = InstanceHitNode(json["unMatchNode"]);
    }
}
