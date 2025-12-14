using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using UnityEngine;

public static class EffectUtil
{
    public static Effect CreateBodyEffect(long casterGid, SkillEventFx skillEventFx, float timeScale = 1)
    {
        SkillBodyFxInfo bodyEffectInfo = skillEventFx.bodyEffectInfo;
        return CreateBodyEffect(
            casterGid,
            bodyEffectInfo.effectInfo.effectName,
            bodyEffectInfo.effectInfo.effectTime,
            bodyEffectInfo.pointIndex,
            timeScale,
            skillEventFx.isFollowVisible,
            skillEventFx.isFollowPosition);
    }

    public static Effect CreateBodyEffect(long casterGid, SkillBodyFxInfo bodyEffectInfo, float timeScale = 1)
    {
        return CreateBodyEffect(casterGid, bodyEffectInfo.effectInfo.effectName, bodyEffectInfo.effectInfo.effectTime, bodyEffectInfo.pointIndex, timeScale);
    }

    public static Effect CreateHittedEffect(long casterGid, long hostGid, SkillFxInfo effectInfo, int effectPointIndex, bool isFollowRotation, FaceDir faceDir)
    {
        if (string.IsNullOrEmpty(effectInfo.effectName))
            return null;
        Effect effect = EffectManager.Instance.CreateEffect();
        EffectStartData effectStartData = new EffectStartData();
        effectStartData.effectName = effectInfo.effectName;
        effectStartData.playTime = effectInfo.effectTime;
        effectStartData.hostGid = hostGid;
        effectStartData.casterGid = casterGid;
        effectStartData.modelEffectPointIndex = effectPointIndex;
        effectStartData.isFollowRotation = isFollowRotation;
        effectStartData.initEulerAngles = faceDir == FaceDir.Left ? new Vector3(0, 180, 0) : Vector3.zero;
        effectStartData.isFollowVisible = false;
        effectStartData.timeSpaceType = EffectTimeSpaceType.FollowCaster;
        effect.OnStart(effectStartData);
        return effect;
    }

    public static Effect CreateBodyEffect(long hostGid, string effectName, float effectDuration, int effectPoint, float timeScale = 1, bool isFollowVisible = true, bool isFollowPosition = true)
    {
        if (string.IsNullOrEmpty(effectName))
            return null;
        Effect effect = EffectManager.Instance.CreateEffect();
        EffectStartData data = new EffectStartData();
        data.effectName = effectName;
        data.playTime = effectDuration;
        data.modelEffectPointIndex = effectPoint;
        data.isFollowRotation = true;
        data.isFollowPosition = isFollowPosition;
        data.hostGid = hostGid;
        data.casterGid = hostGid;
        data.timeScale = timeScale;
        data.isFollowVisible = isFollowVisible;
        effect.OnStart(data);
        return effect;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="casterGid"></param>
    /// <param name="effectId">FightEffect配置Id</param>
    /// <param name="timeScale"></param>
    /// <returns></returns>
    public static Effect CreateBodyEffect(long casterGid, int effectId, float timeScale = 1, bool isFollowVisible = true)
    {
        FightEffect effectConfig = LogicConfigManager.Instance.FightEffect_id[effectId];
        if (effectConfig != null)
        {
            return CreateBodyEffect(casterGid, effectConfig.name, effectConfig.duration, effectConfig.point, timeScale, isFollowVisible);
        }
        else
        {
            return null;
        }
    }

    public static Effect CreateIgnorPlayTimeSpaceEffect(long hostGid, int effectId)
    {
        FightEffect effectConfig = LogicConfigManager.Instance.FightEffect_id[effectId];
        if (effectConfig == null)
            return null;
        Effect effect = EffectManager.Instance.CreateEffect();
        EffectStartData data = new EffectStartData();
        data.effectName = effectConfig.name;
        data.playTime = effectConfig.duration;
        data.modelEffectPointIndex = effectConfig.point;
        data.isFollowRotation = true;
        data.hostGid = hostGid;
        data.timeSpaceType = EffectTimeSpaceType.Ignor;
        effect.OnStart(data);
        return effect;
    }

    public static Effect CreateDefaultBodyEffect(long hostGid, string effectName, float effectDuration = -1)
    {
        if (string.IsNullOrEmpty(effectName))
            return null;

        Effect effect = EffectManager.Instance.CreateEffect();
        EffectStartData data = new EffectStartData();
        data.effectName = effectName;
        data.playTime = effectDuration;
        data.hostGid = hostGid;
        data.casterGid = hostGid;
        data.isFollowRotation = true;
        data.modelEffectPointIndex = 0;
        effect.OnStart(data);
        return effect;
    }

    public static Effect CreateFollowEffect(long hostGid, long casterId, SkillFxInfo effectInfo, bool isFollowPosition = true)
    {
        if (string.IsNullOrEmpty(effectInfo.effectName))
            return null;

        Effect effect = EffectManager.Instance.CreateEffect();
        EffectStartData data = new EffectStartData();
        data.effectName = effectInfo.effectName;
        data.playTime = effectInfo.effectTime;
        data.hostGid = hostGid;
        data.casterGid = casterId;
        data.isFollowRotation = true;
        data.isFollowPosition = isFollowPosition;
        data.followPoint = UnitManager.Instance.GetUpdateUnit(hostGid).Transform;
        effect.OnStart(data);
        return effect;
    }


}
