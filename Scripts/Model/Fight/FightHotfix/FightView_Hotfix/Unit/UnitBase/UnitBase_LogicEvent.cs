using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public partial class UnitBase
{
    private void ProcessLogicEvent(LogicObjectBase logicObject, LogicObjectEvent evt, params object[] param)
    {
        switch (evt)
        {
            case LogicObjectEvent.BulletReturn:
                BulletEvent_Return();
                break;
            case LogicObjectEvent.BulletEmit:
                BulletEvent_Emit();
                break;
            case LogicObjectEvent.OnBorn:
                Event_OnBorn();
                break;
            case LogicObjectEvent.ChangeVisible:
                Event_ChangeVisible();
                break;
            case LogicObjectEvent.ZoomScaleChange:
                Event_ZoomScaleChange();
                break;
            case LogicObjectEvent.LogicPosChange:
                Event_LogicPosChange();
                break;
            case LogicObjectEvent.LogicPosChangeSmooth:
                Event_LogicPosChangeSmooth(param);
                break;
            case LogicObjectEvent.StartPath:
                Event_StartPath();
                break;
            case LogicObjectEvent.StopPath:
                Event_StopPath();
                break;
            case LogicObjectEvent.Animation:
                Event_Animation(param);
                break;
            case LogicObjectEvent.HitAnimation:
                Event_HitAnimation(param);
                break;
            case LogicObjectEvent.WinAnimation:
                Event_WinAnimation();
                break;
            case LogicObjectEvent.PauseAnimation:
                Event_AnimationPause();
                break;
            case LogicObjectEvent.ResumeAnimation:
                Event_AnimationResume();
                break;
            case LogicObjectEvent.SkillEffect:
                Event_SkillEffect(param);
                break;
            case LogicObjectEvent.BodyEffect:
                Event_BodyEffect(param);
                break;
            case LogicObjectEvent.HittedEffect:
                Event_HittedEffect(param);
                break;
            case LogicObjectEvent.ForwardChange:
                Event_ForwardChange();
                break;
            case LogicObjectEvent.CurHpChange:
                Event_CurHpChange();
                break;
            case LogicObjectEvent.AttachBuff:
                Event_AttachBuff(param[0] as BuffBase);
                break;
            case LogicObjectEvent.RemoveBuff:
                Event_RemoveBuff(param[0] as BuffBase);
                break;
            case LogicObjectEvent.OverlapBuff:
                Event_OverlapBuff(param[0] as BuffBase);
                break;
            case LogicObjectEvent.AddShield:
                Event_AddShield(param);
                break;
            case LogicObjectEvent.RemoveShield:
                Event_RemoveShield(param);
                break;
            case LogicObjectEvent.FightHudHp:
                Event_FightHudHp(param);
                break;
            case LogicObjectEvent.FightHudAttribute:
                Event_FightHudAttribute(param);
                break;
            case LogicObjectEvent.FightHudSpecialState:
                Event_FightHudSpecialState(param);
                break;
            case LogicObjectEvent.FightHudCommon:
                Event_FightHudCommon(param);
                break;
            case LogicObjectEvent.FightHud:
                Event_FightHud(param);
                break;
            case LogicObjectEvent.StartRush:
                Event_StartRush(param);
                break;
            case LogicObjectEvent.StopRush:
                Event_StopRush();
                break;
            case LogicObjectEvent.StartRushPush:
                Event_StartRushPush(param);
                break;
            case LogicObjectEvent.StopRushPush:
                Event_StopRushPush();
                break;
            case LogicObjectEvent.BeThrown:
                Event_BeThrown(param);
                break;
            case LogicObjectEvent.KnockBack:
                Event_KnockBack(param);
                break;
            case LogicObjectEvent.SkillMove:
                Event_SkillMove(param);
                break;
            case LogicObjectEvent.Attracted:
                Event_Attracted(param);
                break;
            case LogicObjectEvent.AddAroundBullet:
                Event_AddAroundBullet(param);
                break;
            case LogicObjectEvent.RemoveAroundBullet:
                Event_RemoveAroundBullet(param);
                break;
            case LogicObjectEvent.SetDeadMatType:
                Event_SetDeadMatType(param);
                break;
            case LogicObjectEvent.StartFlutter:
                Event_StartFlutter(param);
                break;
            case LogicObjectEvent.StartRushTarget:
                Event_StartRushTarget(param);
                break;
            case LogicObjectEvent.StopRushTarget:
                Event_StopRushTarget();
                break;
            case LogicObjectEvent.SkillFreezeChange:
                Event_SkillFreezeChange(param);
                break;
            case LogicObjectEvent.ReserveBulletNumChange:
                Event_ReserveBulletNumChange();
                break;
            case LogicObjectEvent.SetDepthLayer:
                Event_SetDepthLayer(param);
                break;
        }
    }

    private void Event_OnBorn()
    {
        (this as UnitLive).SetHudVisible(LiveUnitHudCtrl.VisibleSwitch.OnBorn, true);
    }

    private void Event_ChangeVisible()
    {
        UpdateVisible();
    }

    private void Event_ZoomScaleChange()
    {
        (this as UnitLive).RefreshZoomScale();
    }

    private void Event_LogicPosChange()
    {
        RefreshPosition();
    }

    private void Event_LogicPosChangeSmooth(object[] param)
    {
        Fix64 speed = -Fix64.One;
        if (param != null && param.Length > 0)
        {
            speed = (Fix64)param[0];
        }
        ChangePosSmooth(speed);
    }

    private void Event_StartPath()
    {
        (this as UnitLive).SetAnimation(AnimationName.Walk);
    }

    private void Event_StopPath()
    {
        (this as UnitLive).SetAnimation(AnimationName.Idle);
    }

    private void Event_ForwardChange()
    {
        RefreshForward();
    }

    private void Event_Animation(object[] param)
    {
        string animationName = param[0].ToString();
        AnimationLoopEnum loopEnum = AnimationLoopEnum.Auto;
        AnimationAddIdleEnum addIdleEnum = AnimationAddIdleEnum.Auto;
        float timeScale = 1;
        if (param.Length > 1)
        {
            loopEnum = (AnimationLoopEnum)param[1];
        }
        if (param.Length > 2)
        {
            addIdleEnum = (AnimationAddIdleEnum)param[2];
        }
        if (param.Length > 3)
        {
            timeScale = (float)param[3];
        }
        (this as UnitLive).SetAnimation(animationName, loopEnum, addIdleEnum, timeScale);
    }

    private void Event_HitAnimation(object[] param)
    {
        HitDisturbType type = (HitDisturbType)param[0];
        (this as UnitLive).ShowHitAnimation(type);
    }

    private void Event_WinAnimation()
    {
        (this as UnitLive).ShowWinAnimation();
    }

    private void Event_AnimationPause()
    {
        (this as UnitLive).PauseAnimation();
    }

    private void Event_AnimationResume()
    {
        (this as UnitLive).ResumeAnimation();
    }

    private void Event_SkillEffect(object[] param)
    {
        SkillEventFx eventeFx = (SkillEventFx)param[0];
        float timeScale = 1f;
        if (param.Length > 1)
        {
            timeScale = (float)param[1];
        }
        EffectUtil.CreateBodyEffect(Gid, eventeFx, timeScale);
    }

    private void Event_BodyEffect(object[] param)
    {
        int effectId = (int)param[0];
        EffectUtil.CreateBodyEffect(Gid, effectId);
    }

    private void Event_HittedEffect(object[] param)
    {
        long attackerGid = (long)param[0];
        SkillFxInfo fxInfo = (SkillFxInfo)param[1];
        int effectPoint = (int)param[2];
        bool isFollowRotation = (bool)param[3];
        FaceDir faceDir = (FaceDir)param[4];
        EffectUtil.CreateHittedEffect(attackerGid, Gid, fxInfo, effectPoint, isFollowRotation, faceDir);
    }

    private void Event_CurHpChange()
    {
        UnitLive liveObject = this as UnitLive;
        liveObject.UpdateHudHp();
        if (liveObject is UnitPet unitPet)
        {
            unitPet.LogicLiveObject.BattleLogic.EventComponent.Dispatch(EventId.PetHpChange, unitPet.LogicPet);
        }
    }

    private void Event_AttachBuff(BuffBase buff)
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.AttachBuff(buff);
    }

    private void Event_RemoveBuff(BuffBase buff)
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.RemoveBuff(buff);
    }

    private void Event_OverlapBuff(BuffBase buff)
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.OverlapBuff(buff);
    }

    private void Event_AddShield(object[] param)
    {
        LogicShield shield = (LogicShield)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.AddShield(shield);
    }

    private void Event_RemoveShield(object[] param)
    {
        LogicShield shield = (LogicShield)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.RemoveShield(shield);
    }

    private void Event_FightHudHp(object[] param)
    {
        FIGHT_HUD_TYPE hudType = (FIGHT_HUD_TYPE)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.ShowFightHud(hudType, param[1], param[2]);
    }

    private void Event_FightHudAttribute(object[] param)
    {
        int attrId = (int)param[0];
        Fix64 value = (Fix64)param[1];
        if (value != Fix64.Zero)
        {
            FightAttribute attrCfg = PropertyUtil.GetAttributeConfig(attrId);
            if (attrCfg.isshowchange)
            {
                FIGHT_HUD_TYPE hudType = value > Fix64.Zero ? FIGHT_HUD_TYPE.AttributeUp : FIGHT_HUD_TYPE.AttributeDown;
                UnitLive unitLive = this as UnitLive;
                unitLive.ShowFightHud(hudType, attrId, value);
            }
        }
    }

    private void Event_FightHudSpecialState(object[] param)
    {
        int stateEnum = (int)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.ShowFightHud(FIGHT_HUD_TYPE.SpecialState, stateEnum);
    }

    private void Event_FightHudCommon(object[] param)
    {
        int index = (int)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.ShowFightHud(FIGHT_HUD_TYPE.Common, index);
    }

    private void Event_FightHud(object[] param)
    {
        FIGHT_HUD_TYPE hudType = (FIGHT_HUD_TYPE)(int)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.ShowFightHud(hudType);
    }

    private void Event_StartRush(object[] param)
    {
        SkillEventFixRush eventFixRush = param[0] as SkillEventFixRush;
        UnitLive unitLive = this as UnitLive;
        unitLive.StartRush(eventFixRush);
    }

    private void Event_StopRush()
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.StopRush();
    }

    private void Event_StartRushPush(object[] param)
    {
        LogicLiveObject pushTarget = param[0] as LogicLiveObject;
        UnitLive pushTargetUnit = UnitManager.Instance.GetUpdateUnit(pushTarget.Gid) as UnitLive;
        UnitLive unitLive = this as UnitLive;
        unitLive.StartRushPush(pushTargetUnit);
    }

    private void Event_StopRushPush()
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.StopRushPush();
    }

    private void Event_BeThrown(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        LogicLiveObject attacker = (LogicLiveObject)param[0];
        SkillThrowInfo throwInfo = (SkillThrowInfo)param[1];
        int skillId = (int)param[2];
        int skillLvl = (int)param[3];
        unitLive.BeThrown(attacker, throwInfo, skillId, skillLvl);
    }

    private void Event_KnockBack(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        LogicLiveObject attacker = (LogicLiveObject)param[0];
        SkillKnockBackInfo knockBackInfo = (SkillKnockBackInfo)param[1];
        unitLive.KnockBack(attacker, knockBackInfo);
    }

    private void Event_SkillMove(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        SkillMoveInfo moveInfo = (SkillMoveInfo)param[0];
        unitLive.SkillMove(moveInfo);
    }

    private void Event_Attracted(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        SkillAttractedInfo attractedInfo = (SkillAttractedInfo)param[0];
        unitLive.Attracted(attractedInfo);
    }

    private void Event_AddAroundBullet(object[] param)
    {
        long bulletGid = (long)param[0];
        PetSkillAroundBullet config = (PetSkillAroundBullet)param[1];
        UnitLive unitLive = this as UnitLive;
        unitLive.AddAroundBullet(bulletGid, config);
    }

    private void Event_RemoveAroundBullet(object[] param)
    {
        long bulletGid = (long)param[0];
        UnitLive unitLive = this as UnitLive;
        unitLive.RemoveAroundBullet(bulletGid);
    }

    private void Event_SetDeadMatType(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.SetMatFlash(AvatarMainFlashType.Die, (int)param[0], (float)(Fix64)param[1], false);
    }

    private void Event_StartFlutter(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        SkillEventFlutter eventFlutter = (SkillEventFlutter)param[0];
        FixVector3 velocity = (FixVector3)param[1];
        unitLive.StartFlutter(eventFlutter, velocity);
    }

    private void Event_StartRushTarget(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        SkillEventRushTarget eventRushTarget = (SkillEventRushTarget)param[0];
        LogicLiveObject target = (LogicLiveObject)param[1];
        unitLive.StartRushTarget(eventRushTarget, target);
    }

    private void Event_StopRushTarget()
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.StopRushTarget();
    }

    private void Event_SkillFreezeChange(object[] param)
    {
        bool isFreeze = (bool)param[0];
        this.TimeScaleCtrl.SetIsSkillFreeze(isFreeze);
    }

    private void Event_ReserveBulletNumChange()
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.ReserveBulletNumChange();
    }

    private void Event_SetDepthLayer(object[] param)
    {
        UnitLive unitLive = this as UnitLive;
        unitLive.SetDepthLayer((int)param[0]);
    }

    //=================================子弹=====================================
    private void BulletEvent_Return()
    {
        UnitBullet unitBullet = this as UnitBullet;
        unitBullet.Return();
    }

    private void BulletEvent_Emit()
    {
        UnitBullet unitBullet = this as UnitBullet;
        unitBullet.Emit();
    }
}
