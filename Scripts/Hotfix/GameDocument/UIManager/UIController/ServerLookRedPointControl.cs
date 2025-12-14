/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/15 14:46:39
* 文件名：ServerLookRedPointControl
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
    /// <summary>
    /// 适用于查看后消失的红点
    /// </summary>
    public class ServerLookRedPointControl : UIControllerBase
    {
        [UISerializable]
        RedPointId redPointId;
        protected override void OnShow()
        {
            if (redPointId > 0)
            {
                EventManager.Dispatch(HotfixEventId.ReadServerRedPoint,redPointId);
                Debug.LogError("ServerLookRedPointControl show");
            }
        }
    }
}