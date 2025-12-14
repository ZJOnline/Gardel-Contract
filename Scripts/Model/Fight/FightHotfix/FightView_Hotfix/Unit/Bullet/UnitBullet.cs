using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;

public class UnitBullet : UnitBase
{
    private LogicBullet _logicBullet;

    private UnitBulletModelCtrl _modelCtrl;
    private UnitBulletTrajectoryBase _bulletTrajectory;

    public UnitBullet(UnitType unitType) : base(unitType)
    {
        _modelCtrl = new UnitBulletModelCtrl(this);
        _moveCtrl = new UnitMoveCtrl(this);
    }

    protected override void OnReset()
    {
        base.OnReset();
        _modelCtrl.OnReset();
    }

    protected override void OnDispose()
    {
        _modelCtrl.OnDispose();

        if (_bulletTrajectory != null)
        {
            _bulletTrajectory.OnDispose();
            _bulletTrajectory = null;
        }
        base.OnDispose();
    }

    protected override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        _modelCtrl.OnUpdate(deltaTime);
        _bulletTrajectory?.OnUpdate(deltaTime);
    }



    protected override void OnSetData(LogicObjectBase logicObject)
    {
        _logicBullet = logicObject as LogicBullet;
        _modelCtrl.InitModelCtrl(_logicBullet.BulletData.bulletInfo.eventEffect);
        if(_logicBullet.BulletData.bulletType == BulletType.Normal)
        {
            Emit();
        }
    }

    public void Emit()
    {
        _bulletTrajectory = EnsureBulletTrajectory();
        _bulletTrajectory.OnReset();
    }

    private UnitBulletTrajectoryBase EnsureBulletTrajectory()
    {
        BulletInfo bulletInfo = _logicBullet.BulletData.bulletInfo;
        switch (bulletInfo.pathType)
        {
            case BULLET_PATH_TYPE.Trace:
                return new UnitBulletTrajectoryTrace(this);
            case BULLET_PATH_TYPE.Line:
                return new UnitBulletTrajectoryLine(this);
        }
        return null;
    }

    public void Return()
    {
        _bulletTrajectory.Return();
    }

    public LogicBullet LogicBullet => _logicBullet;
}
