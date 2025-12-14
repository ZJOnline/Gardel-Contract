using ETModel;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameClass.UI
{
    [AddComponentMenu("UI/LocalTextEx")]
    public class LocalizationTextEx : TextEx
    {
        public static Func<int, string> GetLocalizedString => LocalizationText.GetLocalizedString;
        public static Func<int, string> GetLocalizedStringRandom=> LocalizationText.GetLocalizedStringRandom;

        public int StrKey_ConfUsed;

        public int StrKey;
        public int RandomGroupId;

        protected override void Awake()
        {
            if (StrKey != 0 && GetLocalizedString != null)
                text = GetLocalizedString(StrKey);

            base.Awake();
        }

        public override string text
        {
            get => base.text;
            set
            {
                base.text = value;
                if (Application.isPlaying)
                {
                    StrKey_ConfUsed = StrKey;
                    StrKey = 0;
                }
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            RefreshRandomTip();
        }

        public void RefreshRandomTip()
        {
            if (RandomGroupId != 0 && GetLocalizedStringRandom != null)
                text = GetLocalizedStringRandom(RandomGroupId);
        }
    }
}

