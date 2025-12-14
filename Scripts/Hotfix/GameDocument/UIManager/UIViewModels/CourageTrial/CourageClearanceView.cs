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
    /// <summary>
    /// 通关奖励
    /// </summary>
    [UIViewModel("CourageClearanceView", EnumUIType.Window)]
    public partial class CourageClearanceView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }
        protected override void OnClickMask()
        {
            Hide();
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CourageTrialManager.IsShowBraveComplete = false;
        }
    }
}