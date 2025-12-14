using ETHotfix;
using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarItemTip_MergeStuffItemCombo : UIControllerBase
    {
        [UIFieldInit("Left")]
        public TheWarItemTip_MergeStuffItem LeftItem;
        [UIFieldInit("Right")]
        public TheWarItemTip_MergeStuffItem RightItem;

        public void SetData(ETModel.TheWarItem.MergeStuffForUI left, ETModel.TheWarItem.MergeStuffForUI right)
        {
            LeftItem.SetData(left); LeftItem.SetLackCountOnly();
            RightItem.SetData(right);
        }
    }
}
