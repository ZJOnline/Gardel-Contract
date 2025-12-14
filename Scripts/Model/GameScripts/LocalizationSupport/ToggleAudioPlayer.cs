using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System.Linq;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Toggle))]
public class ToggleAudioPlayer : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
    public static Action<int> PlayAction;

    [Header("选中音效")]
    public int AudioId = 4;
    [Header("取消音效")]
    public int CloseAudio = 0;
    [Header("无效点击音效")]
    public int Audio_disinteractable = 33;

    Toggle toggle;
    public bool disableAudio = false;
    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.Add(OnValueChange);
    }

    private void OnValueChange(bool obj)
    {
        if (!disableAudio)
        {
            if (obj)
            {
                PlayAction?.Invoke(AudioId);
            }
            else
            {
                if (CloseAudio != 0)
                    PlayAction?.Invoke(CloseAudio);
            }
        }
        if (obj && disableAudio)
            disableAudio = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!toggle.interactable)
        {
            if (Audio_disinteractable != 0)
                PlayAction?.Invoke(Audio_disinteractable);
        }
    }
}
