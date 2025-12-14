public class UnitTimeScaleCtrl : UnitCtrlBase
{
    public event TimeScaleChangeDelegate TimeScaleChange;
    private ITimeSpace _playTimeSpace;
    private int _skillFreezeTimeScale;
    public UnitTimeScaleCtrl(UnitBase unit) : base(unit)
    {
        TimeScale = 1;
        _skillFreezeTimeScale = 1;
    }

    public override void OnDispose()
    {
        if (_playTimeSpace != null)
        {
            _playTimeSpace.TimeScaleChange -= InnerTimeScaleChange;
            _playTimeSpace = null;
        }
        TimeScale = 1;
        _skillFreezeTimeScale = 1;
    }

    public void SetPlayTimeSpace(ITimeSpace timeSpace)
    {
        _playTimeSpace = timeSpace;
        if (_playTimeSpace != null)
        {
            _playTimeSpace.TimeScaleChange += InnerTimeScaleChange;
        }
        RefreshTimeScale();
    }

    public void SetIsSkillFreeze(bool isFreeze)
    {
        _skillFreezeTimeScale = isFreeze ? 0 : 1;
        RefreshTimeScale();
    }

    private void InnerTimeScaleChange(float @new, float @old)
    {
        RefreshTimeScale();
    }

    private void RefreshTimeScale()
    {
        float oldTimeScale = TimeScale;
        TimeScale = _skillFreezeTimeScale;
        if (_playTimeSpace != null)
        {
            TimeScale *= _playTimeSpace.TimeScale;
        }
        if (oldTimeScale != TimeScale)
        {
            TimeScaleChange?.Invoke(TimeScale, oldTimeScale);
        }
    }


    public float TimeScale { private set; get; }
}
