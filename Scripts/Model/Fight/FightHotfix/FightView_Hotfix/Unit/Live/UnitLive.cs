using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using UnityEngine;

public partial class UnitLive : UnitBase
{
    protected LiveUnitSkillInteractCtrl _skillInteractCtrl;
    protected LiveUnitAvatarCtrl _avatarCtrl;
    protected LiveUnitAnimationCtrl _animationCtrl;
    protected LiveUnitSizeCtrl _sizeCtrl;
    protected LiveUnitHudCtrl _hudCtrl;
    protected LiveUnitBuffCtrl _buffCtrl;
    protected LiveUnitShieldCtrl _shieldCtrl;
    protected LiveUnitAroundBulletCtrl _aroundBulletCtrl;
    protected LiveUnitFightHudCtrl _fightHudCtrl;
    protected LiveUnitRushCtrl _rushCtrl;

    protected PetSpineConfig _spineConfig;

    public UnitLive(UnitType unitType) : base(unitType)
    {
    }

    protected override void OnReset()
    {
        base.OnReset();
        _skillInteractCtrl?.OnReset();
        _avatarCtrl?.OnReset();
        _animationCtrl?.OnReset();
        _sizeCtrl?.OnReset();
        _hudCtrl?.OnReset();
        _buffCtrl?.OnReset();
        _shieldCtrl?.OnReset();
        _aroundBulletCtrl?.OnReset();
        _fightHudCtrl?.OnReset();
        _rushCtrl?.OnReset();
    }

    protected override void OnDispose()
    {
        _skillInteractCtrl?.OnDispose();
        _avatarCtrl?.OnDispose();
        _animationCtrl?.OnDispose();
        _sizeCtrl?.OnDispose();
        _hudCtrl?.OnDispose();
        _buffCtrl?.OnDispose();
        _shieldCtrl?.OnDispose();
        _aroundBulletCtrl?.OnDispose();
        _fightHudCtrl?.OnDispose();
        _rushCtrl?.OnDispose();

        LogicLiveObject = null;
        base.OnDispose();
    }

    protected override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        _skillInteractCtrl?.OnUpdate(deltaTime);
        _avatarCtrl?.OnUpdate(deltaTime);
        _animationCtrl?.OnUpdate(deltaTime);
        _sizeCtrl?.OnUpdate(deltaTime);
        _hudCtrl?.OnUpdate(deltaTime);
        _buffCtrl?.OnUpdate(deltaTime);
        _shieldCtrl?.OnUpdate(deltaTime);
        _aroundBulletCtrl?.OnUpdate(deltaTime);
        _fightHudCtrl?.OnUpdate(deltaTime);
        _rushCtrl?.OnUpdate(deltaTime);
    }

    protected override void OnSetData(LogicObjectBase logicObject)
    {
        LogicLiveObject = logicObject as LogicLiveObject;
        _spineConfig = PetConfigUtil.GetSpineConfig(LogicLiveObject.LogicLiveData.spineCfgId);

        RefreshZoomScale();
    }

    public void RefreshZoomScale()
    {
        SetScale((float)LogicLiveObject.ZoomScale);
    }

    protected override void UpdateVisible()
    {
        base.UpdateVisible();
        SetHudVisible(LiveUnitHudCtrl.VisibleSwitch.OwnerVisible, _isVisible);
    }

    public void SetAlpha(float alpha)
    {
        _avatarCtrl?.SetAlpha(alpha);
    }

    public void UpdateHudHp()
    {
        _hudCtrl?.UpdateHp();
    }

    public void SetHudVisible(LiveUnitHudCtrl.VisibleSwitch type, bool isVisible)
    {
        _hudCtrl?.SetVisible(type, isVisible);
    }

    public void AttachBuff(BuffBase buff)
    {
        _buffCtrl?.AttachBuff(buff);
    }


    public void RemoveBuff(BuffBase buff)
    {
        _buffCtrl?.RemoveBuff(buff);
    }

    public void OverlapBuff(BuffBase buff)
    {
        _buffCtrl?.OverlapBuff(buff);
    }

    public void AddShield(LogicShield logicShield)
    {
        _shieldCtrl?.AddShield(logicShield);
    }

    public void RemoveShield(LogicShield logicShield)
    {
        _shieldCtrl?.RemoveShield(logicShield);
    }

    public void ShowFightHud(FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        if (HudItemUtil.IsShowFightHud)
        {
            _fightHudCtrl?.Show(hudType, datas);
        }
    }

    public void StartRush(SkillEventFixRush eventFixRush)
    {
        _rushCtrl?.StartRush(eventFixRush);
    }

    public void StopRush()
    {
        _rushCtrl?.StopRush();
    }

    public void StartRushPush(UnitLive liveUnit)
    {
        _rushCtrl?.StartPush(liveUnit);
    }

    public void StopRushPush()
    {
        _rushCtrl?.StopPush();
    }

    public void BeThrown(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
    {
        _skillInteractCtrl?.BeThrown(attacker, throwInfo, skillId, skillLvl);
    }

    public void KnockBack(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
    {
        _skillInteractCtrl?.KnockBack(attacker, knockBackInfo);
    }

    public void SkillMove(SkillMoveInfo moveInfo)
    {
        _skillInteractCtrl?.SkillMove(moveInfo);
    }

    public void Attracted(SkillAttractedInfo attractedInfo)
    {
        _skillInteractCtrl?.Attracted(attractedInfo);
    }

    public void StartFlutter(SkillEventFlutter eventFlutter, FixVector3 velocity)
    {
        _skillInteractCtrl?.StartFlutter(eventFlutter, velocity);
    }

    public void StartRushTarget(SkillEventRushTarget eventRushTarget, LogicLiveObject target)
    {
        _skillInteractCtrl?.StartRushTarget(eventRushTarget, target);
    }

    public void StopRushTarget()
    {
        _skillInteractCtrl?.StopRushTarget();
    }

    public void AddAroundBullet(long bulletGid, PetSkillAroundBullet config)
    {
        _aroundBulletCtrl?.AddAroundBullet(bulletGid, config);
    }
    public void RemoveAroundBullet(long bulletGid)
    {
        _aroundBulletCtrl?.RemoveAroundBullet(bulletGid);
    }

    public void Disappear()
    {
        EffectUtil.CreateBodyEffect(Gid, LogicConfigManager.Instance.GameConfig.petdisappeareffect, 1, false);
        GameObject.SetActive(false);
    }


    public Vector3 HitPos => Position + new Vector3(0, (float)LogicLiveObject.LogicLiveData.hitPos, 0);
    public Vector3 HitPos3D => Position3D + new Vector3(0, (float)LogicLiveObject.LogicLiveData.hitPos, 0);

    public PetSpineConfig SpineConfig => _spineConfig;

    public LogicLiveObject LogicLiveObject { get; private set; }
}
