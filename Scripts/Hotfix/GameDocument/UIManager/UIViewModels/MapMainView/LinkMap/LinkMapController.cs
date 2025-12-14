/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 11:12:46
* 文件名：LinkMapController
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
    /// 链接图鉴
    /// </summary>
    public class LinkMapController : UIControllerBase
    {
        [UIFieldInit("allIconScrollView")]
        public UnityEngine.UI.ScrollRect allIconScrollView_ScrollRect;
        [UIFieldInit("allIconScrollView")]
        public SuperScrollView.LoopListView allIconScrollView_LoopListView;
        [UIFieldInit("content")]
        public CImage content;
        [UIFieldInit("number")]
        public UnityEngine.UI.Text number;
        PetMapManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetMapManager;
        }
        protected override void OnShow()
        {
            SetView();
            manager.UpdatePetCollectAction += Manager_UpdatePetCollectAction;
        }
        protected override void OnHide()
        {
            manager.UpdatePetCollectAction -= Manager_UpdatePetCollectAction;
        }

        private void Manager_UpdatePetCollectAction()
        {
            SetView();
        }
        void SetView()
        {
            if (manager.LinkExps.Count > 0)
            {
                GameDocument.Instance.UIManager.ShowUI<MapExpGetView>().SetView(CollectionType.CtLink);
            }
            number.text = string.Format(ColorStringUtil.numberFormat1, manager.UnlockLinks.Count, manager.LinkCfgList.Count);
            allIconScrollView_LoopListView.UpdateList<LinkConfig, LinkMapItem>(this,manager.LinkCfgList);
        }

    }
}