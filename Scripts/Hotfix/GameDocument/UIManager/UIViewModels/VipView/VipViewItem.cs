using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class VipViewItem : UIControllerBase,ILoopListItem<int>
    {
        [UIFieldInit("Text")]
        public Text text;

        public void SetData(int data)
        {
            text.text = GameDocument.Instance.StrLib[data];
        }

        public void SetStr(string tip)
        {
            text.text = tip;
        }
    }
}

