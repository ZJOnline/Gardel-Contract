/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 14:36:45
* 文件名：CrossArenaHonorView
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
    /// 擂台赛成就
    /// </summary>
    [UIViewModel("CrossArenaHonorView", EnumUIType.Window)]
    public partial class CrossArenaHonorView : UIViewModelBase
    {
        CrossArenaHonorManager manager;
        List<string> toggleNames = new List<string>();
        Dictionary<CrossArenaHonorGroupCfg, UIControllerBase> groupControlDic = new Dictionary<CrossArenaHonorGroupCfg, UIControllerBase>();
        CrossArenaHonorGroupCfg currentCfg;
        int defaultIndex = 0;
        List<CommonToggleWithRedPoint> toggleList = new List<CommonToggleWithRedPoint>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            manager = GameDocument.Instance.CrossArenaHonorManager;
            InitToggle();
        }


        private void InitToggle()
        {
            toggleNames.Clear();
            foreach (CrossArenaHonorGroupCfg cfg in manager.CrossArenaHonorGroupCfgList)
            {
                toggleNames.Add(GameDocument.Instance.StrLib[cfg.name]);
            }
            int index = 0;
            toggleList.Clear();
            toggles_UIControlPool.UpdateList<string, CommonToggleWithRedPoint>(toggleNames, (s) =>
            {
                var cfg = manager.CrossArenaHonorGroupCfgList[index];
                s.SetRedPointName(cfg.redpointname, toggles_ToggleGroup, index, OnToggle);
                index++;
                toggleList.Add(s);
            });
        }

        private void SetSelected(int index)
        {
            var cfg = manager.CrossArenaHonorGroupCfgList[index];
            if (currentCfg != null && cfg != currentCfg)
            {
                if (groupControlDic.ContainsKey(currentCfg))
                {
                    groupControlDic[currentCfg].Hide();
                }
            }
            currentCfg = cfg;
            if (!groupControlDic.ContainsKey(currentCfg))
            {
                var control = CreateChildController(currentCfg.prefab, ContentRoot.transform);
                groupControlDic.Add(currentCfg, control);
            }
            else
            {
                groupControlDic[currentCfg].Show();
            }
        }

        void OnToggle(object p, bool selected)
        {
            if (selected)
            {
                int index = (int)p;
                SetSelected(index);
            }
        }
        protected override void OnShow()
        {
            manager.GetHonorList += Manager_GetHonorList;
            manager.ReqCS_CrossArenaHonor();
        }

        private void Manager_GetHonorList()
        {
            SetSelected(defaultIndex);
            toggleList[defaultIndex].ChoesIt();
        }

        protected override void OnHide()
        {
            manager.GetHonorList -= Manager_GetHonorList;
        }
    }
}