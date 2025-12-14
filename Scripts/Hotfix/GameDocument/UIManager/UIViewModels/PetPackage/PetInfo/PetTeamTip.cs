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
    public partial class PetTeamTip : UIControllerBase, IUIPool<string>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(string tip)
        {
            Text.text = tip;
        }
    }
}