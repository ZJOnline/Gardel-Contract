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
using ExcelModelBase;

namespace ETHotfix
{
    public static class TipUtil
    {
        public const string petTag = "pattag";
        public const string petType = "pettype";

        public static TipConfig GetTip(string tipId)
        {
            TipConfig tip = GameDocument.Instance.ExcelLoader.GetExcelData<TipConfig>()["id"][tipId];
            return tip;
        }
        public static void InvokeByTipCfg(this FloatTipInvoker tipInvoker, string tipId)
        {
            TipConfig tip = GetTip(tipId);
            if (tip != null)
            {
                tipInvoker.ContentStrID = tip.tip;
                tipInvoker.TitleStrID = tip.title;
            }
        }
        public static void InovkePetTagTipCfg(this FloatTipInvoker tipInvoker, int id)
        {
            tipInvoker.InvokeByTipCfg(petTag + id);
        }
        public static void InovkePetTypeTipCfg(this FloatTipInvoker tipInvoker, int id)
        {
            tipInvoker.InvokeByTipCfg(petType + id);
        }
    }
}