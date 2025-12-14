using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillHitRandomNode : SkillHitControlNode
{
    public List<int> weightList = new List<int>();

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);

        weightList.Clear();
        var wightListJson = json["weightList"];
        for (int i = 0; i < wightListJson.Count; i++)
        {
            var weight = wightListJson[i].toInt();
            weightList.Add(weight);
        }

        children.Clear();
        var list = json["children"];
        for (int i = 0; i < list.Count; i++)
        {
            var child = InstanceHitNode(list[i]);
            AddChild(child);
        }
    }
}
