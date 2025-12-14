using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveObjectBornOrDieAudio : LiveObjectBornOrDieBase
{
    private int _audioId;
    public override void OnReset(Fix64 beginTime, Fix64 duration, params object[] arg)
    {
        base.OnReset(beginTime, duration, arg);
        _audioId = (int)arg[0];
    }

    protected override void OnBegin()
    {
        base.OnBegin();
        _ctrl.LogicLiveObject.BattleLogic.CastEvent(BattleEvent.PlayAudio, _audioId);
    }

    protected override void OnDisposeByChild()
    {
        OnFinish();
        base.OnDisposeByChild();
    }

    protected override void OnFinish()
    {
        base.OnFinish();
    }
}
