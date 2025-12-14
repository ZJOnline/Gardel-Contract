using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistForestEntry_FloorBar : UIControllerBase
    {
        [UIFieldInit("FloorTxt")]
        public Text FloorTxt;

        public void SetMistLevel(int level)
        {
            var levelStr = GetLevelIndexStr(level);
            GetLevelRange(level, out string lLv, out string rLv);
            FloorTxt.text = string.Format(GameDocument.Instance.StrLib[3664], levelStr, lLv, rLv);
        }

        public static string GetLevelIndexStr(int level)
        {
            return string.Format(GameDocument.Instance.StrLib[3655], level);
        }

        public static void GetLevelRange(int level, out string lLv, out string rLv)
        {
            lLv = string.Empty;
            rLv = string.Empty;
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>()["mistlevel"][level];
            if (config != null)
            {
                lLv = CommonTools.GetLvlString(config.entrancelevelsection[0]);
                rLv = CommonTools.GetLvlString(config.entrancelevelsection[1] - 1);
            }
        }
    }
}
