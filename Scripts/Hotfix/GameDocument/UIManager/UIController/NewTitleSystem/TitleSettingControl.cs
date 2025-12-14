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
    /// 称号设置
    /// </summary>
    public partial class TitleSettingControl : UIControllerBase
    {
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;
        [UIFieldInit("Btn_Property")]
        public CImage Btn_Property_Image;
        [UIFieldInit("Btn_Property")]
        public ButtonEx Btn_Property_ButtonEx;

        TitleManager manager;
        List<int> titleIds = new List<int>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.TitleManager;
            foreach (var it in manager.TitleConfigList)
            {
                titleIds.Add(it.id);
            }
            Btn_Property_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TitlePropertyIntroView>();
            });
        }
        protected override void OnShow()
        {
            titleIds = titleIds.OrderByDescending((s) =>
             {
                 var titleInfo = manager.GetNewTitleInfo(s);
                 bool isLock = manager.IsTitleLock(s);
                 int unLockWeight = 0;//解锁权重
                 if (!isLock)
                 {
                     unLockWeight = 300000;//
                 }
                 int equipWeight = s == manager.CurEquipId ? 500000 : 0;//装备权重
                 return unLockWeight + equipWeight - s;
             }).ToList();
            LoopListScrollView_LoopListView.UpdateList<int, TitleChangeItem>(this, titleIds);
            LoopListScrollView_LoopListView.MovePanelToItemIndex(0,0);
        }
        protected override void OnHide()
        {
        }
    }
}