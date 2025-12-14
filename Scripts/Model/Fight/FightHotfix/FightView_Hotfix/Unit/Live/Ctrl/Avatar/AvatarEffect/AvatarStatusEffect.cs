using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarStatusEffect : AvatarEffect
{
    public AvatarStatusEffect(IAvatarEffectHandler ctrl, I3DPos owner) : base(ctrl, owner)
    {

    }

    public override bool IsShow
    {
        get { return IsActive && AvatarCtrl.IsStatusEffectShow(); }
    }

    public void SetStatusEffect(int pointId, string effectName, bool replay)
    {
        if (IsActive)
        {
            SetEffect(pointId, effectName, replay);
        }
    }
}
