using ETModel;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;

public class AvatarModel
{
    private float _modelScale;

    public AvatarModel(LiveUnitAvatarCtrl ctrl)
    {
        AvatarCtrl = ctrl;
        AvatarFlash = new AvatarFlash();
    }

    public void OnReset()
    {
        if (!IsActive)
        {
            IsActive = true;
            ModelId = -1;
            AvatarFlash.OnReset();
        }
    }

    public void OnDispose()
    {
        if (IsActive)
        {
            IsActive = false;
            AvatarFlash.OnDispose();
            ClearModel();
        }
    }

    public void OnUpdate(float deltaTime)
    {
        if (IsActive)
        {
            AvatarFlash.OnUpdate(deltaTime);
        }
    }

    public async ETTask<bool> SetModel(int modelId, float modelScale)
    {
        _modelScale = modelScale;
        if (IsActive)
        {
            if (ModelId == modelId)
            {
                return false;
            }
            else if (modelId <= 0)
            {
                ModelId = 0;
                ClearModel();
                return true;
            }
            else
            {
                ModelId = modelId;
                AvatarAssetModelWrap model = await AvatarAssetsManager.Instance.GetModelAsset(modelId);
                if (model == null)
                {
                    return false;
                }
                else if (!IsActive || ModelId != model.Id)
                {
                    AvatarAssetsManager.Instance.ReclaimModelAsset(model);
                    return false;
                }
                else
                {
                    ClearModel();
                    DoSetModel(model);
                    return true;
                }
            }
        }
        else
        {
            return false;
        }
    }

    private void DoSetModel(AvatarAssetModelWrap model)
    {
        ModelWrap = model;
        ModelWrap.Reset(AvatarCtrl.RootTransform, AvatarCtrl.RootTransform.gameObject.layer, _modelScale, AvatarCtrl.Unit);
        AvatarFlash.ResumeCurFlash(this);
    }


    private void ClearModel()
    {
        if (ModelWrap != null)
        {
            AvatarAssetsManager.Instance.ReclaimModelAsset(ModelWrap);
            ModelWrap = null;
        }
    }

    public void SetModelScale(float modelScale)
    {
        _modelScale = modelScale;
        if (ModelWrap != null)
        {
            ModelWrap.SetLocalScale(modelScale);
        }
    }

    public void ShowModel()
    {
        if (IsActive)
        {
            if (ModelWrap != null)
            {
                ModelWrap.Enabled = true;
            }
        }
    }
    public void HideModel()
    {
        if (IsActive)
        {
            if (ModelWrap != null)
            {
                ModelWrap.Enabled = false;
            }
        }
    }

    public void StartFlash(int mainType, int type, float duration, bool autoRecover, object data)
    {
        if (IsActive)
        {
            AvatarFlash.StartFlash(this, mainType, type, duration, autoRecover, data);
        }
    }

    public void StopFlash(int mainType, int type)
    {
        if (IsActive)
        {
            AvatarFlash.StopFlash(mainType, type);
        }
    }

    public Transform GetPoint(int i)
    {
        if (PropsProxy != null && PropsProxy.Points != null)
        {
            if (i >= 0 && i < PropsProxy.Points.Length)
            {
                return PropsProxy.Points[i];
            }
        }
        return null;
    }

    public bool IsPointFollowBoneScale(int i)
    {
        if(PropsProxy != null)
        {
            return PropsProxy.FollowPointScaleList.Contains(i);
        }
        return false;
    }

    public Transform GetHitPoint()
    {
        if (PropsProxy != null)
        {
            return PropsProxy.HitPoint;
        }
        return null;
    }

    public Transform GetHudPoint()
    {
        if (PropsProxy != null)
        {
            return PropsProxy.HudPoint;
        }
        return null;
    }

    public void SetSlotGroupVisible(int slotGroupId, bool isVisible)
    {
        ModelWrap?.SetSlotGroupVisible(slotGroupId, isVisible);
    }

    private LiveUnitAvatarCtrl AvatarCtrl { get; set; }
    private AvatarFlash AvatarFlash { get; set; }
    private bool IsActive { get; set; }
    private int ModelId { get; set; }
    public AvatarAssetModelWrap ModelWrap { get; private set; }
    public ModelPropsProxy PropsProxy => ModelWrap?.Proxy;
    public Material OriginalMat => ModelWrap?.OriginalMat;
    public SkeletonAnimation SkeletonAnimation => ModelWrap?.SkeletonAnimation;
}
