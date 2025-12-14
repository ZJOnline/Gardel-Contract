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
    public static class ActivityUtils
    {
        /// <summary>
        /// 获得活动结束倒计时
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public static string GetACTEndCountDown(this TimeSpan timeSpan)
        {
            if (timeSpan.TotalMilliseconds <= 0)
            {
                return GameDocument.Instance.StrLib[1019];//该活动以结束
            }
            return timeSpan.ToStr(ShowTimeType.NotShowSeceond);

        }
    }
}