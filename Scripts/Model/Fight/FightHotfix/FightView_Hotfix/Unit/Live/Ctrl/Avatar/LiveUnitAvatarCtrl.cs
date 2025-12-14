using ETModel;
using GameCore.Layer;
using System.Linq;
using System.Text;
using UnityEngine;

public class LiveUnitAvatarCtrl : LiveUnitCtrlBase, IAvatarEffectHandler
{
    public LiveUnitAvatarCtrl(UnitBase unit) : base(unit)
    {
        AvatarModel = new AvatarModel(this);
        AvatarSkinEffect = new AvatarSkinEffect(this, unit);
        AvatarStatusEffect = new AvatarStatusEffect(this, unit);
    }

    public override void OnReset()
    {
        if (!IsActive)
        {
            IsActive = true;
            AvatarModel.OnReset();
            AvatarSkinEffect.OnReset();
            AvatarStatusEffect.OnReset();
        }
    }
    public override void OnDispose()
    {
        if (IsActive)
        {
            IsActive = false;
            AvatarModel.OnDispose();
            AvatarSkinEffect.OnDispose();
            AvatarStatusEffect.OnDispose();
        }
    }

    public override void OnUpdate(float deltaTime)
    {
        if (IsActive)
        {
            AvatarModel.OnUpdate(deltaTime);
            //var slots = AvatarModel.SkeletonAnimation.skeleton.Slots.ToList();
            //for (var i = 0; i < slots.Count; i++)
            //{
            //    var slot = slots[i];
            //    if (i % 2 == 0)
            //    {
            //        bool isVisible = (int)Time.time % 2 == 1;
            //        SetSlotVisible(slot.Data.Name, isVisible);
            //    }
            //}
        }
    }



    public async ETTask<AvatarModel> InitAvatarCtrl(int modelId, float modelScale, string skinName = null, string[] effects = null)
    {
        skinName = string.IsNullOrEmpty(skinName) ? "default" : skinName;
        modelScale = Mathf.Approximately(modelScale, 0) ? 1 : modelScale;
        AvatarModel avatarModel = await SetModel(modelId, modelScale);
        if (avatarModel != null)
        {
            SetSkin(skinName);
            SetSkinEffect(effects);
            ShaderManager.Instance.RefreshShader(_unitLive.GameObject);
            GameLayer.SetLayer(_unit.Transform.gameObject, GameLayer.Hidden, true);
            return avatarModel;
        }
        return null;
    }

    private async ETTask<AvatarModel> SetModel(int modelId, float modelScale)
    {
        bool isSucc = await AvatarModel.SetModel(modelId, modelScale);
        return isSucc ? AvatarModel : null;
    }

    private void SetSkin(string skinName)
    {
        //AvatarModel.SkeletonAnimation.Skeleton.SetSkin(skinName);
    }

    private void SetSkinEffect(string[] effects)
    {
        if (IsActive)
        {
            AvatarSkinEffect.SetSkinEffect(effects);
        }
    }

    private void PlaySkinEffect()
    {
        if (IsActive)
        {
            AvatarSkinEffect.PlayEffect(false);
        }
    }

    private void StopSkinEffect()
    {
        if (IsActive)
        {
            AvatarSkinEffect.StopEffect();
        }
    }

    private void SetStatusEffect(int pointId, string effectName, bool replay)
    {
        if (IsActive)
        {
            AvatarStatusEffect.SetStatusEffect(pointId, effectName, replay);
        }
    }

    public Transform GetPoint(int index)
    {
        return AvatarModel.GetPoint(index);
    }

    public bool IsPointFollowBoneScale(int index)
    {
        return AvatarModel.IsPointFollowBoneScale(index);
    }

    public Transform GetHitPoint()
    {
        return AvatarModel.GetHitPoint();
    }

    public Transform GetHudPoint()
    {
        return AvatarModel.GetHudPoint();
    }

    bool IAvatarEffectHandler.IsFashionEffectShow()
    {
        return IsActive;
    }

    bool IAvatarEffectHandler.IsStatusEffectShow()
    {
        return IsActive;
    }

    #region Flash
    public void SetMatFlash(int mainType, int type, float duration, bool autoRecover, object data)
    {
        if (IsActive)
        {
            AvatarModel.StartFlash(mainType, type, duration, autoRecover, data);
        }
    }

    public void StopMatFlash(int mainType, int type)
    {
        if (IsActive)
        {
            AvatarModel.StopFlash(mainType, type);
        }
    }
    #endregion

    public void SetAlpha(float alpha)
    {
        if (AvatarModel != null && AvatarModel.SkeletonAnimation != null)
        {
            AvatarModel.SkeletonAnimation.Skeleton.A = alpha;
        }
    }

    public void SetSlotGroupVisible(int slotGroupId, bool isVisible)
    {
        AvatarModel?.SetSlotGroupVisible(slotGroupId, isVisible);
    }

    private AvatarModel AvatarModel { get; set; }
    private AvatarSkinEffect AvatarSkinEffect { get; set; }
    private AvatarStatusEffect AvatarStatusEffect { get; set; }
    private bool IsActive { get; set; }
    public Transform RootTransform { get { return Unit.Transform; } }
}
