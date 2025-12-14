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
    [UIViewModel("ArenaScoreChangeView", EnumUIType.Window)]
    public partial class ArenaScoreChangeView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        public void SetInfo(bool isSuccess, int oldScore, int newScore)
        {
            success.SetActive(isSuccess);
            fail.gameObject.SetActive(!isSuccess);
            this.oldScore.text = oldScore.ToKMString();
            this.newScore.text = newScore.ToKMString().ColoredByUse(oldScore > newScore ? ByUseColor.Insufficient : ByUseColor.Sufficient);
        }
    }
}