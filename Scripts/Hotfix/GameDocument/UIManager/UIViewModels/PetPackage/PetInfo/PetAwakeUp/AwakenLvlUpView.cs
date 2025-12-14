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
    [UIViewModel("AwakenLvlUpView", EnumUIType.Window)]
    public partial class AwakenLvlUpView : UIViewModelBase
    {
        float showTime = 2f;
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public async void SetData(int lvl)
        {
            Text_Text.text = string.Format(GameDocument.Instance.StrLib[1757], lvl);
            await showTime;
            Hide();
        }
    }
}