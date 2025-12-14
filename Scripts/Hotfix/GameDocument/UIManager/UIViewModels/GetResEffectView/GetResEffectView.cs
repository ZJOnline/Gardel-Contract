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
using DG.Tweening;

namespace ETHotfix
{
    [UIViewModel("GetResEffectView", EnumUIType.Window)]
    public partial class GetResEffectView : UIViewModelBase
    {
        public override bool Topmonst => true;
        List<ResGetItem> resGetItems = new List<ResGetItem>();
        List<RewardView> rewardViews = new List<RewardView>();
        float delayTime = 0.35f;
        UnityEngine.Transform resItemTransParent;
        private List<ResGetItem> activateList = new List<ResGetItem>();
        protected override void OnAwake()
        {
            Mask.Alpha = 0;
            Mask.Visible = false;
            resItemTransParent = resItemParent.transform;
        }
        protected override void OnShow()
        {
            foreach (var it in ResGetItems_ResGetItem)
            {
                it.Hide();
            }
        }
        public static void Invok(List<Reward> rewards)
        {
            if (rewards == null || rewards.Count == 0) return;

            List<RewardView> rewardList = new List<RewardView>();
            foreach (var item in rewards)
            {
                var rewardView = new RewardView(item);
                if (rewardView.IsMistTreasureBox)
                {
                    AudioManager.PlaySound(56);
                }
                rewardList.Add(rewardView);
            }
            GameDocument.Instance.UIManager.ShowUI<GetResEffectView>().StartAnimation(rewardList);
        }
        public async void StartAnimation(List<RewardView> rewardViews)
        {
            AudioManager.PlaySound(8);
            this.rewardViews = rewardViews;
            foreach (var item in activateList)
            {
                item.Hide();
                item.StopAnimation();
            }
            activateList.Clear();
            for (int i = 0; i < rewardViews.Count; i++)
            {
                if (TransObjUtil.IsGameObjectNull(gameObject))
                {
                    return;
                }
                if (i >= ResGetItems_ResGetItem.Count)
                {
                    ResGetItems_ResGetItem.Add(CreateChildController<ResGetItem>("ResGetItem", resItemTransParent));
                }
                ResGetItems_ResGetItem[i].SetInfo(rewardViews[i]);
                ResGetItems_ResGetItem[i].transform.SetSiblingIndex(rewardViews.Count - i - 1);
                ResGetItems_ResGetItem[i].Show();
                ResGetItems_ResGetItem[i].PlayAnimation();
                activateList.Add(ResGetItems_ResGetItem[i]);
                await delayTime;
            }
        }


        //void OnUpdate()
        //{
        //    if (Input.GetKeyDown(KeyCode.A))
        //    {
        //        StartAnimation(rewardViews);
        //    }
        //}
    }
}