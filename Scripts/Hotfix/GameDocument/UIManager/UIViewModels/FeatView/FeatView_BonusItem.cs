using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FeatView_BonusItem : UIControllerBase
    {
        [UIFieldInit("visual")]
        public CanvasGroup visualRoot;
        [UIFieldInit("visual")]
        public RectTransform visualTrans;
        [UIFieldInit("visual")]
        public MaskItem MaskItem;

        private FeatBonus m_dataContext;
        private FeatView m_hostView;
        private FeatView_BonusItemTemplate m_template;

        protected override void OnAwake()
        {
            visualTrans.anchoredPosition = new Vector2(0, -100);

            MaskItem.OnEnterViewPort += MaskItem_OnEnterViewPort;
            MaskItem.OnExitViewPort += MaskItem_OnExitViewPort;

            ILDotween.To(() => visualRoot.alpha, (x) => visualRoot.alpha = x, 1, 0.2f);
            ILDotween.To(() => visualTrans.anchoredPosition, (value) => visualTrans.anchoredPosition = value, Vector2.zero, 0.2f);
        }

        private void MaskItem_OnExitViewPort()
        {
            //m_hostView.templatePool.Release(m_template.gameObject);
            //m_template = null;
        }

        private void MaskItem_OnEnterViewPort()
        {
            //var go = m_hostView.templatePool.Get(m_hostView.BonusItemTemplate.gameObject, visualTrans);
            //var template = m_hostView.AddMissingController<FeatView_BonusItemTemplate>(go);
            //SetTemplate(template);
        }

        public void SetData(FeatBonus data, FeatView hostView)
        {
            m_dataContext = data;
            m_hostView = hostView;

            SetTemplate(m_template);
        }

        void SetTemplate(FeatView_BonusItemTemplate template)
        {
            m_template = template;

            if (m_template == null) return;

            m_template.gameObject.SetActiveEx(true);

            var rectTrans = m_template.gameObject.transform as RectTransform;
            rectTrans.SetParent(visualTrans);
            var temp = rectTrans.anchoredPosition;
            temp.y = 0;
            temp.x = 617;
            rectTrans.anchoredPosition = temp;
            m_template.SetData(m_dataContext);
        }
    }
}
