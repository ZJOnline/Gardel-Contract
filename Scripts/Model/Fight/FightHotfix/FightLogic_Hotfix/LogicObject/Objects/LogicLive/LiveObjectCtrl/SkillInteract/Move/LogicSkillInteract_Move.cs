using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_Move : LogicSkillInteract_Base
{
    private SkillMoveInfo _moveInfo;
    private int _curReturnTimes;
    private int _forwardDir;
    private bool _isStart;

    private Fix64 _velocity;
    private Fix64 _duration;
    private FixVector3 _vVector = FixVector3.Zero;
    private Fix64 _tick;
    
    public LogicSkillInteract_Move(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        _isStart = false;
        _moveInfo = null;
    }

    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            if (_tick <= _duration)
            {
                _tick += deltaTime;
                MoveStep(deltaTime);
            }
            else
            {
                if (_curReturnTimes < _moveInfo.returnTimes)
                {
                    MoveOneTime();
                }
                else
                {
                    Stop();
                }
            }
        }
    }

    public void Start(SkillMoveInfo moveInfo)
    {
        Owner.CastEvent(LogicObjectEvent.SkillMove, moveInfo);
        _isStart = true;
        _moveInfo = moveInfo;
        _velocity = (Fix64)_moveInfo.velocity;
        _duration = (Fix64)_moveInfo.duration;
        _curReturnTimes = 0;
        _forwardDir = Owner.Forward == FaceDir.Right ? 1 : -1;
        MoveOneTime();
    }

    private void MoveOneTime()
    {
        _curReturnTimes++;
        var dir = _curReturnTimes % 2 == 0 ? -1 : 1;
        _vVector.x = _velocity * dir * _forwardDir;
        _tick = Fix64.Zero;
    }

    public override void Stop()
    {
        _isStart = false;
    }

    private void MoveStep(Fix64 deltaTime)
    {
        Owner.SetLogicPosCheckBound(Owner.LogicPos + _vVector * deltaTime, false, PosBoundType.All);
    }
}
