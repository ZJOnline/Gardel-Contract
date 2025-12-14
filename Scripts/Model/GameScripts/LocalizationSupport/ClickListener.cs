using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickListener : Graphic, IPointerClickHandler, IEventSystemHandler,IPointerDownHandler,IPointerUpHandler
{
    public Action<UnitUIModel> OnClicked;

    public UnitUIModel m_target;
    private Camera m_targetCamera;
    private Camera m_uiCamera;


    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        return true;
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
    }

    protected override void OnDisable()
    {
        OnClicked = null;
        base.OnDisable();
    }

    private void Update()
    {
        if (m_target == null || m_targetCamera == null || m_uiCamera == null) return;

        var pos = worldPosToUIWolrdPos(m_targetCamera, m_uiCamera, m_target.GameObject.transform.position);
        rectTransform.position = pos;
        var temp = rectTransform.localPosition;
        temp.z = 0;
        rectTransform.localPosition = temp;
    }

    public void Track(Camera goCam, Camera uiCamera, UnitUIModel go)
    {
        m_target = go;
        m_targetCamera = goCam;
        m_uiCamera = uiCamera;
    }

    static Vector3 worldPosToUIWolrdPos(Camera goCam, Camera uiCamera, Vector3 woldPosition)
    {
        var screenPos = RectTransformUtility.WorldToScreenPoint(goCam, woldPosition);
        return uiCamera.ScreenToWorldPoint(screenPos);
    }

    public void StopTrack()
    {
        m_target = null;
        m_targetCamera = null;
        m_uiCamera = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (m_target != null)
            OnClicked?.Invoke(m_target);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }
}
