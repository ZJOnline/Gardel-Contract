using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineImage : MonoBehaviour
{
    public RectTransform Target;

    private RectTransform rectTrans;

    private void Awake()
    {
        rectTrans = transform as RectTransform;
    }

    private void Update()
    {
        if (Target == null) return;
        var direct = (Target.anchoredPosition - rectTrans.anchoredPosition).normalized;
        var distance = Vector2.Distance(Target.anchoredPosition, rectTrans.anchoredPosition);
        var angle = Vector2.SignedAngle(Vector2.up, direct);
        rectTrans.localRotation = Quaternion.Euler(0, 0, angle);
        rectTrans.sizeDelta = new Vector2(rectTrans.sizeDelta.x, distance);
    }
}
