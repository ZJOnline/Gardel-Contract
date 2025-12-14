using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

public class SkillEventRandom : SkillEventBase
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
    }

    protected override void AddChild(SkillEventBase skillEvent)
    {
        base.AddChild(skillEvent);
        weightList.Add(1);
    }

    protected override void ClearChild()
    {
        base.ClearChild();
        weightList.Clear();
    }

    protected override void InsertChild(int index, SkillEventBase skillEvent)
    {
        base.InsertChild(index, skillEvent);
        weightList.Insert(index, 1);
    }

    protected override void RemoveChild(SkillEventBase skillEvent)
    {
        int index = children.IndexOf(skillEvent);
        base.RemoveChild(skillEvent);
        weightList.RemoveAt(index);
    }

    protected override void RemoveChildAt(int index)
    {
        base.RemoveChildAt(index);
        weightList.RemoveAt(index);
    }
}
