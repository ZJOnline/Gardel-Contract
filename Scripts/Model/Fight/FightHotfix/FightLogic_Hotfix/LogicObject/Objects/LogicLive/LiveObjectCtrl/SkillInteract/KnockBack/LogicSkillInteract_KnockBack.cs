using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_KnockBack : LogicSkillInteract_Base
{
    private bool _isStart;
    private SkillKnockBackInfo _knockBackInfo;
    private Fix64 _tick;
    private FixVector3 _velocity;

    public LogicSkillInteract_KnockBack(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        _isStart = false;
        _knockBackInfo = null;
    }

    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            _tick += deltaTime;
            if (_tick <= _knockBackInfo.duration)
            {
                KnockBack(deltaTime);
            }
            else
            {
                Stop();
            }
        }
    }

    public void Start(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
    {
        Stop();
        _isStart = true;
        _knockBackInfo = knockBackInfo;
        _tick = Fix64.Zero;

        int attackerDir = attacker.LogicPosX <= Owner.LogicPosX ? 1 : -1;
        _velocity = new FixVector3(_knockBackInfo.velocity * attackerDir, Fix64.Zero, Fix64.Zero);
        Owner.CastEvent(LogicObjectEvent.KnockBack, attacker, knockBackInfo);
        Owner.AddSpecialState(FightSpecialStateEnum.Dizzy);
    }

    public override void Stop()
    {
        if(_isStart)
        {
            _isStart = false;
            Owner.RemoveSpecialState(FightSpecialStateEnum.Dizzy);
        }
    }

    private void KnockBack(Fix64 deltaTime)
    {
        Owner.SetLogicPosCheckBound(Owner.LogicPos + _velocity * deltaTime, false, PosBoundType.X);
    }
}
