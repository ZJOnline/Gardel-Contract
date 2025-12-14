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
    /// <summary>
    /// 抽卡类型
    /// </summary>
    public enum DrawCardType
    {
        /// <summary>
        /// 友情抽卡
        /// </summary>
        FriendDraw,
        /// <summary>
        /// 高级抽卡
        /// </summary>
        NormalDraw,
        /// <summary>
        /// 远古召唤
        /// </summary>
        HighDraw,
        /// <summary>
        /// 上古神庙
        /// </summary>
        AncientTemple
    }
    public partial class DrawCardSummonItem : UIControllerBase
    {
        [UIFieldInit("effect")]
        GameObject effect;
        [UIFieldInit("animation")]
        public Spine.Unity.SkeletonGraphic animation;
        [UIFieldInit("oneBtn")]
        public Button oneBtn;
        [UIFieldInit("tenBtn")]
        public Button tenBtn;
        [UIFieldInit("oneConsum")]
        public ConsumeBar oneConsum;
        [UIFieldInit("tenConsumDiamond")]
        public ConsumeBar tenConsumDiamond;
        [UIFieldInit("tenConsumItem")]
        public ConsumeBar tenConsumItem;
        [UIFieldInit("btns")]
        public DOTweenAnimation btnsAnimation;

        [UISerializable]
        int type;
        DrawCardType cardType;
        [UISerializable]
        float animationTime = 1f;
        [UISerializable]
        float effectShowTime = 0.2f;
        ThatCardManager manager;
        public Action StartEffectAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ThatCardManager;
            SetType((DrawCardType)type);
            oneBtn.onClick.Add(OneDraw);
            tenBtn.onClick.Add(TenDraw);

        }
        Coroutine coroutine;
        public void SetType(DrawCardType drawCardType)
        {
            cardType = drawCardType;
        }
        private void TenDraw()
        {
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    if (ResUtil.TryUseResNotShowTip(manager.drawCardConfig.frienddrawcardconsume[0], manager.drawCardConfig.frienddrawcardconsume[1], (int)DrawCardCount.Ten))
                    {
                        PlayAnimation(DrawCardCount.Ten);
                    }
                    break;
                case DrawCardType.NormalDraw:
                    TryNormalDraw(DrawCardCount.Ten);
                    break;
            }

        }
        private void OneDraw()
        {

            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    if (ResUtil.TryUseResNotShowTip(manager.drawCardConfig.frienddrawcardconsume))
                    {
                        PlayAnimation(DrawCardCount.One);
                    }
                    break;
                case DrawCardType.NormalDraw:
                    if (manager.IsCountDownFinish)//当免费抽卡倒计时结束，当前抽卡为免费
                    {
                        PlayAnimation(DrawCardCount.One);
                    }
                    else
                    {
                        TryNormalDraw(DrawCardCount.One);
                    }
                    break;
            }
        }
        public void TryNormalDraw(DrawCardCount cardCount)
        {
            if (manager.LocalUseItemFirst)
            {
                long number = GameDocument.Instance.BagManager.GetItemNumber(manager.drawCardConfig.commomdrawcardconsumeitem);
                if (number < (int)cardCount)
                {
                    int needDiamond = (int)(((int)cardCount - number) * manager.drawCardConfig.commondrawcarddiamond * manager.drawCardConfig.drawcommondiamonddiscount / 100f);
                    if (GameDocument.Instance.PlayerManager.Diamond < needDiamond)
                    {
                        ResUtil.TryUseResNotShowTip((int)RewardTypeEnum.RteItem, manager.drawCardConfig.commomdrawcardconsumeitem, (int)cardCount);//物品不足
                        return;
                    }
                }
            }
            else
            {
                if (GameDocument.Instance.PlayerManager.Diamond < ((int)cardCount) * manager.drawCardConfig.commondrawcarddiamond * manager.drawCardConfig.drawcommondiamonddiscount / 100f)
                {
                    ResUtil.DiamondLack();//钻石不足
                    return;
                }
            }

            PlayAnimation(cardCount);
        }
        IEnumerator PlayAnimationTor(DrawCardCount count)
        {
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    AudioManager.PlaySound(139);
                    break;
                case DrawCardType.NormalDraw:
                    AudioManager.PlaySound(140);
                    break;
            }
            animation.AnimationState.SetAnimation(0, "action", false);
            effect.gameObject.SetActive(true);
            yield return new WaitForSeconds(effectShowTime);
            StartEffectAction?.Invoke();
            yield return new WaitForSeconds(animationTime - effectShowTime);
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    manager.ReqFriendShipDrawcard((int)count);
                    break;
                case DrawCardType.NormalDraw:
                    if (manager.IsCountDownFinish && count == DrawCardCount.One)//只有单抽有免费
                    {
                        manager.ReqDrawCommonCard((int)count);
                    }
                    else
                    {
                        manager.TryDrawCommonCard(count);
                    }
                    break;
            }
            yield return new WaitForSeconds(0.1f);//显示特效时间
            effect.gameObject.SetActive(false);
            animation.AnimationState.SetAnimation(0, "idle", true);
        }
        public void PlayAnimation(DrawCardCount count)
        {
            if (coroutine != null)
            {
                StopAnimation();
            }
            coroutine = StartCoroutine(PlayAnimationTor(count));
        }
        public void StopAnimation()
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
        }
        public void RefreshView()
        {
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    oneConsum.SetCfgInfo(manager.drawCardConfig.frienddrawcardconsume);
                    tenConsumItem.SetItemInfo(manager.drawCardConfig.frienddrawcardconsume[1], manager.drawCardConfig.frienddrawcardconsume[2] * 10);
                    tenConsumDiamond.Hide();
                    break;
                case DrawCardType.NormalDraw:
                    var res1 = manager.GetDrawNormalNeedResCount(DrawCardCount.One);
                    var res2 = manager.GetDrawNormalNeedResCount(DrawCardCount.Ten);
                    if (res1.ItemCount > 0)
                    {
                        oneConsum.SetItemInfo(manager.drawCardConfig.commomdrawcardconsumeitem, res1.ItemCount);
                    }
                    else
                    {
                        oneConsum.SetMoneyInfo(MoneyType.Diamond, res1.ReplaceResCount);
                    }

                    if (res2.ItemCount > 0)
                    {
                        tenConsumItem.Show();
                        tenConsumItem.SetItemInfo(manager.drawCardConfig.commomdrawcardconsumeitem, res2.ItemCount);
                    }
                    else
                    {
                        tenConsumItem.Hide();
                    }
                    if (res2.ReplaceResCount > 0)
                    {
                        tenConsumDiamond.Show();
                        tenConsumDiamond.SetMoneyInfo(MoneyType.Diamond, res2.ReplaceResCount);
                    }
                    else
                    {
                        tenConsumDiamond.Hide();
                    }
                    break;
            }
        }
        private void OnOpenAwardPanle()
        {
            btnsAnimation.DOPlay();
        }

        private void OnCloseAwardPanle()
        {
            btnsAnimation.DORewind();
        }


        protected override void OnShow()
        {
            manager.drawFriendShipCard += Manager_drawFriendShipCard;
            manager.drawNoramlCard += Manager_drawNoramlCard;
            manager.InitDrawCardAction += Manager_InitDrawCardAction;
            DrawCardGetAwardPanel.CloseAction += OnCloseAwardPanle;
            DrawCardGetAwardPanel.OpenAction += OnOpenAwardPanle;
            GameDocument.Instance.BagManager.OnBagUpdate += BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
        }

        protected override void OnHide()
        {
            manager.drawFriendShipCard -= Manager_drawFriendShipCard;
            manager.drawNoramlCard -= Manager_drawNoramlCard;
            manager.InitDrawCardAction -= Manager_InitDrawCardAction;
            DrawCardGetAwardPanel.CloseAction -= OnCloseAwardPanle;
            DrawCardGetAwardPanel.OpenAction -= OnOpenAwardPanle;
            GameDocument.Instance.BagManager.OnBagUpdate -= BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= PlayerManager_OnMoneyUpdate;
            StopAnimation();

        }



        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Diamond)
            {
                RefreshView();
            }
        }
        private void BagManager_OnBagUpdate()
        {
            RefreshView();
        }

        private void Manager_InitDrawCardAction()
        {
            RefreshView();
        }

        private void Manager_drawNoramlCard(List<Reward> obj)
        {
            RefreshView();
        }

        private void Manager_drawFriendShipCard(List<Reward> obj)
        {
            RefreshView();
        }
    }
}