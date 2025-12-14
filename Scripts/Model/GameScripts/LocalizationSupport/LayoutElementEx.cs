using UnityEngine;
using System.Collections;
using UnityEngine.UI;
[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class LayoutElementEx : LayoutElement
{
    [SerializeField] private float m_MaxWidth = -1;
    [SerializeField] private float m_MaxHeight = -1;
    RectTransform rectTransform => transform as RectTransform;
    protected override void OnEnable()
    {
        base.OnEnable();

    }
    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        RefreshView();
    }
    public override void CalculateLayoutInputVertical()
    {
        base.CalculateLayoutInputVertical();
        RefreshView();
    }
    protected override void OnCanvasHierarchyChanged()
    {
        base.OnCanvasHierarchyChanged();
        RefreshView();
    }
    public void RefreshView()
    {
        if (m_MaxHeight >= 0)
        {
            if (rectTransform.sizeDelta.y > m_MaxHeight)
            {
                rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, m_MaxHeight);
                //rectTransform.sizeDelta.Set(rectTransform.sizeDelta.x, m_MaxHeight);
                //Debug.Log("Set Height=>" + rectTransform.sizeDelta);
            }
        }
        if (m_MaxWidth >= 0)
        {
            if (rectTransform.sizeDelta.x > m_MaxWidth)
            {
                rectTransform.sizeDelta = new Vector2(m_MaxWidth, rectTransform.sizeDelta.y);
                //rectTransform.sizeDelta.Set(m_MaxWidth, rectTransform.sizeDelta.y);
                //Debug.Log("Set Width=>" + rectTransform.sizeDelta);
            }
        }
    }
}
