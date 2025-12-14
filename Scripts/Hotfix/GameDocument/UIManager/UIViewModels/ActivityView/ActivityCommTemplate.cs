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
using SuperScrollView;
using GPCommon;

namespace ETHotfix
{
    public class ActivityCommTemplate : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("LoopListView")]
        LoopListView loopListView;
        [UIFieldInit("Pool")]
        GameObject Pool;
        [UIFieldInit("ActivityIconItem")]
        GameObject ActivityIconItem;
        [UIFieldInit("ActivityDescItem")]
        GameObject ActivityDescItem;
        [UIFieldInit("MissionItem")]
        GameObject MissionItem;
        [UIFieldInit("ExchangeItem")]
        GameObject ExchangeItem;
        [UIFieldInit("BuyItem")]
        GameObject BuyItem;

        [UIFieldInit("ActivityIcon")]
        public ETHotfix.ActivityIconItem ActivityIcon_ActivityIconItem;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.ContentSizeFitter ActivityIcon_ContentSizeFitter;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.LayoutElement ActivityIcon_LayoutElement;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.VerticalLayoutGroup ActivityDesc_VerticalLayoutGroup;
        [UIFieldInit("ActivityDesc")]
        public ETHotfix.ActivityDescItem ActivityDesc_ActivityDescItem;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.ContentSizeFitter ActivityDesc_ContentSizeFitter;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.LayoutElement ActivityDesc_LayoutElement;



        private ICumulativeOnlineActivity cumulativeOnlineActivity;
        private IActivityLoader activityInfo;
        public GameObjectPool GameobjectPool;
        public Dictionary<GameObject, UIControllerBase> poolDic = new Dictionary<GameObject, UIControllerBase>();
        GameObject iconPrefab;
        GameObject descPrefab;
        GameObject missionPrefab;
        GameObject exchangePrefab;
        GameObject buyItemPrefab;
        public bool isInitPool = false;

        /// <summary>
        /// 每次刷新时间
        /// </summary>
        float onceTimeRefresh = 1f;
        float currenTime = 0;
        protected override void OnAwake()
        {
            if (!isInitPool)
            {
                GameobjectPool = GameObjectPool.CreateSetActivePool("ActivityPool", Pool.transform);
                iconPrefab = ActivityIconItem;
                descPrefab = ActivityDescItem;
                missionPrefab = MissionItem;
                exchangePrefab = ExchangeItem;
                buyItemPrefab = BuyItem;
                isInitPool = true;
            }
        }
        protected override void OnShow()
        {
            if (loopListView.IsInited)
                loopListView.MovePanelToItemIndex(0, 0);
        }
        public void SetInfo(IActivityLoader activity)
        {
            activityInfo = activity;
            if (activityInfo is CumulativeOnlineActivity s)
            {
                cumulativeOnlineActivity = s;
                cumulativeOnlineActivity.RefreshTime();
            }
            else
            {
                cumulativeOnlineActivity = null;
            }
            UpdateView();
        }
        void UpdateView()
        {
            activityInfo.SortList();
            if (activityInfo is Activity activity)
            {
                ActivityIcon_ActivityIconItem.SetData(activity);
                ActivityDesc_ActivityDescItem.SetData(activity);
            }

            loopListView.UpdateList<ActivityLoaderData, ActivityLoaderItem>(this, activityInfo.LoaderDatas, (it) =>
            {
                it.SetTemplate(this);
                if (it.data.loaderType == ActivityLoaderType.Mission)
                {
                    it.missionItem.recvAction = OnRecve;
                    it.missionItem.UpdateDataAction = OnItemUpdateAction;
                }
                if (it.data.loaderType == ActivityLoaderType.BuyItem)
                {
                    it.generalBuyItemActivityItem.recvAction = OnBuyItem;
                    it.generalBuyItemActivityItem.UpdateDataAction = OnItemUpdateAction;
                }
            });
        }
        private void OnItemUpdateAction()
        {
            UpdateView();
        }

        private async void OnRecve(IActivityMission obj)
        {
            ActivityMission activityMission = (ActivityMission)obj;
            var response = await activityMission.ClaimRewardAsync();
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
        private async void OnBuyItem(IActivityBuyItem obj)
        {
            var response = await obj.ClaimBuyAsync();
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
        protected override void OnDispose()
        {
            if (isInitPool)
            {
                GameobjectPool = null;
                isInitPool = false;
            }
        }
        public void ReleaseItem(ActivityLoaderType loaderType, GameObject obj)
        {
            switch (loaderType)
            {
                case ActivityLoaderType.Icon:
                    GameobjectPool?.Release(obj);
                    break;
                case ActivityLoaderType.Desc:
                    GameobjectPool?.Release(obj);
                    break;
                case ActivityLoaderType.Mission:
                    GameobjectPool?.Release(obj);
                    break;
                case ActivityLoaderType.Exchange:
                    GameobjectPool?.Release(obj);
                    break;
                case ActivityLoaderType.BuyItem:
                    GameobjectPool?.Release(obj);
                    break;
            }
        }
        public UIControl GetItem<UIControl>(ActivityLoaderType loaderType, Transform parent, Func<GameObject, UIControl> getUIobject) where UIControl : UIControllerBase, new()
        {
            GameObject go = null;
            switch (loaderType)
            {
                case ActivityLoaderType.Icon:
                    go = GameobjectPool?.Get(iconPrefab, parent);
                    break;
                case ActivityLoaderType.Desc:
                    go = GameobjectPool?.Get(descPrefab, parent);
                    break;
                case ActivityLoaderType.Mission:
                    go = GameobjectPool?.Get(missionPrefab, parent);
                    break;
                case ActivityLoaderType.Exchange:
                    go = GameobjectPool?.Get(exchangePrefab, parent);
                    break;
                case ActivityLoaderType.BuyItem:
                    go = GameobjectPool?.Get(buyItemPrefab, parent);
                    break;
            }
            if (!poolDic.ContainsKey(go))
            {
                poolDic.Add(go, getUIobject?.Invoke(go));
            }
            return poolDic[go] as UIControl;
        }
        public void OnUpdate()
        {
            if (cumulativeOnlineActivity != null)
            {
                if (Time.time - currenTime > onceTimeRefresh)
                {
                    currenTime = Time.time;
                    cumulativeOnlineActivity.RefreshTime();
                }
                else
                {
                    //if (Input.GetKeyDown(KeyCode.T))
                    //{
                    //    cumulativeOnlineActivity.OnSCUpdate((long)(CommonTools.CurrentTimestamp), 120 * 60 - 5);
                    //}
                    //if (Input.GetKeyDown(KeyCode.R))
                    //{
                    //    GameDocument.Instance.ActivityManager.SCRestActivity(new SC_RestActivity()
                    //    {
                    //        ActivityId = 21});
                    //}
                }
            }
        }
    }
}