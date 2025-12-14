using ETModel;
using GameCore.Layer;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AvatarAssetModelWrap
{
    public int Id { get; private set; }
    public ModelPropsProxy Proxy { get; private set; }
    public SkeletonAnimation SkeletonAnimation => Proxy?.SkeletonAnimation;
    public Material OriginalMat => _originalMat;
    private MeshRenderer MeshRenderer => Proxy?.MeshRenderer;


    private Transform _modelTransform;
    private Material _originalMat;
    private DepthControl _depthControl = new DepthControl();

    public bool Init(GameObject model, int id)
    {
        if (_modelTransform != null || model == null)
        {
            return false;
        }
        Proxy = model.GetComponent<ModelPropsProxy>();
        if (Proxy == null)
        {
            Log.Error($"美术大大，此模型未挂脚本：{id}");
            return false;
        }
        _modelTransform = model.transform;
        _originalMat = MeshRenderer.sharedMaterial;
        Id = id;
        return true;
    }

    public void Reset(Transform parent, int layer, float modelScale, I3DPos owner)
    {
        if (_modelTransform != null)
        {
            _modelTransform.SetParent(parent);
            _modelTransform.localPosition = Vector3.zero;
            _modelTransform.localEulerAngles = Vector3.zero;
            //_modelTransform.localScale = new Vector3(modelScale, modelScale, modelScale);
            //var localScale = _modelTransform.localScale;
            //_modelTransform.localScale = new Vector3(Mathf.Abs(localScale.x), localScale.y, localScale.z);
            SkeletonAnimation.Skeleton.A = 1;
            SetLocalScale(modelScale);
            Enabled = true;
            Layer = layer;
            _depthControl.SetDepth(new Renderer[] { MeshRenderer }, GameClass.Effect.EffectDepthType.Normal, owner);
        }
    }

    public void Away(Transform parent)
    {
        if (_modelTransform != null)
        {
            _depthControl.Disable();
            _modelTransform.SetParent(parent);
            SkeletonAnimation.skeleton.hideOrder.Clear();
            Enabled = false;
        }
    }

    public void SetLocalScale(float scale)
    {
        if (_modelTransform != null)
        {
            _modelTransform.localScale = Vector3.one * scale;
        }
    }

    public void SetSlotGroupVisible(int slotGroupId, bool isVisible)
    {
        if(Proxy != null && Proxy.SlotGroupDic.TryGetValue(slotGroupId, out ModelSlotGroupValue value))
        {
            foreach(string slotName in value.slotNameList)
            {
                SetSlotVisible(slotName, isVisible);
            }
        }
    }

    private void SetSlotVisible(string slotName, bool isVisible)
    {
        Slot slot = SkeletonAnimation.skeleton.FindSlot(slotName);
        if (isVisible)
        {
            SkeletonAnimation.skeleton.hideOrder.Remove(slot);
        }
        else
        {
            SkeletonAnimation.skeleton.hideOrder.Add(slot);
        }
    }

    public bool Enabled
    {
        set
        {
            if (SkeletonAnimation != null)
            {
                SkeletonAnimation.enabled = value;
            }
            if (MeshRenderer != null)
            {
                MeshRenderer.enabled = value;
            }
        }
    }

    public int Layer
    {
        set
        {
            if (Proxy != null && Proxy.gameObject.layer != value)
            {
                GameLayer.SetLayer(Proxy.gameObject, value, true);
            }
        }
    }

    public void Dispose()
    {
        if (Proxy != null)
        {
            Object.Destroy(Proxy);
            Proxy = null;
        }
        if (_modelTransform != null)
        {
            _depthControl.Disable();
            Object.Destroy(_modelTransform.gameObject);
            _modelTransform = null;
        }
    }
}
