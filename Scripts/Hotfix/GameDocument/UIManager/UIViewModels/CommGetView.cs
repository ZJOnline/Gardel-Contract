using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;

namespace ETHotfix
{
    [UIViewModel("CommGetView", EnumUIType.Window)]
    public partial class CommGetView : UIViewModelBase
    {

        private List<CommItemWithName> commItems;
        private List<RewardView> commRewardViews;
        private List<Reward> commRewards;
        private List<PetInfo> petInfos;
        static bool disableAudio = false;
        /// <summary>
        /// 一次性监听,回调后会自动赋空
        /// </summary>
        public System.Action HideAction;

        public int count = 0;

        public List<List<RewardView>> allListReward;

        private List<RewardView> Currewards = null;
        protected override void OnAwake()
        {
            commItems = new List<CommItemWithName>();
            commRewardViews = new List<RewardView>();
            commRewards = new List<Reward>();
            petInfos = new List<PetInfo>();
            Btn_Yellow_ButtonEx.onClick.Add(OnClickMask);
            Mask.Visible = true;
            allListReward = new List<List<RewardView>>();
        }
        protected override void OnClickMask()
        {
            if (Currewards != null)
            {
                allListReward.Remove(Currewards);
            }
            Currewards = null;
            if (allListReward.Count == 0)
            {
                Hide();
            }
            else if (allListReward.Count > 0)
            {
                Currewards = allListReward[0];
                initResView(Currewards);
            }

        }
        //private void InitParam(List<Reward> rewards)
        //{
        //    ScrollView_LoopListView.gameObject.SetActive(rewards.Count >= 13);
        //    List<RewardView> rewardViews = new List<RewardView>();
        //    foreach (var reward in rewards)
        //    {
        //        if (rewards.Count < 13)
        //        {
        //            var item = CreateChildController<CommItem>(CommItem.AssetList.CommItemSkin, ItemGrid.transform);
        //            item.SetRes(reward);
        //            commItems.Add(item);
        //            commRewards.Add(reward);
        //        }
        //        else
        //        {
        //            rewardViews.Add(new RewardView(reward));
        //        }
        //    }
        //    if (rewards.Count >=13)
        //    {
        //        ScrollView_LoopListView.UpdateList<RewardView, CommItem>(this, rewardViews);
        //    }
        //}

        bool isShowIng = false;

        private async void InitParam(List<RewardView> rewards)
        {
            allListReward.Add(rewards);

            if (Currewards == null && allListReward.Count > 0)
            {
                Currewards = allListReward[0];
                initResView(Currewards);
            }

            //foreach (var reward in rewards)
            //{
            //    var item = CreateChildController<CommItem>(CommItem.AssetList.CommItem, ItemGrid.transform);
            //    item.SetRewardView(reward);
            //    commItems.Add(item);
            //    commRewardViews.Add(reward);
            //}
        }


        private void initResView(List<RewardView> rewards)
        {
            foreach (var item in commItems)
            {
                item.gameObject.SetActiveEx(false);
            }
            needShowDecorator = null;
            commRewardViews.Clear();
            ScrollView_LoopListView.gameObject.SetActive(rewards.Count > 5);
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var reward in rewards)
            {
                if (rewards.Count <= 5)
                {
                    var item = CreateChildController<CommItemWithName>(CommItem.AssetList.CommItemWithName, ItemGrid.transform);
                    item.SetRewardView(reward, true);
                    commItems.Add(item);
                    commRewardViews.Add(reward);
                }
                else
                {
                    rewardViews.Add(reward);
                }
            }
            ItemGrid.gameObject.SetActive(rewards.Count <= 5);
            if (rewards.Count > 5)
            {
                ScrollView_LoopListView.UpdateList<RewardView, CommItemWithName>(this, rewardViews, OnSetData);
            }
        }
        public void ShowTipContent(string content)
        {
            tips.gameObject.SetActive(true);
            tips.text = content;
        }
        protected override void OnShow()
        {
            AudioPlayer.enabled = !disableAudio;
            tips.gameObject.SetActive(false);
        }

        protected override void OnHide()
        {
            Currewards = null;
            foreach (var item in commItems)
            {
                item.Dispose();
            }
            commItems.Clear();
            commRewards.Clear();
            commRewardViews.Clear();
            petInfos.Clear();
            disableAudio = false;
            AudioPlayer.enabled = false;
            HideAction?.Invoke();
            HideAction = null;
        }
        public void DisableAudioPlayer()
        {
            AudioPlayer.enabled = false;
        }
        public static CommGetView Invoke(IList<Reward> rewards)
        {
            if (rewards == null || rewards.Count == 0) return null;
            var msgbox = GameDocument.Instance.UIManager.ShowUI<CommGetView>();
            List<RewardView> rewardList = new List<RewardView>();
            foreach (var item in rewards)
            {
                rewardList.Add(new RewardView(item));
            }
            msgbox.InitParam(rewardList);
            return msgbox;
        }

        public static CommGetView Invoke(List<List<int>> rewards)
        {
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var cfg in rewards)
            {
                RewardView reward = new RewardView(cfg);
                rewardViews.Add(reward);
            }
            return Invoke(rewardViews);
        }
        public static CommGetView Invoke(List<RewardView> rewardViews)
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<UIPoolView>();
            if (view == null || view.UIState == EnumViewState.Disposed)
            {
                Debug.LogError("获取失败，UIPoolView还未准备好，调用时机是否正确？");
                return null;
            }
            var msgbox = GameDocument.Instance.UIManager.ShowUI<CommGetView>();
            msgbox.InitParam(rewardViews);
            return msgbox;
        }
        public static void DisableAudio()
        {
            disableAudio = true;
        }



        private void OnSetData(CommItemWithName item)
        {
            item.SetDecorator(needShowDecorator != null && needShowDecorator.Contains(item.data));
        }

        List<RewardView> needShowDecorator;
        public void SetDecorator(List<RewardView> needShowItems)
        {
            needShowDecorator = needShowItems;
            if (Currewards != null)
            {
                if (Currewards.Count <= 5)
                {
                    foreach (var it in commItems)
                    {
                        it.SetDecorator(needShowDecorator.Contains(it.data));
                    }
                }
                else
                {
                    ScrollView_LoopListView.ForEach<CommItemWithName>(this, (it) =>
                    {
                        it.SetDecorator(needShowDecorator.Contains(it.data));
                    });
                }
            }
        }
    }
}

