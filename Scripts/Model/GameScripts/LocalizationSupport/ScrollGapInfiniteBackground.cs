using System;
using System.Collections;
using System.Collections.Generic;
using GPCommon;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// 根据ScrollView无限拼接背景
/// </summary>
public class ScrollGapInfiniteBackground : MonoBehaviour
{
    private static Canvas canvas;
    private static RectTransform canvasRectTransform;
    
    public ScrollRect scrollview;
    /// <summary>
    /// 无限拼接：左对齐；根据ScrollView显示区域自动拼接图片
    /// </summary>
    [Tooltip("无限拼接图片")]
    public GameObject InfiniteJointGO;
    [FormerlySerializedAs("Gap")]
    [Range(0f, 1f)]
    public float XGap = 1;
    [Range(0f, 1f)]
    public float YGap = 0;

    private RectTransform rectTransform;
    private RectTransform viewPortRectTransform;
    private GameObjectPool objectPool;

    private Vector3[] fourCornersArray = new Vector3[4];
    private Rect joinGORect;

    private float contentWidth;
    private int totalItemCount;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        viewPortRectTransform = scrollview.viewport;
        var rt = InfiniteJointGO.GetComponent<RectTransform>();
        joinGORect = rt.rect;
        InfiniteJointGO.SetActiveEx(false);
        objectPool = GameObjectPool.CreateSetActivePool("Infinite " + name, scrollview.transform.parent);
        
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
            canvasRectTransform = canvas.GetComponent<RectTransform>();
        }
        
    }

    private GameObject PoolGet(Transform parent)
    {
        var go = objectPool.Get(InfiniteJointGO, parent);
        go.SetActiveEx(true);
        return go;
    }

    private void PoolRemove(GameObject go)
    {
        objectPool.Release(go);
    }
    
    public Vector3 GetItemCornerPosInViewPort(GameObject item)
    {
        var rt = item.transform as RectTransform;
        rt.GetWorldCorners(fourCornersArray);
        return viewPortRectTransform.InverseTransformPoint(fourCornersArray[0]);
    }
    
    private void JointUpdate()
    {
        if (InfiniteJointGO == null)
        {
            return;
        }

        if (contentWidth.Equals(scrollview.content.rect.width))
        {
            return;
        }
        contentWidth = scrollview.content.rect.width;

        int count = Mathf.CeilToInt(((contentWidth - canvasRectTransform.sizeDelta.x) * XGap + canvasRectTransform.sizeDelta.x) / joinGORect.width);
        if (count == totalItemCount)
        {
            return;
        }
        
        totalItemCount = count;
        
        for (int i = 0; i < count; i++)
        {
            var go = PoolGet(transform);
            var p = go.transform.localPosition;
            p.x = i * joinGORect.width;
            go.transform.localPosition = p;
        }
        
        // float x = GetItemCornerPosInViewPort(InfiniteJointGO).x;
        // if (x + viewPortRectTransform.rect.width >= 0)
        // {
        //     var nextObj = GameObject.Instantiate(InfiniteJointGO);
        //     nextObj.transform.localScale = Vector3.one;
        //     Vector3 pos = InfiniteJointGO.transform.localPosition;
        //     // pos.x += ;
        //     // nextObj.transform.localPosition = 
        // }

        // Debug.Log("CornerPos " + x + "," + viewPortRectTransform.rect.width);
    }
    
    private void LateUpdate()
    {
        var temp = rectTransform.anchoredPosition;
        var ctxPos = scrollview.content.anchoredPosition;
        temp.x = ctxPos.x * XGap;
        temp.y = ctxPos.y * YGap;
        if (!temp.Equals(rectTransform.anchoredPosition))
        {
            rectTransform.anchoredPosition = temp;
        }

        JointUpdate();
    }
}
