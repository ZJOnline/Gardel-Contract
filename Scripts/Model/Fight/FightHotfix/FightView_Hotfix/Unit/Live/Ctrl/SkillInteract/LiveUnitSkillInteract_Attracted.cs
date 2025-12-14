using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveUnitSkillInteract_Attracted : LiveUnitSkillInteract_Base
{
    private bool _isStart = false;
    private SkillAttractedInfo _attractedInfo;
    private FixVector3 _targetPos;
    private Fix64 _velocity;
    public LiveUnitSkillInteract_Attracted(LiveUnitSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void OnDispose()
    {
        _isStart = false;
        _attractedInfo = null;
    }

    public override void OnUpdate(float deltaTime)
    {
        if(_isStart)
        {
            var viewPos = Owner.Position3D.V3ToFixV3();
            var moveDis = _velocity * deltaTime;
            var sqrDistance = FixVector3.SqrDistance(_targetPos, viewPos);

            if (sqrDistance > moveDis * moveDis)
            {
                var moveStep = (_targetPos - viewPos).GetNormalized() * moveDis;
                Owner.SetPosition3D(viewPos + moveStep);
            }
            else
            {
                End();
            }
        }
    }


    public void Start(SkillAttractedInfo attractedInfo)
    {
        _isStart = true;
        _attractedInfo = attractedInfo;
        var attackerLogicPos = attractedInfo.attacker.LogicPos;
        var ownerLogicPos = Owner.LogicLiveObject.LogicPos;
        _targetPos = attackerLogicPos + (ownerLogicPos - attackerLogicPos).GetNormalized() * (Fix64)attractedInfo.gap;
        _velocity = (Fix64)_attractedInfo.velocity;
    }

    private void End()
    {
        if (_isStart)
        {
            _isStart = false;
        }
    }
}
