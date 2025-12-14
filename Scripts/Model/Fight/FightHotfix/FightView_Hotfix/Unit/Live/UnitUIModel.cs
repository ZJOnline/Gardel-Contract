using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;

public class UnitUIModel : UnitLive
{
    private LogicUIModel _logicUIModel;
    public UnitUIModel(UnitType unitType) : base(unitType)
    {
        _avatarCtrl = new LiveUnitAvatarCtrl(this);
        _animationCtrl = new LiveUnitAnimationCtrl(this);
        _rotateCtrl = new UnitRotateCtrl(this);
    }


    protected override void OnDispose()
    {
        LogicUIModel = null;
        base.OnDispose();
    }

    protected override async void OnSetData(LogicObjectBase logicObject)
    {
        base.OnSetData(logicObject);
        _logicUIModel = logicObject as LogicUIModel;
        PetSpineConfig spineConfig = PetConfigUtil.GetSpineConfig(_logicUIModel.SpineId);
        float scale = _logicUIModel.UIModelData.useSceneScale ? spineConfig.scenescale : spineConfig.uiscale;
        AvatarModel avatarModel = await _avatarCtrl.InitAvatarCtrl(LogicUIModel.SpineId, scale, null, spineConfig.effects.ToArray());

        if (avatarModel != null)
        {
            _animationCtrl.InitAnimationCtrl(avatarModel.SkeletonAnimation);
        }
    }

    public void BrightZOn(float brightValue = 7.5f)
    {
        SetMatFlash(AvatarMainFlashType.UIModel, AvatarFlashType.BrightZ, int.MaxValue, false, brightValue);
    }

    public LogicUIModel LogicUIModel
    {
        get { return _logicUIModel; }
        private set { _logicUIModel = value; }
    }

}
