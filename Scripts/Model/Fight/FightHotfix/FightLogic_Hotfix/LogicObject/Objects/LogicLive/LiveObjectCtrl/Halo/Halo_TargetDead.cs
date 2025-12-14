using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;

public class Halo_TargetDead : Halo_Base
{
    public override HaloType HaloType => HaloType.TargetDead;

    protected override void OnInit()
    {
        Owner.BattleLogic.EventComponent.Regist(ETModel.EventId.LiveObjectDead, OnLiveObjectDead);
    }

    protected override void OnDispose()
    {
        Owner.BattleLogic.EventComponent.UnRegist(ETModel.EventId.LiveObjectDead, OnLiveObjectDead);
    }

    private void OnLiveObjectDead(object param)
    {
        LogicLiveObject liveObject = param as LogicLiveObject;
        if (LogicObjectUtil.IsTargetCamp(_campMask, Owner, liveObject)
            && LogicObjectUtil.IsTargetInRange(Owner, liveObject, _range))
        {
            DoSkillEffectList(liveObject);
        }
    }
}
