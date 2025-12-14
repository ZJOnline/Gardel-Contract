using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class CommTab : UIControllerBase
    {
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle_Toggle;
        [UIFieldInit("Label")]
        public UnityEngine.UI.Text Label;
        [UIFieldInit("SelectObj")]
        public UnityEngine.GameObject SelectObj;
        [UIFieldInit("BackObj")]
        public UnityEngine.GameObject BackObj;

        [UISerializable]
        private bool HideBack = false;

        private Action<CommTab> action;
        public bool IsOn { get { return Toggle_Toggle.isOn; } }
        public int CurIn { get; private set; }
        private string LabelStr;
        private string Color_Normal;
        private string Color_Select;

        protected override void OnAwake()
        {
            Toggle_Toggle.isOn = false;
        }

        protected override void OnShow()
        {
            Toggle_Toggle.isOn = false;
            action = null;
            Toggle_Toggle.onValueChanged.AddListener(OnValueChange);
        }

        protected override void OnHide()
        {
            Toggle_Toggle.onValueChanged.RemoveListener(OnValueChange);
            Toggle_Toggle.isOn = false;
            action = null;
        }

        public void SetChangeCall(Action<CommTab> _action, int _in = -1, bool ison = false)
        {
            action = _action;
            CurIn = _in;
            if(ison && Toggle_Toggle.isOn == ison)
            {
                OnValueChange(ison);
            }
            else
            {
                Toggle_Toggle.isOn = ison;
            }
        }

        public void SetLabel(string str, string color_normal = "#FFFFFF", string color_select = "#FFFFFF")
        {
            LabelStr = str;
            Color_Normal = color_normal;
            Color_Select = color_select;
            ChangeLabelColor();
        }

        private void OnValueChange(bool ison)
        {
            ChangeLabelColor();
            if (ison)
            {
                if (HideBack)
                {
                    BackObj?.SetActive(false);
                }
                SelectObj?.SetActive(true);
            }
            else
            {
                BackObj?.SetActive(true);
                SelectObj?.SetActive(false);
            }
            action?.Invoke(this);
        }

        private void ChangeLabelColor()
        {
            if(Label != null)
            {
                Label.text = LabelStr.SetColorByForamt(IsOn ? Color_Select : Color_Normal);
            }
        }
    }
}
