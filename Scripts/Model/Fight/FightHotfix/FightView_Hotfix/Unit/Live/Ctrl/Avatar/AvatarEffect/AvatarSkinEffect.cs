using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarSkinEffect : AvatarEffect
{
    public AvatarSkinEffect(IAvatarEffectHandler ctrl, I3DPos owner) : base(ctrl, owner)
    {

    }

    public override bool IsShow
    {
        get { return IsActive && AvatarCtrl.IsFashionEffectShow(); }
    }

    public void SetSkinEffect(string[] effect)
    {
        if (IsActive)
        {
            ClearEffect();
            if (effect != null)
            {
                for (int i = 0; i < effect.Length; ++i)
                {
                    SetEffect(i, effect[i], false);
                }
            }
        }
    }
}
