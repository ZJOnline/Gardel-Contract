using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForceStretch : MonoBehaviour
{
    public static float CutOffRange;
    private RectTransform rectTrans;
    private RectTransform parentRectTrans;

    private void Start()
    {
        rectTrans = transform as RectTransform;
        parentRectTrans = rectTrans.parent as RectTransform;
        float width = rectTrans.rect.width;
        //设置左右居中模式
        rectTrans.anchorMax = new Vector2(0.5f, rectTrans.anchorMax.y);
        rectTrans.anchorMin = new Vector2(0.5f, rectTrans.anchorMin.y);
        rectTrans.sizeDelta = new Vector2(width, rectTrans.sizeDelta.y);
        Update();
    }

    private void Update()
    {
        var desireWidth = parentRectTrans.rect.width + CutOffRange * 2;
        rectTrans.sizeDelta = new Vector2(desireWidth, rectTrans.sizeDelta.y);
    }
}
