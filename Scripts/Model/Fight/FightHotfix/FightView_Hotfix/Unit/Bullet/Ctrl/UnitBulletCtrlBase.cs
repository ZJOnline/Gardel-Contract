public class UnitBulletCtrlBase : UnitCtrlBase
{
    protected UnitBullet _unitBullet;
    public UnitBulletCtrlBase(UnitBase unit) : base(unit)
    {
        _unitBullet = unit as UnitBullet;
    }

    public override void OnDispose()
    {

    }

    public override void OnReset()
    {

    }

    public override void OnUpdate(float deltaTime)
    {

    }

}
