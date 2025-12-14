using LitJson;
using System.Collections.Generic;

public class SkillHitParallelNode : SkillHitControlNode
{
    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);

        children.Clear();
        var list = json["children"];
        for (int i = 0; i < list.Count; i++)
        {
            var child = InstanceHitNode(list[i]);
            AddChild(child);
        }
    }
}
