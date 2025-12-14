using FightLogic_Hotfix.Scripts.LogicObject;
using static LogicEventCtrl;

public class Halo_TargetKilled : Halo_Base
{
    public override HaloType HaloType => HaloType.TargetKilled;

    protected override void OnInit()
    {
        Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventId.SkillKillEnemy, OnKillEnemy);
    }

    protected override void OnDispose()
    {
        Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventId.SkillKillEnemy, OnKillEnemy);
    }

    private void OnKillEnemy(LogicLiveObject enemy)
    {
        if(LogicObjectUtil.IsTargetInRange(Owner, enemy, _range))
        {
            DoSkillEffectList(enemy);
        }
    }
}
