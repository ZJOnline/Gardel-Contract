using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicScaleCtrl : LiveObjectCtrlBase
{
    private Fix64 _zoomScale;
    public LogicScaleCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }

    internal override void OnReset()
    {
        _zoomScale = Fix64.One;
    }

    protected override void OnDispose()
    {
    }


    protected override void OnUpdate(Fix64 deltaTime)
    {
    }

    internal void SetZoomScale(Fix64 zoomScale)
    {
        if (_zoomScale == zoomScale)
            return;
        _zoomScale = zoomScale;
        LogicLiveObject.CastEvent(LogicObjectEvent.ZoomScaleChange);
    }

    internal void ChangeZoomScale(Fix64 changeZoomScale)
    {
        if (changeZoomScale == Fix64.One)
            return;
        SetZoomScale(changeZoomScale * _zoomScale);
    }

    internal Fix64 ZoomScale => _zoomScale;
}
