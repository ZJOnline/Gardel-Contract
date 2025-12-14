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
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("WelfareActivityView", EnumUIType.Page)]
    public partial class WelfareActivityView : UIViewModelBase, IRevertableUI
    {

        protected override void OnClickMask()
        {

        }
        public void RevertUI()
        {
            ActivityViewControl.RevertUI();
        }
        protected override void OnAwake()
        {
            ActivityViewControl.HideAction += Hide;
        }
        protected override void OnWillShow()
        {
        }
    }
}