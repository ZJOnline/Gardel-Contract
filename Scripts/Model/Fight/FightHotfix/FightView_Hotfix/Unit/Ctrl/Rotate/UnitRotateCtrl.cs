using FightLogic_Hotfix.Scripts.Data;
using UnityEngine;

public class UnitRotateCtrl : UnitCtrlBase
{
    private FaceDir _forward = FaceDir.None;
    public UnitRotateCtrl(UnitBase unit) : base(unit)
    {
    }



    public override void OnDispose()
    {
        _forward = FaceDir.None;
    }


    public void FaceTo(FaceDir forward)
    {
        if (_forward != forward)
        {
            _forward = forward;
            Unit.Transform.localEulerAngles = _forward == FaceDir.Left ? new Vector3(0, 180, 0) : Vector3.zero;
        }
    }
}
