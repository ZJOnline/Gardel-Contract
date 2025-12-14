using System.Collections.Generic;

public class SkillConAndChecker : SkillConBaseChecker
{
    private List<SkillConBaseChecker> _checkerList;
    public override bool IsMatch()
    {
        for (int i = 0, count = _checkerList.Count; i < count; i++)
        {
            if (!_checkerList[i].IsMatch())
            {
                return false;
            }
        }
        return true;
    }

    protected override void OnDispose()
    {
        for (int i = 0, count = _checkerList.Count; i < count; i++)
        {
            _checkerList[i].Dispose();
        }
        _checkerList.Clear();
        _checkerList = null;
    }

    protected override void OnInit(SkillConditionBase condition)
    {
        _checkerList = new List<SkillConBaseChecker>();
        SkillConditionAnd conditionAnd = condition as SkillConditionAnd;
        for (int i = 0, count = conditionAnd.GetChildrenCount(); i < count; i++)
        {
            var ckecker = InstanceChecker(_logicSkill, conditionAnd.GetChild<SkillConditionBase>(i), _triggerAction);
            _checkerList.Add(ckecker);
        }
    }
}
