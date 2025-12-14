using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicCageViewer : UnitViewer
{
    public MagicCage CageDataContext => DataContext as MagicCage;
    public Transform EffectNode;

    public override void Init(MistUnit dataContext)
    {
        base.Init(dataContext);

        var scalValue = CageDataContext.Radius * 2 + 1;
        EffectNode.localScale = new Vector3(scalValue, scalValue, 1);
    }
}
