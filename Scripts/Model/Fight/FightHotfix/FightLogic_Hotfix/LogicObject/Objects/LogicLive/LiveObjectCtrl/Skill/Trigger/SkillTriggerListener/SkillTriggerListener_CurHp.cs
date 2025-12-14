using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTriggerListener_CurHp : SkillTriggerListenerBase
{
    private bool _needRevert;
    private bool _isRange;
    private COMPARE_OP _compareOp1;
    private Fix64 _persent1;
    private COMPARE_OP _compareOp2;
    private Fix64 _persent2;

    private bool _isTriggered;//是否已触发
    private bool _isSuccTriggered;//是否已成功触发

    protected override void OnInit()
    {
        _needRevert = _args[1] == 1;
        _isRange = _args.Count >= 6;
        _compareOp1 = (COMPARE_OP)_args[2];
        _persent1 = (Fix64)_args[3];
        if(_isRange)
        {
            _compareOp2 = (COMPARE_OP)_args[4];
            _persent2 = (Fix64)_args[5];
        }
        Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
        Check();
    }

    protected override void OnDispose()
    {
        Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
        if (_isSuccTriggered && _needRevert)
        {
            OnRevertTrigger();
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
        bool bol = CheckCurHp(_compareOp1, _persent1);
        if(_isRange)
        {
            bol &= CheckCurHp(_compareOp2, _persent2);
        }

        if (bol)
        {
            if(!_isTriggered)
            {
                _isSuccTriggered = OnTrigger();
                _isTriggered = true;
            }
        }
        else
        {
            if(_isTriggered)
            {
                _isTriggered = false;
                if (_isSuccTriggered && _needRevert)
                {
                    OnRevertTrigger();
                }
            }
        }
    }

    private bool CheckCurHp(COMPARE_OP compareOp, Fix64 persent)
    {
        Fix64 curRate = Owner.CurHpPersentRate;
        return FightFormula.CompareByOp(curRate, persent, compareOp);
    }

    
}
