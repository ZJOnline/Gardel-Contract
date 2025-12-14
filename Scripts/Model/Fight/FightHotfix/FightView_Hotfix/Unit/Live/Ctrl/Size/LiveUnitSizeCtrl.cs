using Assets.Scripts.Model.GameScripts.Core.Utils;
using UnityEngine;

public class LiveUnitSizeCtrl : LiveUnitCtrlBase
{
    private GameObject _shadow;
    private SpriteRenderer _shadowSp;
    public LiveUnitSizeCtrl(UnitBase unit) : base(unit)
    {

    }

    public override void OnReset()
    {
    }


    public override void OnDispose()
    {
        if (_shadow != null)
        {
            RangeShowUtil.ReleaseRange(RangeName.Shadow, _shadow);
            _shadow = null;
        }
    }


    public override void OnUpdate(float deltaTime)
    {
        if (_shadow != null)
            _shadow.transform.localPosition = Vector3.zero;
    }

    public void InitSizeCtrl(float size)
    {
        _shadow = RangeShowUtil.GetRange(RangeName.Shadow, Unit.Transform);
        _shadow.transform.localScale = new Vector3(size * 2, size * 2);
        _shadow.transform.localPosition = Vector3.zero;
        _shadowSp = _shadow.GetComponent<SpriteRenderer>();
        _shadowSp.sortingOrder = DepthConst.AREA_RANGE_VISUAL;
        //_shadowSp.color = new Color(0, 0, 0, 0.5f);
    }
}
