/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 16:52:15
* 文件名：CA_DetailContent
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
    public class CA_DetailContent : UIControllerBase
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationImage Name;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;


        CrossArenaHonorManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetData(CrossArenaHonorBigTypeCfg cfg)
        {
            Name.SetSprite(cfg.nameimage);
            Desc.text = GameDocument.Instance.StrLib[cfg.desc];
            Icon.SetSprite(cfg.bg);
            LoopListScrollView_LoopListView.UpdateList<Proto.CrossArenaHonor, CA_DetailContent_MissionItem>(this, manager.GetListByBigType(cfg.bigtype));
            LoopListScrollView_LoopListView.MovePanelToItemIndex(0, 0);
        }

    }
}