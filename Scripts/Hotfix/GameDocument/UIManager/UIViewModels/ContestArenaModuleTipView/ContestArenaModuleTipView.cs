/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/14 14:16:19
* 文件名：ContestArenaModuleTipView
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
using System.Text;

namespace ETHotfix
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    [UIViewModel("ContestArenaModuleTipView", EnumUIType.Window)]
    public partial class ContestArenaModuleTipView : UIViewModelBase
    {
        StringBuilder stringBuilder = new StringBuilder();
        int maxLength = 9000;
        public override bool Topmonst => true;
        protected override async ETTask OnWillHide() { } 
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="screenPos"></param>
        /// <param name="aligment"></param>
        /// <param name="offset"></param>
        /// <param name="id"></param>
        /// <param name="lvl"></param>
        /// <param name="showMode">0表示所有，1表示只显示当前等级</param>
        public static void PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id, int lvl, int showMode)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<ContestArenaModuleTipView>().PopTip(screenPos, pivot, offset, id, lvl, showMode);
        }

        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, int tipId, int lvl, int showMode)
        {

            var module = GameDocument.Instance.CrossArenaVipModuleManager.GeVipModuleById(tipId);
            var list = module.GetModuleList(lvl, showMode == 1);
            stringBuilder.Clear();
            foreach (var item in list)
            {
                stringBuilder.Append(GameDocument.Instance.StrLib[item.Cfg.desc]);
            }
            int length = Text.CalculateLengthOfText(stringBuilder.ToString());
            node_VerticalLayoutGroup.gameObject.SetActive(length < maxLength);
            scrollNode_ScrollRect.gameObject.SetActive(length >= maxLength);
            var contentRect = node_VerticalLayoutGroup.gameObject.transform as RectTransform;
            if (length >= maxLength)
            {
                contentRect = scrollNode_ScrollRect.transform as RectTransform;
                scrollLayout_UIControlPool.UpdateList<CrossArenaVipModule.CAVipModule, VipModuleTipItem>(list);
            }
            else
            {
                layout_UIControlPool.UpdateList<CrossArenaVipModule.CAVipModule, VipModuleTipItem>(list);
            }

            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
        }
    }
}