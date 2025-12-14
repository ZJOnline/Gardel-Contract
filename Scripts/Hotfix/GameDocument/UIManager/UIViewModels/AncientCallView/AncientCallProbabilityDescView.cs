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
    [UIViewModel("AncientCallProbabilityDescView", EnumUIType.Window)]
    public partial class AncientCallProbabilityDescView : UIViewModelBase
    {
        protected override void OnAwake()
        {
           
        }
        protected override void OnShow()
        {
            var list = GameDocument.Instance.AncientCallManager.AltarConfigs["id"][1].probabilitydesc;
            friend_UIControlPool.UpdateList<List<int>, DrawProbabilityItem>(list);
        }
    }
}