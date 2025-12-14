using GameClass;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleSpineLoader : MonoBehaviour
{
    public static Func<RoleSpineLoader, GameObject> LocalizieRoleSpine;
    public static Action<GameObject> ReleaseSpine;

    GameObject EffectGo;

    SkeletonGraphic spine;
    CanvasGroup canvasGroup;
    public List<RoleSex> GameSex = new List<RoleSex>();
    public List<PrefabSetting> Settings = new List<PrefabSetting>();

    public int DelayLoadFrame = 0;

    public PrefabSetting GetByRoleSex(RoleSex sex)
    {
        if (GameSex.Count == 0) return null;

        if (GameSex.Contains(sex))
        {
            var effectString = Settings[GameSex.IndexOf(sex)];
            if (string.IsNullOrEmpty(effectString.PrefabName)) //fallback
                return Settings[0];
            else
                return effectString;
        }
        else
        {
            return Settings[0];
        }
        return null;
    }

    private void Awake()
    {
        _tryloadEffect();
    }

    private void _tryloadEffect()
    {
        if (EffectGo != null) return;
        if (DelayLoadFrame > 0) return;

        EffectGo = LocalizieRoleSpine?.Invoke(this);
        spine = EffectGo.GetComponent<SkeletonGraphic>();
        canvasGroup = gameObject.GetComponent<CanvasGroup>();
        if (spine != null && canvasGroup != null)
        {
            spine.color = new Color(spine.color.r, spine.color.g, spine.color.b, canvasGroup.alpha);
        }
    }

    private void Update()
    {
        _tryloadEffect();
        if (spine!=null&&canvasGroup!=null)
        {
            spine.color = new Color(spine.color.r, spine.color.g, spine.color.b, canvasGroup.alpha);
        }
        if (DelayLoadFrame > 0)
            DelayLoadFrame--;
    }

    private void OnDestroy()
    {
        if (EffectGo != null)
        {
            ReleaseSpine?.Invoke(EffectGo);
            EffectGo = null;
        }
    }

    [Serializable]
    public class PrefabSetting
    {
        public string PrefabName;
        public Vector3 LocalPosition = Vector3.zero;
        public Vector3 LocalScale = Vector3.one;
    }
}
