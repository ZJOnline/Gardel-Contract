/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/16 17:02:55
* 文件名：ContestArenaHonorLvlUpView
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
    [UIViewModel("ContestArenaHonorLvlUpView", EnumUIType.Window)]
    public partial class ContestArenaHonorLvlUpView : UIViewModelBase
    {
        CrossArenaVipModuleManager manager;
        const string lvlStr = "leitai_hdtq_zt_{0}";
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaVipModuleManager;
        }
        protected override void OnShow()
        {
            SetData();
        }
        void SetData()
        {
            var currentLvl = manager.PlayerPrefVipLvl;
            var nextLvl = GameDocument.Instance.ContestArenaManager.LvGrade;
            manager.SavePrefVipLvl(nextLvl);
            var currentCfg = manager.GetCrossArenaLvCfg(currentLvl);
            if (currentCfg == null)
            {
                Debug.LogError($"not find {currentLvl} in CrossArenaLvCfg");
                Hide();
                return;
            }
            var nextCfg = manager.GetCrossArenaLvCfg(nextLvl);
            if (nextCfg == null)
            {
                Debug.LogError($"not find {nextLvl} in CrossArenaLvCfg");
                Hide();
                return;
            }
            currentIcon.SetSprite(currentCfg.icon);
            nextIcon.SetSprite(nextCfg.icon);
            currentLvlImg_Text.text = GameDocument.Instance.StrLib[currentCfg.name];
            nextLvlImg_Text.text = GameDocument.Instance.StrLib[nextCfg.name];
            List<CrossArenaVipModuleCfg> dataList = new List<CrossArenaVipModuleCfg>();
            for (int i = currentLvl + 1; i <= nextLvl; i++)
            {
                var list = GameDocument.Instance.CrossArenaVipModuleManager.GetUnlockModulesById(i);
                if (list != null)
                    dataList.AddRange(list);
            }

            Content_UIControlPool.UpdateList<CrossArenaVipModuleCfg, ContestArenaHonorLvlUpItem>(dataList);
        }
    }
}