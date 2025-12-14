using FightLogic_Hotfix.Scripts.LogicObject;

public class UnitSummon : UnitLive
{
    private LogicSummon _logicSummon;
    public UnitSummon(UnitType unitType) : base(unitType)
    {
        _avatarCtrl = new LiveUnitAvatarCtrl(this);
        _animationCtrl = new LiveUnitAnimationCtrl(this);
        _sizeCtrl = new LiveUnitSizeCtrl(this);
        _rotateCtrl = new UnitRotateCtrl(this);
        _hudCtrl = new LiveUnitHudCtrl(this);
        _fightHudCtrl = new LiveUnitFightHudCtrl(this);
        _moveCtrl = new UnitMoveCtrl(this);
        _buffCtrl = new LiveUnitBuffCtrl(this);
    }

    protected override async void OnSetData(LogicObjectBase logicObject)
    {
        base.OnSetData(logicObject);
        _logicSummon = logicObject as LogicSummon;

        _sizeCtrl.InitSizeCtrl(_spineConfig.rangeradias);
        if(_logicSummon.SummonConfig.canpath == 1)
        {
            _moveCtrl.InitMoveCtrl(_logicSummon.Speed);
        }
        
        AvatarModel avatarModel = await _avatarCtrl.InitAvatarCtrl(_spineConfig.id, _spineConfig.scenescale, null, _spineConfig.effects.ToArray());
        if (avatarModel != null)
        {
            _animationCtrl.InitAnimationCtrl(avatarModel.SkeletonAnimation);
            if (_logicSummon.SummonConfig.isselectable == 1)
            {
                _hudCtrl.InitHudCtrl();
            }
            //buff
            _buffCtrl.InitBuffCtrl();
        }
    }
}
