/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/14 14:24:54
* 文件名：VipModuleTipItem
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
    /// 【本类功能简述】
    /// </summary>
    public class VipModuleTipItem : UIControllerBase, IUIPool<CrossArenaVipModule.CAVipModule>
    {
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;
        [UIFieldInit("unlock")]
        public CImage unlock_Image;
        [UIFieldInit("unlock")]
        public UnityEngine.UI.LayoutElement unlock_LayoutElement;
        [UIFieldInit("lock")]
        public CImage lock_Image;
        [UIFieldInit("lock")]
        public UnityEngine.UI.LayoutElement lock_LayoutElement;
        Color unlockColor = new Color(1, 0.7568f, 0.4980f);
        Color lockColor = new Color(0.6156f, 0.5647f, 0.5372f);
       const string str = "  ";
        public void PoolSetData(CrossArenaVipModule.CAVipModule data)
        {

            if (data.IsShowLockState)
            {
                if (!data.IsUnLock)
                {
                    Text.color = lockColor;
                    Text.text = GameDocument.Instance.StrLib[data.Cfg.desc] + str + string.Format(ColorStringUtil.Kuohao, string.Format(GameDocument.Instance.StrLib[920], data.Cfg.viplvl));
                }
                else
                {
                    Text.text = GameDocument.Instance.StrLib[data.Cfg.desc];
                    Text.color = unlockColor;
                }
                unlock_LayoutElement.gameObject.SetActive(data.IsUnLock);
                lock_LayoutElement.gameObject.SetActive(!data.IsUnLock);
            }
            else
            {
                unlock_LayoutElement.gameObject.SetActive(true);
                lock_LayoutElement.gameObject.SetActive(false);
                Text.text = GameDocument.Instance.StrLib[data.Cfg.desc];
                Text.color = unlockColor;
            }
        }
    }
}