using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class MistRuleUI_InfoPanel : UIControllerBase
    {
        [UIFieldInit("Item")]
        public MistRuleUI_InfoPanelItem ItemTemplate;
        [UIFieldInit("layout")]
        public RectTransform ItemLayout;
        [UIFieldInit("vp")]
        public RectTransform vp;

        private List<MistRuleUI_InfoPanelItem> m_runtimeItemList = new List<MistRuleUI_InfoPanelItem>();

        protected override void OnAwake()
        {
            ItemTemplate.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistInfoTextAdd, OnInfoTextAdd);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistInfoTextAdd, OnInfoTextAdd);
        }

        private void OnInfoTextAdd(object text_obj)
        {
            if (text_obj is string text)
                AddText(text);
        }

        public void AddText(string text)
        {
            var itemGo = GameObject.Instantiate(ItemTemplate.gameObject, ItemLayout);
            itemGo.SetActive(true);
            var panelItem = AddMissingController<MistRuleUI_InfoPanelItem>(itemGo);
            panelItem.SetText(text, () =>
            {
                m_runtimeItemList.Remove(panelItem);
                panelItem.Dispose();
                Canvas.ForceUpdateCanvases();
                UpdateLayout();
            });

            Canvas.ForceUpdateCanvases();
            UpdateLayout();
            m_runtimeItemList.Add(panelItem);
        }

        private void UpdateLayout()
        {
            if (ItemLayout != null)
            {
                var yOffset = Mathf.Clamp(ItemLayout.rect.height - vp.rect.height, 0, float.MaxValue);
                ItemLayout.anchoredPosition = new Vector2(0, yOffset);
            }
        }
    }
}
