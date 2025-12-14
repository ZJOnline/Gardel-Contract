using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using UnityEngine;

public class LiveUnitSkillInteract_KnockBack : LiveUnitSkillInteract_Base
{
    private bool _isStart;
    private LogicLiveObject _attacker;
    private SkillKnockBackInfo _knockBackInfo;
    private float _duration;
    private Vector3 _velocity;
    private float _tick;

    public LiveUnitSkillInteract_KnockBack(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        _isStart = false;
        _attacker = null;
        _knockBackInfo = null;
    }

    public override void OnUpdate(float deltaTime)
    {
        if (_isStart)
        {
            _tick += deltaTime;
            if (_tick <= _duration)
            {
                KnockBack(deltaTime);
            }
            else
            {
                End();
            }
        }
    }

    public void Start(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
    {
        _isStart = true;
        _knockBackInfo = knockBackInfo;
        _tick = 0;

        int attackerDir = attacker.LogicPosX <= Owner.LogicLiveObject.LogicPosX ? 1 : -1;
        _velocity = new Vector3((float)_knockBackInfo.velocity * attackerDir, 0);
        _duration = (float)_knockBackInfo.duration;
        Owner.SetAnimation(AnimationName.Flick);
    }

    private void End()
    {
        if (_isStart)
        {
            _isStart = false;
            Owner.SetAnimation(AnimationName.Idle);
            Owner.RefreshPosition();
        }
    }

    private void KnockBack(float deltaTime)
    {
        Owner.AddPosition3D(_velocity * deltaTime);
    }
}
