using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class ActivityDescItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("RemainingTime")]
        public UnityEngine.UI.Text RemainingTime;
        [UIFieldInit("InfoTip")]
        public TextEx InfoTip;
        [UIFieldInit("layout")]
        public UnityEngine.UI.ContentSizeFitter layout_ContentSizeFitter;
        [UIFieldInit("layout")]
        public UnityEngine.UI.LayoutElement layout_LayoutElement;
        [UIFieldInit("layout")]
        public UnityEngine.UI.HorizontalLayoutGroup layout_HorizontalLayoutGroup;
        [UIFieldInit("Remaining")]
        public GameClass.UI.LocalizationText Remaining;
        [UIFieldInit("Info")]
        public UnityEngine.UI.VerticalLayoutGroup Info;
        [UIFieldInit("ActivityDetailBtnControl")]
        public UnityEngine.UI.Image ActivityDetailBtnControl_Image;
        [UIFieldInit("ActivityDetailBtnControl")]
        public ETHotfix.ActivityDetailBtnControl ActivityDetailBtnControl_ActivityDetailBtnControl;
        [UIFieldInit("ActivityDetailBtnControl")]
        public ButtonEx ActivityDetailBtnControl_ButtonEx;
        [UIFieldInit("ActivityDetailBtnControl")]
        public UnityEngine.UI.LayoutElement ActivityDetailBtnControl_LayoutElement;
        [UIFieldInit("ActivityDescItem")]
        public UnityEngine.UI.ContentSizeFitter ActivityDescItem_ContentSizeFitter;
        [UIFieldInit("ActivityDescItem")]
        public UnityEngine.UI.LayoutElement ActivityDescItem_LayoutElement;
        [UIFieldInit("ActivityDescItem")]
        public UnityEngine.UI.HorizontalLayoutGroup ActivityDescItem_HorizontalLayoutGroup;
        [UIFieldInit("RemainingItem")]
        public UnityEngine.UI.Image RemainingItem_Image;
        [UIFieldInit("RemainingItem")]
        public UnityEngine.UI.HorizontalLayoutGroup RemainingItem_HorizontalLayoutGroup;
        [UIFieldInit("InfoItem")]
        public UnityEngine.UI.Image InfoItem_Image;
        [UIFieldInit("InfoItem")]
        public UnityEngine.UI.HorizontalLayoutGroup InfoItem_HorizontalLayoutGroup;

        CumulativeOnlineActivity onlineActivity;
        /// <summary>
        /// 基础高度
        /// </summary>
        float baseHeight = 34;
        Activity activityInfo;
        public float preferredHeight = 0;
        /// <summary>
        /// 每分钟刷新
        /// </summary>
        float minuteRefresh = 1f;
        public float GetTextHeight()
        {
            return InfoTip.preferredHeight;
        }
        protected override void OnAwake()
        {
            baseHeight = layout_HorizontalLayoutGroup.padding.top + Remaining.preferredHeight + layout_HorizontalLayoutGroup.spacing + layout_HorizontalLayoutGroup.padding.bottom;
        }
        public void SetData(Activity info)
        {
            activityInfo = info;
            if (activityInfo is CumulativeOnlineActivity a)
            {
                onlineActivity = a;
            }
            else
            {
                onlineActivity = null;
            }
            Remaining.gameObject.SetActive(!activityInfo.IsResidentActivity);
            RemainingItem_Image.gameObject.SetActive(!activityInfo.IsResidentActivity);
            InfoTip.gameObject.SetActive(!string.IsNullOrEmpty(activityInfo.ActivityDescrib));
            InfoItem_Image.gameObject.SetActive(!string.IsNullOrEmpty(activityInfo.ActivityDescrib));


            InfoTip.text = activityInfo.ActivityDescrib;
            preferredHeight = baseHeight + GetTextHeight() - (activityInfo.IsResidentActivity ? (Remaining.preferredHeight + layout_HorizontalLayoutGroup.spacing) : 0);
            preferredHeight = preferredHeight > ActivityDescItem_LayoutElement.minHeight ? preferredHeight : ActivityDescItem_LayoutElement.minHeight;
            ActivityDetailBtnControl_ActivityDetailBtnControl.SetDetail(info);
        }
        public void OnUpdate()
        {
            if (activityInfo != null && !activityInfo.IsResidentActivity)
            {
                if (activityInfo is GeneralActivity generalActivity)
                {
                    RemainingTime.text = generalActivity.GetTimeDescript();
                }
                else
                {
                    RemainingTime.text = activityInfo.GetStateRelativeTimeSpan().GetACTEndCountDown();
                }
            }
            if (onlineActivity != null)
            {
                InfoTip.text = activityInfo.ActivityDescrib;
            }
        }
    }
}