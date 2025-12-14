using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;

public class LiveUnitSkillInteract_Move : LiveUnitSkillInteract_Base
{
    private SkillMoveInfo _moveInfo;
    private int _curReturnTimes;
    private int _forwardDir;
    private bool _isStart;

    private Vector3 _vVector = Vector3.zero;
    private float _tick;

    public LiveUnitSkillInteract_Move(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        _isStart = false;
        _moveInfo = null;
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            if (_tick <= _moveInfo.duration)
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
                    FinishMove();
                }
            }
        }
    }

    public void Start(SkillMoveInfo moveInfo)
    {
        _isStart = true;
        _moveInfo = moveInfo;
        _curReturnTimes = 0;
        _forwardDir = Owner.LogicLiveObject.Forward == FaceDir.Right ? 1 : -1;
        MoveOneTime();
    }

    private void MoveOneTime()
    {
        _curReturnTimes++;
        var dir = _curReturnTimes % 2 == 0 ? -1 : 1;
        _vVector.x = _moveInfo.velocity * dir * _forwardDir;
        _tick = 0;
        Owner.LogicLiveObject.FaceTo(_vVector.x >= 0 ? FaceDir.Right : FaceDir.Left);
    }

    private void FinishMove()
    {
        _isStart = false;
    }

    private void MoveStep(float deltaTime)
    {
        Owner.AddPosition3D(_vVector * deltaTime);
    }
}
