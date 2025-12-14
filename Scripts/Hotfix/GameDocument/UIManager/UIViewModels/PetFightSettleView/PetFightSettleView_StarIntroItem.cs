using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class PetFightSettleView_StarIntroItem : UIControllerBase
    {
        public static readonly Color ColorArried = "#4EFF00".ToColor();
        public static readonly Color ColorNotArried = "#808080".ToColor();

        [UIFieldInit("introTxt")]
        public Text IntroTxt;
        [UIFieldInit("Icon")]
        public Image StarIcon;

        public void SetData(int starConfId, bool isArrived, bool changeStateColor = false)
        {
            StarIcon?.SetSprite(isArrived ? UISpriteLoader.PetFightSettleView._yz_shengli_xingxing1 : UISpriteLoader.PetFightSettleView._yz_shengli_xingxing2);
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.FightMakeStarType>()["id"][starConfId];
            if (conf.param != 0)
                IntroTxt.text = string.Format(GameDocument.Instance.StrLib[conf.desc], conf.param);
            else
                IntroTxt.text = GameDocument.Instance.StrLib[conf.desc];

            if (changeStateColor)
            {
                IntroTxt.text += isArrived ? " (1/1)" : " (0/1)";//硬编码，以后界面完善了再改
                IntroTxt.color = isArrived ? ColorArried : ColorNotArried;
            }

            if (!isArrived)
                gameObject.transform.SetAsLastSibling();
        }
    }
}
