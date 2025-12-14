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
    public partial class ResonanceLvlItem : UIControllerBase, IUIPool<ResonanceLvlData>
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(ResonanceLvlData data)
        {
            Icon.SetPetQualitIcon(data.Rarity);
            Name.text = CommonTools.GetPetQualitName(data.Rarity);
            Number.text = data.IsCurrentLvl ? data.Tip.SetColor(Color.green) : data.Tip;
        }
    }
}