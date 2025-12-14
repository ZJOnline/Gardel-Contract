using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[AddComponentMenu("UI/ButtonEx")]
public class ButtonEx : Button
{
    public bool UsePressEffect = true;
    public bool EnableGrayEffect = true;
    private bool IsHover;
    [SerializeField]
    public float longBtnTime = 1f;
    public int ClickAudio_Interactable = 29;
    public int ClickAudio_disinteractable = 33;

    private Material m_sourceMat;

    private float timePressStarted;
    public ButtonClickedEvent longOnClick = new ButtonClickedEvent();
    private bool isPointerDown = false;
    public bool longPressTriggered = false;
    public ButtonClickedEvent OnInValidClick = new ButtonClickedEvent();
    public System.Action ExitClickAction;

    public override void OnPointerDown(PointerEventData eventData)
    {
        timePressStarted = Time.time;
        isPointerDown = true;
        longPressTriggered = false;
        base.OnPointerDown(eventData);
        UpdatePressEffect();
        if (interactable)
        {
            if (ClickAudio_Interactable != 0) AudioPlayer.PlaySFX?.Invoke(ClickAudio_Interactable, false);
        }
        else
        {
            if (ClickAudio_disinteractable != 0) AudioPlayer.PlaySFX?.Invoke(ClickAudio_disinteractable, false);
            OnInValidClick.Invoke();
        }
    }

    private void Update()
    {
        if (isPointerDown && !longPressTriggered)
        {
            if (Time.time - timePressStarted > longBtnTime)
            {
                longPressTriggered = true;
                longOnClick.Invoke();
            }
        }
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        isPointerDown = false;
        base.OnPointerUp(eventData);

        UpdatePressEffect();
        ExitClickAction?.Invoke();
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        IsHover = false;
        base.OnPointerExit(eventData);

        UpdatePressEffect();
        ExitClickAction?.Invoke();
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        IsHover = true;
        base.OnPointerEnter(eventData);

        UpdatePressEffect();
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);

        if (UsePressEffect && state == SelectionState.Disabled)
        {
            transform.localScale = Vector3.one;
        }

        if (!EnableGrayEffect) return;

        if (image != null)
        {
            if (state == SelectionState.Disabled)
            {
                if (m_sourceMat == null)
                    m_sourceMat = image.material;
                image.SetUIGray();
            }
            else
                image.Recovery(m_sourceMat);
        }
    }

    public void UpdatePressEffect()
    {
        if (interactable && UsePressEffect)
        {
            if (IsHover && IsPressed())
                transform.localScale = Vector3.one * 0.9f;
            else
                transform.localScale = Vector3.one;
        }
    }
}
