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
using GameClass.UI;

namespace ETHotfix
{
    public partial class ActivityViewControl : UIControllerBase
    {
        [UIFieldInit("activityParent")]
        public UnityEngine.GameObject activityParent;
        [UIFieldInit("activityToggles")]
        public UnityEngine.UI.VerticalLayoutGroup activityToggles_VerticalLayoutGroup;
        [UIFieldInit("activityToggles")]
        public UnityEngine.UI.ToggleGroup activityToggles_ToggleGroup;
        [UIFieldInit("activityToggles")]
        public UnityEngine.UI.ContentSizeFitter activityToggles_ContentSizeFitter;
        [UIFieldInit("SpecialActivityPageSelector")]
        public ETHotfix.SpecialActivityPageSelector SpecialActivityPageSelector;
        [UIFieldInit("shopBtn")]
        public CImage shopBtn_Image;
        [UIFieldInit("shopBtn")]
        public ButtonEx shopBtn_ButtonEx;
        [UIFieldInit("Btn_Close")]
        public ButtonEx Btn_Close_ButtonEx;
        [UIFieldInit("Btn_Close")]
        public CImage Btn_Close_Image;
        [UIFieldInit("activityBtns")]
        public UnityEngine.UI.ScrollRect activityBtns;
        [UIFieldInit("ActivityNoticeRoot")]
        public UnityEngine.GameObject ActivityNoticeRoot;


        [UISerializable]
        public int activityPage;

        public ETHotfix.ActivityNoticeItem ActivityNoticeItem;
        /// <summary>
        /// 显示在哪个界面的枚举
        /// </summary>
        private EnumClientActivityTabType pageType = EnumClientActivityTabType.EcattWelfare;
        private List<ActivityChoesItem> choesItems = new List<ActivityChoesItem>();
        List<Activity> activities = new List<Activity>();
        List<NoticeInfo> noticeInfos = new List<NoticeInfo>();
        ActivityManager manager;
        /// <summary>
        /// 主要为了记录关闭时的活动信息
        /// </summary>
        ActivityChoesItem LastActivityChoesItems = null;

        public System.Action HideAction;
        protected override void OnAwake()
        {
            pageType = (EnumClientActivityTabType)activityPage;
            manager = GameDocument.Instance.ActivityManager;
            noticeInfos = GameDocument.Instance.NoticeManager.activityNotice;
            shopBtn_ButtonEx.onClick.Add(OnShop);
            Btn_Close_ButtonEx.onClick.Add(OnClose);
        }
        void OnClose()
        {
            manager.SetDefaultSetting();
            lastChoesItem = null;
            HideAction?.Invoke();
        }

        private void OnShop()
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteVagrant);
        }

        private void UpdateToggList()
        {
            foreach (var item in choesItems)
            {
                item.gameObject.SetActive(false);
            }
            activities = manager.GetActivitiesByPage(pageType);
            for (int i = 0; i < activities.Count; i++)
            {
                ActivityChoesItem item = null;
                if (choesItems.Count <= i)
                {
                    item = CreateChildController<ActivityChoesItem>("ActivityChoesItem", activityToggles_ToggleGroup.transform);
                    item.ChoesAction = OnChoesAcivity;
                    choesItems.Add(item);
                    item.toggle.group = activityToggles_ToggleGroup;
                }
                else
                    item = choesItems[i];
                item.SetInfo(activities[i]);
            }
            if (activities.Count > 0)//默认选中第一个活动
            {
                ActivityChoesItem activityItem = null;
                if (manager.ActivitySetting[pageType].choesActivity != null)
                {
                    activityItem = choesItems.FirstOrDefault((it) => it.data == manager.ActivitySetting[pageType].choesActivity);
                }
                if (activityItem == null)
                {
                    if (LastActivityChoesItems != null)
                    {
                        activityItem = LastActivityChoesItems;
                    }
                    else
                    {
                        if (choesItems.Count > 0)
                        {
                            activityItem = choesItems[0];
                        }
                    }
                }
                if (activityItem != null)
                {
                    activityItem.Selected();
                    ScrollChoesItem(activityItem);
                    LastActivityChoesItems = null;
                }
            }
            else
            {
                ActivityNoticeItem?.Hide();
                activityParent.gameObject.SetActive(false);
            }
        }
        public const float itemHeight = 60f;

        private async void SetChoesTogglePos(float posY, bool isAwait = true)
        {
            if (isAwait)
                await Awaiters.NextFrame;
            activityBtns.content.anchoredPosition = new Vector2(activityBtns.content.anchoredPosition.x, posY);
        }

        /// <summary>
        /// 滚到某个位置
        /// </summary>
        /// <param name="item"></param>
        public void ScrollChoesItem(ActivityChoesItem item)
        {
            int index = choesItems.IndexOf(item);
            float posY = (activityToggles_VerticalLayoutGroup.spacing + itemHeight) * index - activityToggles_VerticalLayoutGroup.spacing + activityToggles_VerticalLayoutGroup.padding.top;
            //Debug.Log("posY==>>" + posY);
            SetChoesTogglePos(posY);

        }

        public Activity CurrentSelectActivity => currentObj as Activity;

        ActivityChoesItem.ChoeType currentChoeType;
        object currentObj;
        ActivityChoesItem lastChoesItem;
        private void OnChoesAcivity(ActivityChoesItem activityChoesItem, ActivityChoesItem.ChoeType choeType, object obj)
        {
            lastChoesItem = activityChoesItem;
            if (lastChoesItem.data is Activity choesActivity)
            {
                manager.SetActivitySetting(choesActivity);
            }
            currentChoeType = choeType;
            currentObj = obj;
            ResfreshActivity();
            if (currentChoeType == ActivityChoesItem.ChoeType.Activity)
            {
                if (currentObj is Activity activity)
                    if (activity.IsLookDisableRedPoint)
                    {
                        manager.LookActivity(activity);
                    }
            }

        }
        public void ResfreshActivity()
        {
            switch (currentChoeType)
            {
                case ActivityChoesItem.ChoeType.Activity:
                    if (currentObj is IShowActivity showAct)
                    {
                        SpecialActivityPageSelector.Show();
                        SpecialActivityPageSelector.SetPageActivity(showAct);
                    }
                    break;
                case ActivityChoesItem.ChoeType.Notice:
                    ShowAcitivityNotice((NoticeInfo)currentObj);
                    break;
                default:
                    break;
            }
        }
        protected override void OnHide()
        {
            LastActivityChoesItems = lastChoesItem;
        }
        protected override void OnShow()
        {
            UpdateCurrentView();
            //if (currentObj != null)
            //{
            //    ResfreshActivity();
            //}
        }

        private void UpdateCurrentView()
        {
            if (lastChoesItem != null)
            {
                ResfreshActivity();
            }
            else
            {
                UpdateToggList();
            }
        }

        private Activity GetLastActivity()
        {
            var lastActivity = GameDocument.Instance.ActivityManager.ActivitySetting[pageType].choesActivity;

            if (lastActivity == null)
            {
                if (lastChoesItem != null)
                {
                    if (lastChoesItem.data is Activity activity)
                    {
                        lastActivity = activity;
                    }
                }
            }
            return lastActivity;
        }

        public void RevertUI()
        {
            var lastActivity = GetLastActivity();
            if (lastActivity != null)
            {
                //if (UIState != EnumViewState.Shown)
                //{
                //    var newActivity = GameDocument.Instance.ActivityManager.FindActivityById(lastActivity.ID);
                //    if (newActivity != null)
                //    {
                //        GameDocument.Instance.ActivityManager.ShowAcitivty(newActivity);
                //    }
                //    else
                //    {
                //        GameDocument.Instance.ActivityManager.ShowAcitivty(null, lastActivity.ActivityPageType);
                //    }
                //}
                if (UIState == EnumViewState.Shown)//断线重连刷新数据
                    UpdateToggList();
            }
        }
        void ShowAcitivityNotice(NoticeInfo noticeInfo)
        {
            if (ActivityNoticeItem == null)
            {
                ActivityNoticeItem = CreateChildController<ActivityNoticeItem>(AssetList.ActivityNoticeItem, ActivityNoticeRoot.transform);
            }
            ActivityNoticeItem.SetInfo(noticeInfo);
        }
    }
}
