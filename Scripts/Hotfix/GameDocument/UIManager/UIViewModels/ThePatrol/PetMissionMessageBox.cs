using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("PetMissionMessageBox", EnumUIType.Window)]
    public partial class PetMissionMessageBox : UIViewModelBase
    {
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(OnClose);
            OkBtn_ButtonEx.onClick.Add(OnClose);
        }
        public System.Action CloseAction;
        public void OnClose()
        {
            Hide();
            CloseAction?.Invoke();
        }
        protected override void OnClickMask()
        {
            OnClose();
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void ShowTip(string tip, System.Action closeAction)
        {
            CloseAction = closeAction;
            ContentText.text = tip;

        }
    }
}