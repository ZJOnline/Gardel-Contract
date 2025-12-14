using Excel;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicBullet;
using System.Collections.Generic;
using UnityEngine;

public class LiveUnitAroundBulletCtrl : LiveUnitCtrlBase
{
    private List<UnitBullet> _bulletList = new List<UnitBullet>();
    private PetSkillAroundBullet _config;
    private Vector3 _centerOffset;
    private float _radius;
    private float _angleSpeed;

    private float _curAngle;
    private float _angleStep;

    public LiveUnitAroundBulletCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnReset()
    {
    }

    public override void OnDispose()
    {
        for (var i = 0; i < _bulletList.Count; i++)
        {
            _bulletList[i].Dispose();
        }
        _bulletList.Clear();
    }

    public override void OnUpdate(float deltaTime)
    {
        UpdateBulletPos(deltaTime);
    }

    public void InitAroundBulletCtrl()
    {
        List<LogicBullet> bulletList = UnitLive.LogicLiveObject.GetAroundBullets();
        PetSkillAroundBullet aroundBulletConfig = UnitLive.LogicLiveObject.GetAroundBulletConfig();
        int count = bulletList.Count;
        if (count > 0)
        {
            for (var i = 0; i < count; i++)
            {
                AddAroundBullet(bulletList[i].Gid, aroundBulletConfig);
            }
        }
    }

    public void AddAroundBullet(long bulletGid, PetSkillAroundBullet config)
    {
        InitConfig(config);
        UnitBullet bullet = UnitManager.Instance.GetUpdateUnit(bulletGid) as UnitBullet;
        if (bullet != null)
        {
            _bulletList.Add(bullet);
            BulletChange();
        }
    }

    public void RemoveAroundBullet(long bulletGid)
    {
        UnitBullet bullet = UnitManager.Instance.GetUpdateUnit(bulletGid) as UnitBullet;
        if (bullet != null)
        {
            _bulletList.Remove(bullet);
            BulletChange();
        }
    }

    private void BulletChange()
    {
        _angleStep = Mathf.PI * 2 / _bulletList.Count;
    }

    private void InitConfig(PetSkillAroundBullet config)
    {
        if (_config == null || _config.id != config.id)
        {
            _config = config;
            _centerOffset = new Vector3(config.aroundcenter[0], config.aroundcenter[1], 0);
            _radius = config.aroundradias;
            _angleSpeed = config.aroundspeed;
        }
    }

    private void UpdateBulletPos(float deltaTime)
    {
        if (_bulletList == null || _bulletList.Count == 0 || UnitLive == null)
            return;

        _curAngle += deltaTime * _angleSpeed;
        var center = UnitLive.Position3D + _centerOffset;
        for (var i = 0; i < _bulletList.Count; i++)
        {
            var angle = _curAngle + _angleStep * i;
            var x = Mathf.Cos(angle);
            var z = Mathf.Sin(angle);
            if (_bulletList[i] != null)
                _bulletList[i].SetPosition3D(center + new Vector3(x, 0, z));
        }
    }
}
