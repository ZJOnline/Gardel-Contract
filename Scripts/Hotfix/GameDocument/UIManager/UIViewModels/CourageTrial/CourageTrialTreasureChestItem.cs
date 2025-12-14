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
    /// <summary>
    /// 宝箱点
    ///// </summary>
    public partial class CourageTrialTreasureChestItem : UIControllerBase
    {
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;
        [UIFieldInit("button")]
        public SimpleRaycast button_SimpleRaycast;
        [UIFieldInit("normalEffect")]
        public UnityEngine.Animation normalEffect;
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast;
        [UIFieldInit("NextArrow")]
        public UnityEngine.UI.Image NextArrow_Image;
        [UIFieldInit("NextArrow")]
        public DG.Tweening.DOTweenAnimation NextArrow_DOTweenAnimation;
        [UIFieldInit("TipPos")]
        public UnityEngine.GameObject TipPos;

        BravePoint data;
        bool canGetAward;
        bool hasGetAward;
        const string normalAnimation = "ui_ttcz_baoxiang_01";
        const string canGetAwardAnimation = "ui_ttcz_baoxiang_02";
        const string openAnimation = "ui_ttcz_baoxiang_03";
        CourageTrialManager manager;
        public event System.Action<BravePoint> ShowAwardAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CourageTrialManager;
            button_ButtonEx.onClick.Add(OnClick);
        }

        bool isShowEffect = false;
        float effectTime = 0.2f;
        bool canShowAwards = false;
        private async void OnClick()
        {
            if (canGetAward)
            {
                ReqGetAward();
            }
            else
            {
                if (canShowAwards)
                {
                    Vector3 screenPos = GameDocument.Instance.UIManager.WorldPosToScreen(TipPos.transform.position);
                    SmallTreasureChestFloatTipView.PopTreasureChest(screenPos, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0);
                }
            }
        }
        bool isSending = false;
        public async void ReqGetAward()
        {
            if (isSending)
                return;
            isSending = true;
            bool isSucess = await manager.RequestBraveClaimPointRewards(data.PointId);
            if (isSucess)
            {
                normalEffect.Play(openAnimation);
                await effectTime;
                ShowAwardAction?.Invoke(data);
            }
            isSending = false;
        }
        protected override void OnShow()
        {
            isSending = false;
            UpdateView();
        }
        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();
        public void Init(BravePoint data)
        {
            this.data = data;
            TreasureChestShowItemDatas.Clear();

            foreach (var it in data.Rewards)
            {
                TreasureChestShowItemDatas.Add(new TreasureChestShowItemData((int)it.RewardType, it.Id, it.Count, TreasureChestTag.None, it.Count, it.Count));
            }
            UpdateView();
        }
        void UpdateView()
        {
            if (data == null)
                return;
            hasGetAward = false;
            canGetAward = false;
            NextArrow_Image.gameObject.SetActive(false);
            canShowAwards = false;
            if (manager.ChallengeProgress.Progress >= data.PointId)
            {//已领取
                hasGetAward = true;
                normalEffect.StopAnimationInLast(openAnimation);
            }
            else if (data.PointId - manager.ChallengeProgress.Progress == 1)
            {//能够领取
                canGetAward = true;
                NextArrow_Image.gameObject.SetActive(true);
                normalEffect.Play(canGetAwardAnimation);
            }
            else
            {
                canShowAwards = true;
                normalEffect.Play(normalAnimation);
            }
            raycast.gameObject.SetActive(canGetAward || canShowAwards);

        }
        protected override void OnHide()
        {
        }
    }
}