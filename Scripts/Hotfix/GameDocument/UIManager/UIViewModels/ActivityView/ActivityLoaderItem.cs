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
using GPCommon;

namespace ETHotfix
{
    public enum ActivityLoaderType
    {
        /// <summary>
        /// 图片
        /// </summary>
        Icon,
        /// <summary>
        /// 介绍
        /// </summary>
        Desc,
        /// <summary>
        /// 任务
        /// </summary>
        Mission,
        /// <summary>
        /// 兑换
        /// </summary>
        Exchange,
        /// <summary>
        /// 购买活动
        /// </summary>
        BuyItem
    }
    public class ActivityLoaderData
    {
        public ActivityLoaderType loaderType;
        public Activity generalActivity;
        public IActivityMission activityMission;
        public ActivityExchange activityExchange;
        public ActivityBuyItem activityBuyItem;
    }
    public partial class ActivityLoaderItem : UIControllerBase, ILoopListResizableItem<ActivityLoaderData>
    {
        ActivityLoaderType type;

        ActivityIconItem activityIconItem;
        ActivityDescItem activityDescItem;
        public GeneralActivityItem missionItem;
        ExchangeMissionController exchangeMissionController;
        public GeneralBuyItemActivityItem generalBuyItemActivityItem;
        private ActivityCommTemplate activityCommTemplate;
        public ActivityLoaderData data;

        public event Action OnSizeChanged;
        RectTransform rectTransform;
        protected override void OnAwake()
        {
            rectTransform = gameObject.GetComponent<RectTransform>();
        }
        public void SetTemplate(ActivityCommTemplate activityCommTemplate)
        {
            this.activityCommTemplate = activityCommTemplate;

            CreateItem(data.loaderType);
            switch (data.loaderType)
            {
                case ActivityLoaderType.Icon:
                    activityIconItem.SetData(data.generalActivity);
                    activityIconItem.SizeChange = IconSizeChange;
                    break;
                case ActivityLoaderType.Desc:
                    activityDescItem.SetData(data.generalActivity);
                    rectTransform.SetRectTransHeightSize(activityDescItem.preferredHeight);
                    OnSizeChanged?.Invoke();
                    break;
                case ActivityLoaderType.Mission:
                    missionItem.SetData(data.activityMission);
                    break;
                case ActivityLoaderType.Exchange:
                    exchangeMissionController.SetData(data.activityExchange);
                    break;
                case ActivityLoaderType.BuyItem:
                    generalBuyItemActivityItem.SetData(data.activityBuyItem);
                    break;

            }
            type = data.loaderType;
        }
        public void SetData(ActivityLoaderData data)
        {
            this.data = data;
        }
        void IconSizeChange()
        {
            rectTransform.SetRectTransHeightSize((rectTransform.GetChild(0) as RectTransform).rect.height);
            OnSizeChanged?.Invoke();
        }
        private void InitSize(float height)
        {
            Vector2 size = rectTransform.sizeDelta;
            size.Set(rectTransform.sizeDelta.x, height);
            rectTransform.sizeDelta = size;
            OnSizeChanged?.Invoke();
        }

        public void CreateItem(ActivityLoaderType loaderType)
        {
            if (type != loaderType)
            {
                switch (type)
                {
                    case ActivityLoaderType.Icon:
                        if (activityIconItem != null)
                        {
                            activityCommTemplate.ReleaseItem(type, activityIconItem.gameObject);
                            RemoveChild(activityIconItem);
                        }
                        activityIconItem = null;
                        break;
                    case ActivityLoaderType.Desc:
                        if (activityDescItem != null)
                        {
                            activityCommTemplate.ReleaseItem(type, activityDescItem.gameObject);
                            RemoveChild(activityDescItem);
                        }
                        activityDescItem = null;
                        break;
                    case ActivityLoaderType.Mission:
                        if (missionItem != null)
                        {
                            activityCommTemplate.ReleaseItem(type, missionItem.gameObject);
                            RemoveChild(missionItem);
                        }
                        missionItem = null;
                        break;
                    case ActivityLoaderType.Exchange:
                        if (exchangeMissionController != null)
                        {
                            activityCommTemplate.ReleaseItem(type, exchangeMissionController.gameObject);
                            RemoveChild(exchangeMissionController);
                        }
                        exchangeMissionController = null;
                        break;
                    case ActivityLoaderType.BuyItem:
                        if (generalBuyItemActivityItem != null)
                        {
                            activityCommTemplate.ReleaseItem(type, generalBuyItemActivityItem.gameObject);
                            RemoveChild(generalBuyItemActivityItem);
                        }
                        generalBuyItemActivityItem = null;
                        break;
                }
            }

            float height = 0;
            switch (loaderType)
            {

                case ActivityLoaderType.Icon:
                    if (activityIconItem == null)
                    {
                        activityIconItem = activityCommTemplate.GetItem(loaderType, gameObject.transform, (it) => AddMissingController<ActivityIconItem>(it));
                        AddChild(activityIconItem);
                        RectTransform rect = activityIconItem.gameObject.transform as RectTransform;
                        rect.anchoredPosition = Vector3.zero;
                        height = rect.sizeDelta.y;
                        InitSize(height);
                    }
                    break;
                case ActivityLoaderType.Desc:
                    if (activityDescItem == null)
                    {
                        activityDescItem = activityCommTemplate.GetItem(loaderType, gameObject.transform, (it) => AddMissingController<ActivityDescItem>(it));
                        AddChild(activityDescItem);
                        RectTransform rect = activityDescItem.gameObject.transform as RectTransform;
                        rect.anchoredPosition = Vector3.zero;
                        height = rect.sizeDelta.y;
                        InitSize(height);
                    }
                    break;
                case ActivityLoaderType.Mission:
                    if (missionItem == null)
                    {
                        missionItem = activityCommTemplate.GetItem(loaderType, gameObject.transform, (it) => AddMissingController<GeneralActivityItem>(it));
                        AddChild(missionItem);
                        RectTransform rect = missionItem.gameObject.transform as RectTransform;
                        rect.anchoredPosition = Vector3.zero;
                        height = rect.sizeDelta.y;
                        InitSize(height);
                    }
                    break;
                case ActivityLoaderType.Exchange:
                    if (exchangeMissionController == null)
                    {
                        exchangeMissionController = activityCommTemplate.GetItem(loaderType, gameObject.transform, (it) => AddMissingController<ExchangeMissionController>(it));
                        AddChild(exchangeMissionController);
                        RectTransform rect = exchangeMissionController.gameObject.transform as RectTransform;
                        rect.anchoredPosition = Vector3.zero;
                        height = rect.sizeDelta.y;
                        InitSize(height);
                    }
                    break;
                case ActivityLoaderType.BuyItem:
                    if (generalBuyItemActivityItem == null)
                    {
                        generalBuyItemActivityItem = activityCommTemplate.GetItem(loaderType, gameObject.transform, (it) => AddMissingController<GeneralBuyItemActivityItem>(it));
                        AddChild(generalBuyItemActivityItem);
                        RectTransform rect = generalBuyItemActivityItem.gameObject.transform as RectTransform;
                        rect.anchoredPosition = Vector3.zero;
                        height = rect.sizeDelta.y;
                        InitSize(height);
                    }
                    break;
            }
        }
    }
}