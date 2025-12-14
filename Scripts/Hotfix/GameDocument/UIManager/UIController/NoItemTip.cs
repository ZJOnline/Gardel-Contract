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
    public partial class NoItemTip : UIControllerBase
    {
        [UIFieldInit("Text")]
        private Text Text;
        protected override void OnAwake()
        {
            base.OnAwake();
        }
        protected override void OnShow()
        {
            base.OnShow();
        }
        public void SetTip(string tip)
        {
            Text.text = tip;
        }
    }
}