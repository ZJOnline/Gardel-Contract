using FightLogic_Hotfix.Scripts.LogicObject;
using static LogicEventCtrl;

public class BuffTriggerTime_SkillKillEnemy : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventId.SkillKillEnemy, OnSkillKillEnemy);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.SkillKillEnemy, OnSkillKillEnemy);
    }

    private void OnSkillKillEnemy(LogicLiveObject enemy)
    {
        Trigger();
    }
}
