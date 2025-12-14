using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AvatarEffect
{
    public AvatarEffect(IAvatarEffectHandler ctrl, I3DPos owner)
    {
        AvatarCtrl = ctrl;
        Owner = owner;
        Dict = new Dictionary<int, AvatarEffectItem>();
    }
    public void OnReset()
    {
        if (!IsActive)
        {
            IsActive = true;
        }
    }
    public void OnDispose()
    {
        if (IsActive)
        {
            IsActive = false;
            ClearEffect();
        }
    }
    protected void ClearEffect()
    {
        using (Dictionary<int, AvatarEffectItem>.Enumerator e = Dict.GetEnumerator())
        {
            while (e.MoveNext()) e.Current.Value.OnDispose();
        }
        Dict.Clear();
    }
    protected void SetEffect(int pointId, string effectName, bool replay)
    {
        if (IsActive)
        {
#pragma warning disable CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
            GetAvatarEffectItem(pointId).SetEffect(effectName, replay);
#pragma warning restore CS4014 // 由于此调用不会等待，因此在调用完成前将继续执行当前方法
        }
    }
    public void PlayEffect(bool replay)
    {
        if (IsActive)
        {
            using (Dictionary<int, AvatarEffectItem>.Enumerator e = Dict.GetEnumerator())
            {
                while (e.MoveNext()) e.Current.Value.PlayEffect(replay);
            }
        }
    }
    public void StopEffect()
    {
        if (IsActive)
        {
            using (Dictionary<int, AvatarEffectItem>.Enumerator e = Dict.GetEnumerator())
            {
                while (e.MoveNext()) e.Current.Value.StopEffect();
            }
        }
    }
    private AvatarEffectItem GetAvatarEffectItem(int pointId)
    {
        AvatarEffectItem item;
        if (!Dict.TryGetValue(pointId, out item))
        {
            item = new AvatarEffectItem();
            Dict.Add(pointId, item);
        }
        item.OnReset(pointId, this);
        return item;
    }
    protected Dictionary<int, AvatarEffectItem> Dict { get; private set; }
    protected IAvatarEffectHandler AvatarCtrl { get; private set; }
    public I3DPos Owner { get; private set; }
    protected bool IsActive { get; private set; }
    public abstract bool IsShow { get; }
    public Transform GetEffectPoint(int pointId)
    {
        return AvatarCtrl.GetPoint(pointId);
    }
}
