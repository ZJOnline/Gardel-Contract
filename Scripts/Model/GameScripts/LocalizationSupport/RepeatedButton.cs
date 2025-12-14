using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RepeatedButton : ButtonEx
{
    [SerializeField]
    public float Repeat = 0.5f;

    [SerializeField]
    public int EnableRepeatTurboTime = 0;
    [SerializeField]
    public float RepeatTurbo = 0.001f;

    private bool m_isRepeatMode = false;
    private float m_repeatTime = -1;

    public event Action OnEventPointerDown;
    public event Action OnEventPointerUpOrExit;

    public override void OnPointerDown(PointerEventData eventData)
    {
        m_repeatTime = 0;
        base.OnPointerDown(eventData);

        OnEventPointerDown?.Invoke();
    }
    protected override void OnDisable()
    {
        base.OnDisable();

        m_isRepeatMode = false;
        turboTime = 0;

        m_repeatTime = -1;
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        base.OnPointerExit(eventData);

        m_isRepeatMode = false;
        turboTime = 0;

        m_repeatTime = -1;

        OnEventPointerUpOrExit?.Invoke();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        base.OnPointerUp(eventData);

        if (!m_isRepeatMode)
            if (interactable) onClick?.Invoke();

        m_isRepeatMode = false;
        turboTime = 0;

        m_repeatTime = -1;

        OnEventPointerUpOrExit?.Invoke();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
    }

    private float turboTime = 0;
    private void Update()
    {
        if (m_repeatTime >= 0)
        {
            m_repeatTime += Time.deltaTime;
            var repeatInterval = EnableRepeatTurboTime > 0 && turboTime >= EnableRepeatTurboTime ? RepeatTurbo : Repeat;
            if (m_repeatTime >= repeatInterval)
            {
                m_isRepeatMode = true;
                m_repeatTime = 0;
                if (interactable)
                {
                    if (EnableRepeatTurboTime > 0)
                    {
                        for (int i = 0; i < turboTime / EnableRepeatTurboTime; i++)
                            onClick?.Invoke();
                    }
                    else
                    {
                        onClick?.Invoke();
                    }
                }
                turboTime++;
            }
        }
    }
}
