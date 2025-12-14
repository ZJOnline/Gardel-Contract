/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/13 22:15:23
* 文件名：ContestArenaModuleIcon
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
    /// 擂台赛特权功能icon
    /// </summary>
    public class ContestArenaModuleIcon : UIControllerBase, IUIPool<CrossArenaVipModuleCfg>
    {
        [UIFieldInit("UnlockNumber")]
        public UnityEngine.UI.Text UnlockNumber;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("ContestArenaModuleIcon")]
        public SimpleRaycast ContestArenaModuleIcon_SimpleRaycast;
        [UIFieldInit("ContestArenaModuleIcon")]
        public FloatTipInvoker ContestArenaModuleIcon_FloatTipInvoker;


        [UISerializable]
        bool isSelf;
        CrossArenaVipModuleManager manager;
        CrossArenaVipModuleCfg m_data;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaVipModuleManager;
            ContestArenaModuleIcon_FloatTipInvoker.Parameters = new List<object>() { 0, 0, 0 };
            ContestArenaModuleIcon_FloatTipInvoker.CommonType = (int)CommonTipEnum.CrossArenaVip;
        }

        public void PoolSetData(CrossArenaVipModuleCfg data)
        {
            m_data = data;
            Icon.SetSprite(data.icon);
            UnlockNumber.gameObject.SetActive(isSelf);
            ContestArenaModuleIcon_FloatTipInvoker.Parameters[0] = data.id;
            ContestArenaModuleIcon_FloatTipInvoker.Parameters[1] = data.viplvl;
            if (isSelf)
            {
                int lvl = GameDocument.Instance.ContestArenaManager.LvGrade;
                var module = manager.GeVipModuleById(data.id);
                var moduleList = module.GetModuleList(lvl, !isSelf);
                int sum = moduleList.Count;
                int unlockCount = 0;
                foreach (var item in moduleList)
                {
                    if (item.IsUnLock)
                        unlockCount++;
                }
                UnlockNumber.text = string.Format(ColorStringUtil.numberFormat2, unlockCount, sum);
                ContestArenaModuleIcon_FloatTipInvoker.Parameters[2] = 0;
            }
            else
            {
                ContestArenaModuleIcon_FloatTipInvoker.Parameters[2] = 1;
            }
        }
    }
}