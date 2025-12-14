using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
/// <summary>
/// 长按按钮
/// </summary>
public class HoldTouchButton : Button
{
    public event System.Action<bool> TouchAction;
    public object parameter;
    public object parameter1;
    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);
        if (TouchAction != null)
            TouchAction(false);
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        if (TouchAction != null)
            TouchAction(true);
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);
        if (TouchAction != null)
            TouchAction(false);
    }
    public void CleanListener() {
        TouchAction = null;
    }

}
