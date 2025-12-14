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
    public partial class PetTagItem : UIControllerBase,IUIPool<int>
    {
        [UIFieldInit("text")]
        Text text;
        [UIFieldInit("icon")]
        Image icon;
        [UIFieldInit("icon")]
        FloatTipInvoker tipInvoker;

        public void PoolSetData(int data)
        {
            SetTag(data);
        }

        public void SetTag(int tag)
        {
            icon.SetPetTag(tag);
            text.text = CommonTools.GetPetTagString(tag);
            tipInvoker.InovkePetTagTipCfg(tag);
        }

    }
}