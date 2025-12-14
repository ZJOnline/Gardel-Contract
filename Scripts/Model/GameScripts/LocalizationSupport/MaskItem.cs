using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaskItem : MonoBehaviour
{
    public RectTransform ViewPort;
    public RectTransform HostRectTrans;

    public event Action OnEnterViewPort;
    public event Action OnExitViewPort;

    //public GameObject test;

    bool m_lastOverLap;
    public bool LastOverLap => m_lastOverLap;

    private void LateUpdate()
    {
        if (ViewPort == null || HostRectTrans == null)
            return;
        var vpRect = ViewPort.rect;
        var hostRect = HostRectTrans.rect;
        var releativePos = ViewPort.InverseTransformPoint(HostRectTrans.position);
        releativePos.x -= HostRectTrans.rect.width * (HostRectTrans.pivot.x - 0.5f);
        releativePos.y -= HostRectTrans.rect.height * (HostRectTrans.pivot.y - 0.5f);
        hostRect.center = releativePos;
        var temp = vpRect.Overlaps(hostRect);
        //test.SetActive(temp);
        if (m_lastOverLap == temp) return;

        m_lastOverLap = temp;
        if (m_lastOverLap) OnEnterViewPort?.Invoke();
        else OnExitViewPort?.Invoke();

    }
}
