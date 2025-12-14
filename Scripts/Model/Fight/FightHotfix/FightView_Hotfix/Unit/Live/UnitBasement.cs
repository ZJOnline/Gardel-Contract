using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;

public class UnitBasement : UnitLive
{
    private LogicBasement _logicBasement;
    public UnitBasement(UnitType unitType) : base(unitType)
    {
        _avatarCtrl = new LiveUnitAvatarCtrl(this);
        _animationCtrl = new LiveUnitAnimationCtrl(this);
        _hudCtrl = new LiveUnitHudCtrl(this);
        _rotateCtrl = new UnitRotateCtrl(this);
        //_fightHudCtrl = new LiveUnitFightHudCtrl(this);
    }


    protected override async void OnSetData(LogicObjectBase logicObject)
    {
        base.OnSetData(logicObject);

        _logicBasement = logicObject as LogicBasement;
        var basementData = _logicBasement.BasementData;

        //模型
        AvatarModel avatarModel = await _avatarCtrl.InitAvatarCtrl(_spineConfig.id, _spineConfig.scenescale, null, null);
        if (avatarModel != null)
        {
            //动作
            _animationCtrl.InitAnimationCtrl(avatarModel.SkeletonAnimation);
            //头顶血条
            _hudCtrl.InitHudCtrl();
            //_fightHudCtrl.InitFightHudCtrl();
        }
    }
}
