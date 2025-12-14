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
    public partial class PopupMissionShowControl : UIControllerBase
    {
        [UIFieldInit("PopupMissionBtn")]
        public CImage PopupMissionBtn_Image;
        [UIFieldInit("PopupMissionBtn")]
        public ButtonEx PopupMissionBtn_ButtonEx;
        [UIFieldInit("Time")]
        public GameClass.UI.LocalizationText Time_LocalizationText;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Outline Time_Outline;
        [UIFieldInit("Time")]
        public UnityEngine.UI.ContentSizeFitter Time_ContentSizeFitter;
        [UIFieldInit("Time")]
        public ETHotfix.RemainTimeCounter Time_RemainTimeCounter;
        bool isCountDowning = false;

        protected override void OnAwake()
        {
            GameDocument.Instance.PopupMissionManager.AddBusinessPopupAction += PopupMissionManager_AddBusinessPopupAction;
            GameDocument.Instance.PopupMissionManager.RemoveBusinessPopup += PopupMissionManager_RemoveBusinessPopup;
            PopupMissionBtn_ButtonEx.onClick.Add(OnClick);
            Time_RemainTimeCounter.OnTimeCounterOver += Time_RemainTimeCounter_OnTimeCounterOver;
        }

        private void UpdateTime()
        {
            if (GameDocument.Instance.PopupMissionManager.BusinessPopupItems.Count > 0)
            {
                foreach (var item in GameDocument.Instance.PopupMissionManager.BusinessPopupItems)
                {
                    var time = item.ExpireTime - CommonTools.CurrentTimestamp;
                    if (time > 0)
                    {
                        TimeSpan timeSpan = TimeSpan.FromMilliseconds(time);
                        Time_RemainTimeCounter.StartCount(timeSpan);
                        isCountDowning = true;
                        break;
                    }
                }
            }
            else
            {
                if (isCountDowning)
                    Time_RemainTimeCounter.Terminative();
            }
        }
        private void Refreshview()
        {
            gameObject.SetActive(GameDocument.Instance.PopupMissionManager.BusinessPopupItems.Count > 0);
            UpdateTime();
        }

        private void Time_RemainTimeCounter_OnTimeCounterOver()
        {
            isCountDowning = false;
            UpdateTime();
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<PopupMissionWindow>().InitData();
        }

        private void PopupMissionManager_RemoveBusinessPopup(BusinessPopupItem obj)
        {
            Refreshview();
        }

        private void PopupMissionManager_AddBusinessPopupAction(BusinessPopupItem obj)
        {
            Refreshview();
        }


        protected override void OnShow()
        {
            Refreshview();
        }
        protected override void OnDispose()
        {
            GameDocument.Instance.PopupMissionManager.AddBusinessPopupAction -= PopupMissionManager_AddBusinessPopupAction;
            GameDocument.Instance.PopupMissionManager.RemoveBusinessPopup -= PopupMissionManager_RemoveBusinessPopup;
        }
    }
}