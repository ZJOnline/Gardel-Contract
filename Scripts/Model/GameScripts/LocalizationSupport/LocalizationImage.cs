using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameClass.UI
{
    [AddComponentMenu("UI/LocalImage")]
    public class LocalizationImage : CImage
    {
        public static Action<LocalizationImage> LocaliziedSprite;

        public bool NeedLocaliztion = true;
        public bool NeedSetNativeSize = false;

        public bool NeedReplaceSex = false;
        protected override void Start()
        {
            if (Application.isPlaying)
            {
                if (NeedLocaliztion)
                {
                    LocaliziedSprite?.Invoke(this);
                }
                if (NeedSetNativeSize)
                {
                    SetNativeSize();
                }

            }
            base.Start();
        }
    }
}
