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
    [UIViewModel("ActivityView", EnumUIType.Window)]
    public partial class ActivityView : UIViewModelBase, IRevertableUI
    {
        /// <summary>
        /// 显示在哪个界面的枚举
        /// </summary>
        private EnumClientActivityTabType pageType = EnumClientActivityTabType.EcattExciting;
        private Page defaultPage;
        private Page currentPage;
        private List<ActivityChoesItem> choesItems = new List<ActivityChoesItem>();
        List<Activity> activities = new List<Activity>();
        List<NoticeInfo> noticeInfos = new List<NoticeInfo>();
        ActivityManager manager;
        /// <summary>
        /// 主要为了记录关闭时的活动信息
        /// </summary>
        Dictionary<Page, ActivityChoesItem> LastActivityChoesItems = new Dictionary<Page, ActivityChoesItem>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ActivityManager;
            noticeInfos = GameDocument.Instance.NoticeManager.activityNotice;
            wonderfulToggle_Toggle.onValueChanged.Add(OnWonderful);
            pollingToggle_Toggle.onValueChanged.Add(OnPolling);
            noticeToggle_Toggle.onValueChanged.Add(OnNotice);
            shopBtn_ButtonEx.onClick.Add(OnShop);
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnWillShow()
        {

        }
        private void OnShop()
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteVagrant);
        }

        public void SetPage(Page page)
        {
            switch (page)
            {
                case Page.Notice:
                    noticeToggle_Toggle.isOn = true;
                    noticeToggle_Toggle.onValueChanged.Invoke(true);
                    break;
                case Page.Polling:
                    pollingToggle_Toggle.isOn = true;
                    pollingToggle_Toggle.onValueChanged.Invoke(true);
                    break;
                case Page.Wonderful:
                    wonderfulToggle_Toggle.isOn = true;
                    wonderfulToggle_Toggle.onValueChanged.Invoke(true);
                    break;
            }
        }

        private void UpdateToggList()
        {
            foreach (var item in choesItems)
            {
                item.gameObject.SetActive(false);
            }
            switch (currentPage)
            {
                case Page.Wonderful:
                    activities = manager.GetActivity(false);
                    break;
                case Page.Polling:
                    activities = manager.GetActivity(true);
                    break;
            }
            switch (currentPage)
            {
                case Page.Wonderful:
                case Page.Polling:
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

                            if (activityItem != null)
                            {
                                activityItem.Selected();
                                ScrollChoesItem(activityItem);
                            }
                        }
                        if (activityItem == null)
                        {
                            if (LastActivityChoesItems.ContainsKey(currentPage))
                            {
                                LastActivityChoesItems[currentPage].Selected();
                                LastActivityChoesItems.Clear();
                            }
                            else
                            {
                                if (choesItems.Count > 0)
                                {
                                    choesItems[0].Selected();
                                }
                            }
                        }
                    }
                    else
                    {
                        ActivityNoticeItem.gameObject.SetActive(false);
                        activityParent.gameObject.SetActive(false);
                    }
                    break;
                case Page.Notice:
                    for (int i = 0; i < noticeInfos.Count; i++)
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
                        item.SetInfo(noticeInfos[i]);
                    }
                    ActivityChoesItem noticeItem = null;
                    if (manager.ActivitySetting[pageType].noticeInfo != null)
                    {
                        noticeItem = choesItems.FirstOrDefault((it) => it.data == manager.ActivitySetting[pageType].noticeInfo);
                        if (noticeItem != null)
                        {
                            noticeItem.Selected();
                            ScrollChoesItem(noticeItem);
                        }
                    }
                    if (noticeItem == null)
                    {
                        if (LastActivityChoesItems.ContainsKey(currentPage))
                        {
                            LastActivityChoesItems[currentPage].Selected();
                            LastActivityChoesItems.Clear();
                        }
                        else
                        {
                            if (noticeInfos.Count > 0)
                            {
                                ActivityNoticeItem.Show();
                                choesItems[0].Selected();
                            }
                            else
                            {
                                ActivityNoticeItem.Hide();
                            }
                        }
                    }

                    break;
                default:
                    break;
            }
        }
        public const float itemHeight = 60f;

        private async void SetChoesTogglePos(float posY, bool isAwait = true)
        {
            if (isAwait)
                await Awaiters.NextFrame;
            Debug.Log("set pos");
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
            Debug.Log("posY==>>" + posY);
            SetChoesTogglePos(posY);

        }

        public Activity CurrentSelectActivity => currentObj as Activity;

        ActivityChoesItem.ChoeType currentChoeType;
        object currentObj;
        ActivityChoesItem lastChoesItem;
        private void OnChoesAcivity(ActivityChoesItem activityChoesItem, ActivityChoesItem.ChoeType choeType, object obj)
        {
            lastChoesItem = activityChoesItem;
            currentChoeType = choeType;
            currentObj = obj;
            ResfreshActivity();
            if (currentChoeType == ActivityChoesItem.ChoeType.Activity)
            {
                if (currentObj is IShowActivity showAct)
                {
                    IShowActivity activity = currentObj as IShowActivity;
                }
                else if (currentObj is GeneralActivity ga)
                {
                    GeneralActivity activity = currentObj as GeneralActivity;
                    if (activity.IsLookDisableRedPoint)
                    {
                        manager.LookActivity(activity);
                    }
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
                        SpecialActivityPageSelector.gameObject.SetActive(true);
                        ActivityCommTemplate.gameObject.SetActive(false);
                        SpecialActivityPageSelector.SetPageActivity(showAct);
                    }
                    else if (currentObj is GeneralActivity ga)
                    {
                        ActivityCommTemplate.gameObject.SetActive(true);
                        SpecialActivityPageSelector.gameObject.SetActive(false);
                        ActivityCommTemplate.SetInfo(ga);
                    }
                    break;
                case ActivityChoesItem.ChoeType.Notice:
                    ActivityNoticeItem.SetInfo((NoticeInfo)currentObj);
                    break;
                default:
                    break;
            }
        }
        private void OnNotice(bool obj)
        {
            if (obj)
            {
                currentPage = Page.Notice;
                ActivityNoticeItem.gameObject.SetActive(true);
                activityParent.gameObject.SetActive(false);
                UpdateToggList();
            }
        }

        private void OnPolling(bool obj)
        {
            if (obj)
            {
                currentPage = Page.Polling;
                ActivityNoticeItem.gameObject.SetActive(false);
                activityParent.gameObject.SetActive(true);
                UpdateToggList();
            }
        }

        private void OnWonderful(bool obj)
        {
            if (obj)
            {
                currentPage = Page.Wonderful;
                ActivityNoticeItem.gameObject.SetActive(false);
                activityParent.gameObject.SetActive(true);
                UpdateToggList();
            }
        }
        bool isInit = false;

        private void SetDefaultActivity()
        {
            if (manager.ActivitySetting[pageType].choesActivity != null)
            {
                if (manager.ActivitySetting[pageType].choesActivity.IsLoopActivity)
                {
                    defaultPage = Page.Polling;
                }
                else
                {
                    defaultPage = Page.Wonderful;
                }
                Activity activity = manager.GetActivity(false).FirstOrDefault((it) => it == manager.ActivitySetting[pageType].choesActivity);
                activity = manager.GetActivity(false).FirstOrDefault((it) => it == manager.ActivitySetting[pageType].choesActivity);
            }
            else if (manager.ActivitySetting[pageType].noticeInfo != null)
            {
                defaultPage = Page.Notice;
            }
            else
            {
                defaultPage = manager.ActivitySetting[pageType].page;
            }
        }
        protected override void OnHide()
        {
            LastActivityChoesItems[currentPage] = lastChoesItem;
        }
        protected override void OnShow()
        {
            //if (!isInit)
            {
                SetDefaultActivity();
                SetPage(defaultPage);
                isInit = true;
            }
            UpdateToggList();
            if (currentObj != null)
            {
                ResfreshActivity();
            }
        }
        public void RevertUI()
        {
            UpdateToggList();
            if (currentObj != null)
            {
                ResfreshActivity();
            }
        }
    }
}