using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class BlessLvlItem : UIControllerBase
    {
        //[UIFieldInit("BlessLvl")]
        //public GameClass.UI.LocalizationTextEx BlessLvl;
        [UIFieldInit("Icon")]
        public CImage Icon;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetLvl(int lvl)
        {
            var cfg = GameDocument.Instance.RuneManager.GetPetRuneBlessCfg(lvl);
            if (cfg != null)
            {
                //BlessLvl.text = GameDocument.Instance.StrLib[cfg.tag];
                Icon.SetSprite(cfg.icon);
            }
        }
    }
}