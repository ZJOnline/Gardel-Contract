using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CosinHoriLayout : HorizontalLayoutGroup
{
    private bool dontCalc;
    public float offset = 0;

    public override void SetLayoutHorizontal()
    {
        if (dontCalc) return;

        base.SetLayoutHorizontal();

        dontCalc = true;
        _SetYPos();
        dontCalc = false;
    }

    public override void SetLayoutVertical()
    {
        if (dontCalc) return;

        base.SetLayoutVertical();

        dontCalc = true;
        _SetYPos();
        dontCalc = false;
    }

    private void _SetYPos()
    {
        foreach (var child in rectChildren)
        {
            if (!child.gameObject.activeSelf) continue;

            var pos = child.transform.position;
            var dist = Vector2.Distance(child.position, transform.position);
            pos.y += Mathf.Cos(dist) * (1 + offset);
            child.transform.position = pos;
        }
    }

    public void SetDirtyEx()
    {
        SetDirty();
        Canvas.ForceUpdateCanvases();
    }
}
