using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ScrollGapTool : MonoBehaviour
{
    public ScrollRect scrollview;
    [FormerlySerializedAs("Gap")]
    [Range(0f, 1f)]
    public float XGap = 1;
    [Range(0f, 1f)]
    public float YGap = 0;

    private void LateUpdate()
    {
        var temp = (transform as RectTransform).anchoredPosition;
        temp.x = scrollview.content.anchoredPosition.x * XGap;
        temp.y = scrollview.content.anchoredPosition.y * YGap;
        (transform as RectTransform).anchoredPosition = temp;
    }
}
