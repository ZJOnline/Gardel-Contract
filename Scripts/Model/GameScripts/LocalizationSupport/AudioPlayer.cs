using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    public static Action<int, bool> PlaySFX;

    [Header("出现时音效")]
    public int AudioId_Enable;
    [Header("消失时音效")]
    public int AudioId_Disable;

    public int lastPlayedFrameCount = 0;

    private void OnEnable()
    {
        if (lastPlayedFrameCount == Time.frameCount) return;

        if (AudioId_Enable == 0) return;

        PlaySFX?.Invoke(AudioId_Enable, false);

        lastPlayedFrameCount = Time.frameCount;
    }

    private void OnDisable()
    {
        if (AudioId_Disable == 0) return;

        PlaySFX?.Invoke(AudioId_Disable, false);
    }
}
