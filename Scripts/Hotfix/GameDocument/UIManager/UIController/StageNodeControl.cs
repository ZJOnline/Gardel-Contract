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
    /// 阶段数据
    /// </summary>
    public interface IStagePoint : IPoint
    {
        /// <summary>
        /// 领取奖励传入的参数
        /// </summary>
        int Index { get; }
        /// <summary>
        /// 奖励列表，点开宝箱会提示的奖励
        /// </summary>
        IList<Reward> Rewards { get; }
    }
    /// <summary>
    /// 阶段管理接口
    /// </summary>
    public interface IStageAgent
    {
        /// <summary>
        /// 已经领取的进度宝箱
        /// </summary>
        IList<int> ClaimedProgress { get; }
        /// <summary>
        /// 当前点数
        /// </summary>
        int CurrentProgress { get; }
        ETTask<bool> ReqClaimStageReward(int index);
        List<IStagePoint> Points { get; }
        System.Action UpdateViewAction { get; set; }
        void ShowAwardsAndUpdate(IStagePoint point);
    }
    /// <summary>
    /// 阶段接口控件，使用该控件需要将阶段管理实现ISatgeAgent接口，以及该节点数据接口IStagePoint
    /// </summary>
    public class StageNodeControl : UIControllerBase, IUIPool<IStagePoint>
    {
        bool canGetAward;
        bool hasGetAward;
        const string normalAnimation = "ui_ttcz_baoxiang_01";
        const string canGetAwardAnimation = "ui_ttcz_baoxiang_02";
        const string openAnimation = "ui_ttcz_baoxiang_03";

        [UIFieldInit("normalEffect")]
        public UnityEngine.Animation normalEffect;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;
        [UIFieldInit("baoxiang_kai")]
        public UnityEngine.UI.Image baoxiang_kai;
        [UIFieldInit("baoxiang_guan")]
        public UnityEngine.UI.Image baoxiang_guan_Image;
        [UIFieldInit("baoxiang_guan")]
        public UnityEngine.Animation baoxiang_guan_Animation;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("btn")]
        public SimpleRaycast btn_SimpleRaycast;


        public System.Action<IStagePoint> ShowAwardAndRefreshViewAction;
        IStageAgent manager;
        IStagePoint data;
        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();
        public List<string> m_openBoxSprits = new List<string> { UISpriteLoader.Item._icon_baoxiang5_k, UISpriteLoader.Item._icon_baoxiang1_k,
        UISpriteLoader.Item._icon_baoxiang2_k,UISpriteLoader.Item._icon_baoxiang3_k,UISpriteLoader.Item._icon_baoxiang4_k};
        public List<string> m_closeBoxSprits = new List<string> { UISpriteLoader.Item._icon_baoxiang5, UISpriteLoader.Item._icon_baoxiang1,
        UISpriteLoader.Item._icon_baoxiang2,UISpriteLoader.Item._icon_baoxiang3,UISpriteLoader.Item._icon_baoxiang4};

        bool isShowEffect = false;
        float effectTime = 0.2f;
        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(OnClick);
        }
        protected override void OnShow()
        {
            isSending = false;
        }
        protected override void OnHide()
        {
        }
        private async void OnClick()
        {
            if (canGetAward)
            {
                ReqGetAward();
            }
            else
            {
                TreasureChestFloatTipView.PopTreasureChest(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0, null);
            }
        }

        bool isSending = false;
        public async void ReqGetAward()
        {
            if (isSending)
                return;
            isSending = true;
            bool isSucess = await manager.ReqClaimStageReward(data.Index);
            if (isSucess)
            {
                normalEffect.Play(openAnimation);
                await effectTime;
                ShowAwardAndRefreshViewAction?.Invoke(data);
            }
            isSending = false;
        }
        public void Init(IStageAgent manager, System.Action<IStagePoint> ShowAwardAndRefreshViewAction, List<string> openBoxSprits = null, List<string> closeBoxSprites = null)
        {
            this.manager = manager;
            this.ShowAwardAndRefreshViewAction = ShowAwardAndRefreshViewAction;
            if (openBoxSprits != null)
            {
                m_openBoxSprits = openBoxSprits;
            }
            if (closeBoxSprites != null)
            {
                m_closeBoxSprits = closeBoxSprites;
            }
            UpdateView();
        }
        public void PoolSetData(IStagePoint data)
        {
            this.data = data;
            TreasureChestShowItemDatas.Clear();

            foreach (var it in data.Rewards)
            {
                TreasureChestShowItemDatas.Add(new TreasureChestShowItemData((int)it.RewardType, it.Id, it.Count, TreasureChestTag.None, it.Count, it.Count));
            }
            if (manager != null)
                UpdateView();
        }
        void UpdateView()
        {
            if (data == null)
                return;
            hasGetAward = false;
            canGetAward = false;
            normalEffect.Stop();
            if (manager.ClaimedProgress.Contains(data.Index))
            {//已领取
                hasGetAward = true;
                normalEffect.StopAnimationInLast(openAnimation);
                baoxiang_guan_Animation.Stop();
                gameObject.name = openAnimation;
            }
            else if (manager.CurrentProgress >= data.Point)
            {//能够领取
                canGetAward = true; ;
                normalEffect.Play(canGetAwardAnimation);
                baoxiang_guan_Animation.Play();
                gameObject.name = canGetAwardAnimation;
            }
            else
            {
                normalEffect.Play(normalAnimation);
                baoxiang_guan_Animation.Stop();
                gameObject.name = normalAnimation;
            }
            LocalText.text = data.Point.ToString();
            string kaiSprite = string.Empty;
            string guanSprite = string.Empty;
            int count = m_openBoxSprits.Count;
            kaiSprite = m_openBoxSprits[data.Index % count];
            guanSprite = m_closeBoxSprits[data.Index % count];
            baoxiang_kai.SetSprite(kaiSprite);
            baoxiang_guan_Image.SetSprite(guanSprite);
        }
    }
}