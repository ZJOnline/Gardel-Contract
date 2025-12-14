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
    public partial class DailyFirstRechargePoint : UIControllerBase, IUIPool<UIPoint>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("DailyFirstRechargePoint")]
        public UnityEngine.UI.Image DailyFirstRechargePoint_Image;
        const string whiteColor = "#f5e5c6";
        const string balckColor = "#962f16";

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        int point;
        public void PoolSetData(UIPoint data)
        {
            point = data.Point;
            if (GameDocument.Instance.DailyFirstRechargeManager.SeverData.RechargeDays >= point)
            {
                DailyFirstRechargePoint_Image.SetSprite(UISpriteLoader.DailyFirstRecharge._mrcz_yuan2);
                Text.text = point.ToString().SetColorByForamt(balckColor);
            }
            else
            {
                DailyFirstRechargePoint_Image.SetSprite(UISpriteLoader.DailyFirstRecharge._mrcz_yuan1);
                Text.text = point.ToString().SetColorByForamt(whiteColor);
            }
        }
    }
}