using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicBulletCtrlBase
{
    protected LogicBullet _bullet;
    protected IBulletEvent _bulletEvent;
    public virtual void OnInitialize(LogicBullet bullet, IBulletEvent bulletEvent) { _bullet = bullet; _bulletEvent = bulletEvent; }
    public virtual void OnDispose() { _bullet = null; _bulletEvent = null; }
    public virtual void OnStart() { }
    public virtual void OnUpdate(Fix64 deltaTime) { }
}
