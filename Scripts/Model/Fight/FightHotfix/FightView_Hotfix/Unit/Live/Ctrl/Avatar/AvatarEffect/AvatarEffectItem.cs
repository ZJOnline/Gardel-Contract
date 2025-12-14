using ETModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarEffectItem
{
    public void OnReset(int pointId, AvatarEffect Ctrl)
    {
        if (!IsActive)
        {
            IsActive = true;
            EffectName = null;
            PointId = pointId;
            AvatarEffect = Ctrl;
        }
    }
    public void OnDispose()
    {
        if (IsActive)
        {
            IsActive = false;
            AvatarEffect = null;
            ClearEffect();
        }
    }
    public async ETVoid SetEffect(string effectName, bool replay)
    {
        if (IsActive)
        {
            if(string.IsNullOrEmpty(effectName))
            {
                EffectName = null;
                ClearEffect();
            }
            else if (effectName == EffectName)
            {
                PlayEffect(replay);
            }
            else
            {
                EffectName = effectName;
                EffectAssetWrap effectWrap = await EffectAssetManager.Instance.GetEffectAsset(effectName,AvatarEffect.Owner);
                if (effectWrap == null)
                {
                    return;
                }
                else if (!IsActive || effectWrap.EffectName != EffectName)
                {
                    EffectAssetManager.Instance.ReclaimEffectAsset(effectWrap);
                }
                else
                {
                    ClearEffect();
                    EffectWrap = effectWrap;
                    PlayEffect(replay);
                }
            }
        }
        return;
    }
    private void ClearEffect()
    {
        if (EffectWrap != null)
        {
            EffectAssetManager.Instance.ReclaimEffectAsset(EffectWrap);
            EffectWrap = null;
            EffectName = null;
        }
    }
    public void PlayEffect(bool replay)
    {
        if (IsActive)
        {
            if (AvatarEffect.IsShow && EffectWrap != null)
            {
                Transform parent = AvatarEffect.GetEffectPoint(PointId);
                if (parent != null)
                {
                    EffectWrap.SetParent(parent, Vector3.zero);
                    EffectWrap.Play(replay);
                }
            }
        }
    }
    public void StopEffect()
    {
        if (IsActive)
        {
            if (!AvatarEffect.IsShow && EffectWrap != null)
            {
                EffectWrap.Stop();
            }
        }
    }
    private bool IsActive { get; set; }
    private int PointId { get; set; }
    private string EffectName { get; set; }
    private AvatarEffect AvatarEffect { get; set; }
    private EffectAssetWrap EffectWrap { get; set; }
}
