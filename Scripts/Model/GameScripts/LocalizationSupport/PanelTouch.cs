using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PanelTouch : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public RectTransform Rect_Content;
    public bool horizontal = true;
    public bool vertical = true;

    private RectTransform Rect_Panel;
    private Vector2 Bound_LB = Vector2.zero;
    private Vector2 Bound_RT = Vector2.zero;

    private void Awake()
    {
        Rect_Panel = gameObject.transform as RectTransform;
        //设置为居中模式
        Vector2 vec = new Vector2(0.5f, 0.5f);
        Rect_Panel.anchorMin = vec;
        Rect_Panel.anchorMax = vec;
        Rect_Panel.pivot = vec;
    }

    void Start()
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //计算出左下和右上的极限坐标
        Bound_LB = new Vector2(Rect_Panel.rect.width / 2 - Rect_Content.rect.width / 2, Rect_Panel.rect.height / 2 - Rect_Content.rect.height / 2);
        Bound_RT = new Vector2(Rect_Content.rect.width / 2 - Rect_Panel.rect.width / 2, Rect_Content.rect.height / 2 - Rect_Panel.rect.height / 2);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.delta;
        Vector2 nextpos = Rect_Panel.anchoredPosition + delta;
        if (horizontal)
        {
            if(nextpos.x < Bound_LB.x)
            {
                nextpos.x = Bound_LB.x;
            }
            else if(nextpos.x > Bound_RT.x)
            {
                nextpos.x = Bound_RT.x;
            }
        }
        if (vertical)
        {
            if(nextpos.y < Bound_LB.y)
            {
                nextpos.y = Bound_LB.y;
            }
            else if (nextpos.y > Bound_RT.y)
            {
                nextpos.y = Bound_RT.y;
            }
        }
        Rect_Panel.anchoredPosition = nextpos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        
    }
}
