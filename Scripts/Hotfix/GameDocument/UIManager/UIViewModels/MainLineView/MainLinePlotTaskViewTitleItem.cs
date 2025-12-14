using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MainLinePlotTaskViewTitleItem : UIControllerBase, ILoopListResizableItem<int>
    {
        [UIFieldInit("Item_normal")]
        public CImage Item_normal;
        [UIFieldInit("Item_Disable")]
        public CImage Item_Disable;
        [UIFieldInit("Item_Select")]
        public CImage Item_Select;
        [UIFieldInit("Title1")]
        public GameClass.UI.LocalizationText Title1;
        [UIFieldInit("Title2")]
        public GameClass.UI.LocalizationText Title2;
        [UIFieldInit("Title3")]
        public GameClass.UI.LocalizationText Title3;
        [UIFieldInit("ItemBtn")]
        public ButtonEx ItemBtn_ButtonEx;
        [UIFieldInit("ItemBtn")]
        public SimpleRaycast ItemBtn_SimpleRaycast;
        [UIFieldInit("ChildrenContent")]
        public UIControlPool childrenPool;
        [UIFieldInit("ItemBtn")]
        public RectTransform rectTransform;
        [UIFieldInit("ChildrenContent")]
        public RectTransform childrenRectTransform;

        public int ChapterId;

        public Action<MainLinePlotTaskViewTitleItem> action;

        public event Action OnSizeChanged;

        private Vector2 selfSizeDelta;

        private MainLineManager manager;

        public void SetData(int data)
        {
            ChapterId = data;
            var config = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(ChapterId);
            Title3.text = Title2.text = Title1.text = config != null ? GameDocument.Instance.StrLib[config.title] : string.Empty;
            var Keyconfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId);
            Item_normal.gameObject.SetActive(ChapterId <= Keyconfig.mainlinemissionid);
            Item_Disable.gameObject.SetActive(ChapterId > Keyconfig.mainlinemissionid);
            Item_Select.gameObject.SetActive(false);
        }
        protected override void OnAwake()
        {
            ItemBtn_ButtonEx.onClick.Add(() =>
            {
                var Keyconfig = GameDocument.Instance.MainLineManager.GetKeyNodeConfigById(GameDocument.Instance.MainLineManager.CurKeyNodeId);

                if (ChapterId > Keyconfig.mainlinemissionid)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3003]);
                }
                else
                {
                    action?.Invoke(this);
                }
            });

            selfSizeDelta = rectTransform.sizeDelta;
            manager = GameDocument.Instance.MainLineManager;
        }

        public void Select(int iChapterId)
        {
            var shouldSelect = iChapterId == ChapterId;
            Item_Select.gameObject.SetActive(shouldSelect);
            if (shouldSelect)
            {
                action?.Invoke(this);
                SetChildrenItem();
            }
            else
            {
                ResetChildrenItem();
            }
            OnSizeChanged?.Invoke();
        }
        /// <summary>
        /// 设置子任务节点
        /// </summary>
        private void SetChildrenItem()
        {
            //if (ChapterId < GameDocument.Instance.MainLineManager.CurChapterId) return;
            if (ChapterId < manager.GetKeyNodeConfigById(manager.CurKeyNodeId).mainlinemissionid) return;//已通关的章节不展开
            childrenPool.gameObject.SetActive(true);
            List<int> curChapterKeyNodes = GameDocument.Instance.MainLineManager.GetKeyNodeListByChapterId(ChapterId);//获取该章节下的所有keynode
            childrenPool.UpdateList<int, MainLinePlotTaskViewTitleChildItem>(curChapterKeyNodes);
            LayoutRebuilder.ForceRebuildLayoutImmediate(childrenRectTransform);
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, selfSizeDelta.y + childrenRectTransform.sizeDelta.y);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        private void ResetChildrenItem()
        {
            childrenPool.gameObject.SetActive(false);
            rectTransform.sizeDelta = selfSizeDelta;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }
    }
}
