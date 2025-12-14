using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTriggerListener_ReduceHp : SkillTriggerListenerBase
{
    private bool _needRevert;
    private Fix64 _persent;

    private int _triggeredCount;//已触发的次数

    protected override void OnInit()
    {
        _needRevert = _args[1] == 1;
        _persent = (Fix64)_args[2];
        Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
        Check();
    }

    protected override void OnDispose()
    {
        Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
        if (_needRevert && _triggeredCount > 0)
        {
            OnRevertTrigger(_triggeredCount);
            _triggeredCount = 0;
        }
    }

    public override LogicLiveObject GetSkillEffectTarget()
    {
        return _trigger.Attacker;
    }

    private void OnChangeCurHp()
    {
        Check();
    }

    private void Check()
    {
        if (Owner.MaxHp <= Fix64.Zero)
            return;
        Fix64 reducePersent = (Owner.MaxHp - Owner.CurHp) / Owner.MaxHp * PropertyUtil.PERSCENT_RATE;
        int needTriggerCount = (int)(reducePersent / _persent);
        if (_triggeredCount > needTriggerCount)//血量恢复
        {
            if (_needRevert)
            {
                OnRevertTrigger(_triggeredCount - needTriggerCount);
                _triggeredCount = needTriggerCount;
            }
        }
        else if (_triggeredCount < needTriggerCount)//血量减少，继续触发
        {
            bool isTriggerSucc = OnTrigger(needTriggerCount - _triggeredCount);
            if (isTriggerSucc)
            {
                _triggeredCount = needTriggerCount;
            }
        }
    }
}
