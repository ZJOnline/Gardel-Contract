using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class BuffFunc_AddBuffByDistance : BuffFuncBase
{
    private int _buffId;
    private int _formulaType;
    private List<Fix64> _formulaParams;

    private Fix64 _checkInterval;
    private readonly Fix64 INTERVAL = Fix64.One;

    private int _curStack;
    private bool _isUpdate;

    private LogicLiveObject _attacker;

    protected override void OnInit()
    {
        _buffId = (int)_args[1];
        _formulaType = (int)_args[2];
        _formulaParams = new List<Fix64>();
        for (var i = 3; i < _args.Count; i++)
        {
            _formulaParams.Add((Fix64)_args[i]);
        }

        _isUpdate = true;
        _attacker = _buff.Attacker;
        _attacker.EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnAttackerKilled);
    }

    protected override void OnDispose()
    {
        _attacker.EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.Killed, OnAttackerKilled);
        _checkInterval = Fix64.Zero;
        _curStack = 0;
        _attacker = null;
    }

    protected override void OnTrigger()
    {
    }

    public override void OnUpdate(Fix64 deltaTime)
    {
        if (_isUpdate)
        {
            _checkInterval -= deltaTime;
            if (_checkInterval <= Fix64.Zero)
            {
                _checkInterval = INTERVAL;
                int stack = CaculateStack();
                if (stack != _curStack)
                {
                    int diffStack = stack - _curStack;
                    _curStack = stack;
                    if (diffStack > 0)
                    {
                        BuffProcessor.AttachBuff(Owner, _buffId, BuffAttacker, diffStack);
                    }
                    else
                    {
                        Owner.RemoveBuffByAttacker(BuffAttacker, _buffId, -diffStack);
                    }
                }
            }
        }
    }

    private void OnAttackerKilled(LogicLiveObject attacker)
    {
        _isUpdate = false;
        Owner.RemoveBuffByAttacker(BuffAttacker, _buffId, _curStack);
    }

    private int CaculateStack()
    {
        Fix64 distance = Fix64.Abs(Owner.LogicPosX - BuffAttacker.LogicPosX);
        int stack = 1;
        switch (_formulaType)
        {
            case 1:
                stack = Formula1(distance);
                break;
            case 2:
                stack = Formula2(distance);
                break;
        }
        if(stack < 0)
        {
            stack = 0;
        }
        return stack;
    }

    private int Formula1(Fix64 distance)
    {
        return (int)Fix64.Ceiling(distance * _formulaParams[0]);
    }

    private int Formula2(Fix64 distance)
    {
        return (int)_formulaParams[1] - (int)Fix64.Ceiling(distance * _formulaParams[0]);
    }
}
