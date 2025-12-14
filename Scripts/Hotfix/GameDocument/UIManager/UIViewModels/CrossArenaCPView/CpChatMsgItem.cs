/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/1 16:31:12
* 文件名：CpChatMsgItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
    public class CpChatMsgData
    {
        public string Content;
        public string PlayerIdx;
        public string PlayerName;
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class CpChatMsgItem : UIControllerBase, IUIPool<CpChatMsgData>
    {
        [UIFieldInit("Text")]
        public GameClass.UI.LinkImageText Text;
        const string headForamt = "【{0}】";
        const string foramt = "{0}\u00A0{1}";//空格
        const string noramlColor = "#ffc17f";
        public void PoolSetData(CpChatMsgData data)
        {
            string headStr = string.Format(headForamt, data.PlayerName);
            string str = string.Empty;
            if (data.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId)
            {
                headStr = headStr.SetColorByForamt(ColorStringUtil.greenFromat);
            }
            else { 

            }
            str = string.Format(foramt, headStr, data.Content);
            Text.text = str;
        }
    }
}