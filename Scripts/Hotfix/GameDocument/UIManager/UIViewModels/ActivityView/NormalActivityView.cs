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
    [UIViewModel("NormalActivityView", EnumUIType.Page)]
    public partial class NormalActivityView : UIViewModelBase, IRevertableUI
    {
        public void RevertUI()
        {
            ActivityViewControl.RevertUI();
        }
        protected override void OnClickMask()
        {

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