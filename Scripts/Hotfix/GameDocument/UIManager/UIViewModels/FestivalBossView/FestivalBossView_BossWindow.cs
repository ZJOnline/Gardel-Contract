using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FestivalBossView_BossWindow : UIControllerBase
    {
        [UIFieldInit("StageRewardPanel")]
        public ETHotfix.StageRewardPanel StageRewardPanel;
        [UIFieldInit("giveOneBtn")]
        public CImage giveOneBtn_Image;
        [UIFieldInit("giveOneBtn")]
        public ButtonEx giveOneBtn_ButtonEx;
        [UIFieldInit("giveTenBtn")]
        public CImage giveTenBtn_Image;
        [UIFieldInit("giveTenBtn")]
        public ButtonEx giveTenBtn_ButtonEx;
        [UIFieldInit("exRateTip")]
        public GameClass.UI.LocalizationText exRateTip;
        [UIFieldInit("oneConsumeBar")]
        public ETHotfix.ConsumeBar oneConsumeBar_ConsumeBar;
        [UIFieldInit("oneConsumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup oneConsumeBar_HorizontalLayoutGroup;
        [UIFieldInit("oneConsumeBar")]
        public UnityEngine.UI.ContentSizeFitter oneConsumeBar_ContentSizeFitter;
        [UIFieldInit("oneConsumeBar")]
        public SimpleRaycast oneConsumeBar_SimpleRaycast;
        [UIFieldInit("tenConsumeBar")]
        public ETHotfix.ConsumeBar tenConsumeBar_ConsumeBar;
        [UIFieldInit("tenConsumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup tenConsumeBar_HorizontalLayoutGroup;
        [UIFieldInit("tenConsumeBar")]
        public UnityEngine.UI.ContentSizeFitter tenConsumeBar_ContentSizeFitter;
        [UIFieldInit("tenConsumeBar")]
        public SimpleRaycast tenConsumeBar_SimpleRaycast;






        FestivalBossManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.FestivalBossManager;
            StageRewardPanel.Init(manager);
            giveOneBtn_ButtonEx.onClick.Add(OnGiveOne);
            giveTenBtn_ButtonEx.onClick.Add(OnGiveTen);
        }



        private void OnGiveTen()
        {
            manager.ReqFestivalBossPresent(10);
        }

        private void OnGiveOne()
        {
            manager.ReqFestivalBossPresent(1);
        }

        protected override void OnShow()
        {
            manager.UpdateViewAction += RefreshView;
            oneConsumeBar_ConsumeBar.SetRewardView(new RewardView(manager.Info.PresentConsume.RewardType, manager.Info.PresentConsume.Id, manager.Info.PresentConsume.Count), true, true);
            tenConsumeBar_ConsumeBar.SetRewardView(new RewardView(manager.Info.PresentConsume.RewardType, manager.Info.PresentConsume.Id, manager.Info.PresentConsume.Count * 10), true, true);
            SetBossInfo();
            RefreshView();
        }
        protected override void OnHide()
        {
            manager.UpdateViewAction -= RefreshView;
        }
        /// <summary>
        ///bossœ‡πÿ…Ë÷√
        /// </summary>
        private void SetBossInfo()
        {
            exRateTip.text = manager.ExScoreRateTip;
        }

        void RefreshView()
        {
            StageRewardPanel.UpdateView();
        }
    }
}
