using ETModel;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class ResultParamListener_BossRemainHpRate : ResultParamListenerBase
{
    protected override void OnInit()
    {
    }

    protected override void OnDispose()
    {
    }

    public override long GetValue()
    {
        Fix64 maxHp = _battleLogic.BossMaxHp;
        if (maxHp == Fix64.Zero)
            return 0;
        else
            return (long)(_battleLogic.BossCurHp / _battleLogic.BossMaxHp * Fix64.Thousand);
    }
}
