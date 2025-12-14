using FightLogic_Hotfix.Scripts.Compute;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_BeSealed : LogicSkillInteract_Base
{
    private SkillSealedInfo _sealedInfo;
    private bool _isStart;
    private Fix64 _tick;
    public LogicSkillInteract_BeSealed(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        BreakSeal();
        _sealedInfo = null;
    }

    public override void Update(Fix64 deltaTime)
    {
        if(_isStart)
        {
            _tick += deltaTime;
            if(_tick >= _sealedInfo.sealDuration)
            {
                BreakSeal();
            }
        }
    }

    public void Start(SkillSealedInfo sealedInfo)
    {
        _isStart = true;
        _sealedInfo = sealedInfo;
        Sealed();
    }

    private void Sealed()
    {
        Owner.AddSpecialState(FightSpecialStateEnum.Dizzy);
        Owner.SetVisible(false);
    }

    private void BreakSeal()
    {
        if(_isStart)
        {
            _isStart = false;
            _tick = Fix64.Zero;
            int sign = _sealedInfo.attacker.Forward == FaceDir.Right ? 1 : -1;
            Owner.LogicPos = _sealedInfo.attacker.LogicPos + new FixVector3(_sealedInfo.appearOffsetX, Fix64.Zero, Fix64.Zero);
            Owner.RemoveSpecialState(FightSpecialStateEnum.Dizzy);
            Owner.CastEvent(LogicObjectEvent.BodyEffect, _sealedInfo.appearFxId);
            Owner.SetVisible(true);
            Owner.CastEvent(LogicObjectEvent.Animation, AnimationName.Down);
        }
    }

    public override void Stop()
    {
        BreakSeal();
    }
}
