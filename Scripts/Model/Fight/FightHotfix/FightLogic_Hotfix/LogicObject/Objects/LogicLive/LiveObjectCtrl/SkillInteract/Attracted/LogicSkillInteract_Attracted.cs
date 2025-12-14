using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_Attracted : LogicSkillInteract_Base
{
    private bool _isStart;
    private LogicLiveObject _attacker;
    private Fix64 _velocity;
    private Fix64 _gap;
    public LogicSkillInteract_Attracted(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        _attacker = null;
        _isStart = false;
    }

    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            var diff = _attacker.LogicPos - Owner.LogicPos;
            var distance = FixVector3.Magnitude(diff);
            var step = _velocity * deltaTime;
            if (distance - step <= _gap)
            {
                Owner.SetLogicPosCheckBound(_attacker.LogicPos - _gap * diff.GetNormalized(), true, PosBoundType.All);
                StopByAttacker(_attacker);
            }
            else
            {
                Owner.SetLogicPosOnly(Owner.LogicPos + step * diff.GetNormalized());
            }
        }
    }

    public void Start(SkillAttractedInfo attractedInfo)
    {
        if (!_isStart)
        {
            Owner.AddSpecialState(FightSpecialStateEnum.Palsy);
            _isStart = true;
            _attacker = attractedInfo.attacker;
            _velocity = (Fix64)attractedInfo.velocity;
            _gap = (Fix64)attractedInfo.gap;
            Owner.CastEvent(LogicObjectEvent.Attracted, attractedInfo);
        }

    }

    public void StopByAttacker(LogicLiveObject attacker)
    {
        if (_attacker == null || _attacker.Gid == attacker.Gid)
        {
            Stop();
        }
    }

    public override void Stop()
    {
        if (_isStart)
        {
            Owner.RemoveSpecialState(FightSpecialStateEnum.Palsy);
            _isStart = false;
        }
    }
}
