using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_BuffItem : UIControllerBase
    {
        [UIFieldInit("BuffLayerCount")]
        public Text UI_BuffCount;
        [UIFieldInit("buffIcon_Bottom")]
        public Image UI_BuffIcon_Bottom;
        [UIFieldInit("buffIcon_Top")]
        public Image UI_BuffIcon_Top;
        [UIFieldInit("buffIcon_arrow")]
        public Image UI_BuffIcon_Arrow;
        [UIFieldInit("FloatInvoker")]
        public FloatTipInvoker tipInvoker;

        public void SetBuff(int buffId, int buffCount)
        {
            UI_BuffCount.text = buffCount == 1 ? string.Empty : buffCount.ToString();
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.BuffDisplayCfg>()["id"][buffId];
            if (cfg == null || !cfg.isshowinfight)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
                UI_BuffIcon_Bottom.SetSprite(cfg.iconbottom);
                UI_BuffIcon_Top.SetSprite(cfg.icontop);
                UI_BuffIcon_Arrow.SetSprite(cfg.number == 0 ? UISpriteLoader.UIBase._mjts_icon_shangsheng : UISpriteLoader.UIBase._mjts_icon_xiajiang);

                tipInvoker.ContentStrID = cfg.desc;
            }
        }
    }
}

