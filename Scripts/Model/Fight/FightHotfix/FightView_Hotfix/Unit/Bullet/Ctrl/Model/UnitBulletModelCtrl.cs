using ETModel;
using UnityEngine;

public class UnitBulletModelCtrl : UnitBulletCtrlBase
{
    private BulletEventEffect _bulletEffectEvent;
    private Effect _runningEffect;

    private LineEffect _lineEffect;
    private UnitLive _unitCaster;
    private Vector3 _initOffset;
    private Vector3 _startPos;
    public UnitBulletModelCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnDispose()
    {
        _unitCaster = null;
        _startPos = default;
        if (_runningEffect != null)
        {
            _runningEffect.OnDispose();
            _runningEffect = null;
        }
        if (_lineEffect != null)
        {
            _lineEffect.Dispose();
            _lineEffect = null;
        }
        base.OnDispose();
    }

    public override void OnReset()
    {

    }

    public override void OnUpdate(float deltaTime)
    {
        if (_lineEffect != null)
        {
            if(_startPos == default)
            {
                var lastBounceTargetGid = _unitBullet.LogicBullet.GetLastBounceTarget();
                var lastBounceTarget = UnitManager.Instance.GetUpdateUnit(lastBounceTargetGid) as UnitLive;
                if(lastBounceTarget != null)
                {
                    _startPos = lastBounceTarget.GetHitPoint().position;
                }
                else
                {
                    _startPos = _unitCaster.Position + _initOffset;
                }
            }
            _lineEffect.Update(_startPos, _unitBullet.Position);
        }
    }

    public void InitModelCtrl(BulletEventEffect eventEffect)
    {
        _bulletEffectEvent = eventEffect;
        PlayRunningEffect();
        PlayLineEffect();
    }

    private void PlayRunningEffect()
    {
        var effectInfo = _bulletEffectEvent.runningEffect;
        if (string.IsNullOrEmpty(effectInfo.effectName))
            return;

        EffectStartData data = new EffectStartData();
        data.effectName = effectInfo.effectName;
        data.playTime = -1;         // Bullet与你同在，啊门！
        data.hostGid = _unitBullet.LogicBullet.Gid;
        data.casterGid = _unitBullet.LogicBullet.Caster.Gid;
        data.followPoint = _unitBullet.Transform;
        data.isFollowRotation = true;

        _runningEffect = EffectManager.Instance.CreateEffect();
        _runningEffect.OnStart(data);
    }

    private void PlayLineEffect()
    {
        if (string.IsNullOrEmpty(_bulletEffectEvent.lineEffectName))
            return;
        _unitCaster = UnitManager.Instance.GetUpdateUnit(_unitBullet.LogicBullet.Caster.Gid) as UnitLive;
        var bulletInfo = _unitBullet.LogicBullet.BulletData.bulletInfo;
        _initOffset = new Vector3(bulletInfo.initRelaPos.x, bulletInfo.initRelaPos.y);
        _lineEffect = new LineEffect();
        LineEffectData data = new LineEffectData();
        data.effectName = _bulletEffectEvent.lineEffectName;
        data.owner = _unitCaster;
        _lineEffect.SetData(data);
    }
}
