using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class BuffTriggerTime_BuffOverlap : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.OnActiveAction += OnStackBuff;
    }

    protected override void OnDispose()
    {
        _buffBase.OnActiveAction -= OnStackBuff;
    }

    private void OnStackBuff()
    {
        Trigger();
    }
}
