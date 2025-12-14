using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioBGPlayer : MonoBehaviour
{
    public static Action<int, int> PlaySFX;

    [Header("过度音效")]
    public int AudioId_Pro;
    [Header("背景音乐")]
    public int AudioId_BG;

    private void OnEnable()
    {
        PlaySFX?.Invoke(AudioId_Pro, AudioId_BG);
    }
}
