using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class MineCraftView_SurpriseItem : UIControllerBase
    {
        [UIFieldInit("Mine_SurpriseItem")]
        public Button ClickButton;
        [UIFieldInit("lifeRemain")]
        public Text timeRemain;
        [UIFieldInit("lifeFont")]
        public Image lifeFont;
        [UIFieldInit("EffectNode")]
        public Transform EffectNode;
        private GPCommon.Timer updateTimer;
        private Func<int, Transform> m_getPosition;
        private UIEffectObject m_runtimeObj;

        public MineSurprise DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickThis);
        }

        protected override void OnShow()
        {
            updateTimer = GPCommon.Timer.EndlessRepeat(1, UpdateTimeUI);
        }

        protected override void OnHide()
        {
            updateTimer?.TryKill();
            updateTimer = null;
        }

        private async void OnClickThis()
        {
            ClickButton.interactable = false;
            await DataContext.BeginPeek();
        }

        public void SetData(MineSurprise dataContext, Func<int, Transform> getPosition)
        {
            m_getPosition = getPosition;
            if (DataContext != null)
            {
                DataContext.OnDataChanged -= UpdateUI;
            }
            DataContext = dataContext;
            if (DataContext != null)
            {
                DataContext.OnDataChanged += UpdateUI;
            }

            UpdateUI();
        }

        protected override void OnDispose()
        {
            if (DataContext != null)
            {
                DataContext.OnDataChanged -= UpdateUI;
            }
        }

        private void UpdateUI()
        {
            if (DataContext == null) return;

            ClickButton.interactable = true;
            if (m_runtimeObj != null)
            {
                ReleaseUIEffect(m_runtimeObj);
                m_runtimeObj = null;
            }
            m_runtimeObj = CreateUIEffect(DataContext.MapPrefab, EffectNode);

            UpdatePosition();
            UpdateTimeUI();
        }

        private void UpdatePosition()
        {
            if (DataContext == null) return;

            var parent = m_getPosition(DataContext.Position);
            if (parent != null)
                gameObject.transform.SetParent(parent, false);
        }

        private void UpdateTimeUI()
        {
            if (DataContext == null) return;

            if (timeRemain == null) return;

            var remainTs = DataContext.LifeEndTime - CommonTools.ServerTime;
            timeRemain.text = remainTs.ToStr(ShowTimeType.AutoHourMinuteSecond);
            lifeFont.fillAmount = (float)(remainTs.TotalSeconds / DataContext.LifeTimeMax.TotalSeconds);
        }
    }
}
