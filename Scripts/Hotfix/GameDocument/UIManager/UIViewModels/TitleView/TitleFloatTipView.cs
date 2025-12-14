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
    [UIViewModel("TitleFloatTipView", EnumUIType.Window)]
    public partial class TitleFloatTipView : UIViewModelBase
    {
        TitleManager manager;
        public override bool Topmonst => true;
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.TitleManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public static void PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int id)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            GameDocument.Instance.UIManager.ShowUI<TitleFloatTipView>().PopTip(screenPos, pivot, offset, id);
        }
        private void SetData(int id)
        {
            var cfg = manager.GetTitleCfg(id);
            NewTitleMark_NewTitleMark.SetInfo(id);
            TitleName.text = GameDocument.Instance.StrLib[cfg.name];
            propertys_UIControlPool.UpdateList<List<int>, PropertyItem>(cfg.addproperty);
            content.text = GameDocument.Instance.StrLib[cfg.tip];
        }

        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, int tipId)
        {
            var contentRect = node_VerticalLayoutGroup.gameObject.transform as RectTransform;
            SetData(tipId);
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