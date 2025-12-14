using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalEffectLoader : MonoBehaviour
{
    public static Func<LocalEffectLoader, GameObject> LocalizieEffect;
    public static Action<GameObject> ReleaseEffect;

    GameObject EffectGo;

    public List<EnumGameLanguage> GameLang = new List<EnumGameLanguage>();
    public List<EffectSetting> Settings = new List<EffectSetting>();

    public int DelayLoadFrame = 0;

    public EffectSetting GetConfigByLanguage(EnumGameLanguage lang)
    {
        if (GameLang.Count == 0) return null;

        if (GameLang.Contains(lang))
        {
            var effectString = Settings[GameLang.IndexOf(lang)];
            if (string.IsNullOrEmpty(effectString.EffectName)) //fallback
                return Settings[0];
            else
                return effectString;
        }
        else
        {
            return Settings[0];
        }
    }

    private void Awake()
    {
        _tryloadEffect();
    }

    private void _tryloadEffect()
    {
        if (EffectGo != null) return;
        if (DelayLoadFrame > 0) return;

        EffectGo = LocalizieEffect?.Invoke(this);
    }

    private void Update()
    {
        _tryloadEffect();

        if (DelayLoadFrame > 0)
            DelayLoadFrame--;
    }

    private void OnDestroy()
    {
        if (EffectGo != null)
        {
            ReleaseEffect?.Invoke(EffectGo);
            EffectGo = null;
        }
    }

    [Serializable]
    public class EffectSetting
    {
        public string EffectName;
        public Vector3 LocalPosition = Vector3.zero;
        public Vector3 LocalScale = Vector3.one;
    }
}
