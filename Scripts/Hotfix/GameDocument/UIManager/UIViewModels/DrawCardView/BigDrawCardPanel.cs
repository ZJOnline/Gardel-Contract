/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/25 14:53:39
* 文件名：BigDrawCardPanel
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    [UIViewModel("BigDrawCardPanel", EnumUIType.Window)]
    public partial class BigDrawCardPanel : UIViewModelBase
    {
        private ThatCardManager manager;
        DrawCardType cardType;
        float animationTime = 1f;
        bool isPlaying = false;
        public string bgAnimationName1 = "ui_chouka_new_bj_01";
        public string bgAnimationName2 = "ui_chouka_new_bj_02";
        DrawCardCount cardCount;
        List<Reward> needShowRewards = new List<Reward>();
        private AncientTempleManager ancientTempleManager;
        private List<int> highQualityPetIndex = new List<int>();
        protected override void OnClickMask()
        {

        }
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ThatCardManager;
            ancientTempleManager = GameDocument.Instance.AncientTempleManager;
            showAwardOkBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            oneBtn_ButtonEx.onClick.Add(OnClickOne);
            tenBtn_ButtonEx.onClick.Add(OnClickTen);
            foreach (var item in cardItems_BigDrawCardItem)
            {
                item.ClickAction = OnClickItem;
                item.PauseAllAnimAction += PauseAllAnim;
                item.CallDetailViewAction += CallDetailView;
            }
            oneCardItem_BigDrawCardItem.ClickAction = OnClickItem;
            oneCardItem_BigDrawCardItem.PauseAllAnimAction += PauseAllAnim;
            oneCardItem_BigDrawCardItem.CallDetailViewAction += CallDetailView;


            oneAnimation_Animation.AddClipPlayEnd(OnOneAnimationEnd);
            tenAnimation.AddClipPlayEnd(OnTenAnimationEnd);

        }


        private void OnTenAnimationEnd(string obj)
        {
            isPlaying = false;
            Operation.gameObject.SetActive(true);
            RefreshView();
        }

        private void OnOneAnimationEnd(string obj)
        {
            isPlaying = false;
            Operation.gameObject.SetActive(true);
            RefreshView();
        }

        private void OnScenceAnimationPlayEnd(string obj)
        {

            Debug.LogError("Play End " + obj);
        }

        private void OnClickOne()
        {
            if (isPlaying)
                return;
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    if (ResUtil.TryUseResNotShowTip(manager.drawCardConfig.frienddrawcardconsume))
                    {
                        manager.ReqFriendShipDrawcard((int)DrawCardCount.One);
                    }
                    break;
                case DrawCardType.NormalDraw:
                    manager.TryDrawCommonCard(DrawCardCount.One);
                    break;
                case DrawCardType.AncientTemple:
                    ancientTempleManager.RequestDrawCard(AncientTempleManager.DrawCount.One);
                    break;
            }
        }

        private void OnClickTen()
        {
            if (isPlaying)
                return;
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    if (ResUtil.TryUseResNotShowTip(manager.drawCardConfig.frienddrawcardconsume[0], manager.drawCardConfig.frienddrawcardconsume[1], (int)DrawCardCount.Ten))
                    {
                        manager.ReqFriendShipDrawcard((int)DrawCardCount.Ten);
                    }
                    break;
                case DrawCardType.NormalDraw:
                    manager.TryDrawCommonCard(DrawCardCount.Ten);
                    break;
                case DrawCardType.AncientTemple:
                    ancientTempleManager.RequestDrawCard(AncientTempleManager.DrawCount.Ten);
                    break;
            }
        }

        private void OnClickItem(int petid)
        {
            if (!isPlaying)
            {
                PetBriefIinformation view = GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>();
                view.SetInfo(petid);
            }
        }

        private void PauseAllAnim()
        {
            if (cardCount == DrawCardCount.Ten)
            {
                tenAnimation.PausePlay();
                // foreach (var item in cardItems_BigDrawCardItem)
                // {
                //     item.glowAnimation.PausePlay();
                // }

                PauseItemAnim();

            }
            else if (cardCount == DrawCardCount.One)
            {
                oneAnimation_Animation.PausePlay();
            }
        }

        private void CallDetailView(int petID)
        {
            PetBriefIinformation view = GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>();
            view.SetInfo(petID);
            view.HideAction += ContinuePlay;
        }

        private void ContinuePlay(PetBriefIinformation view)
        {
            view.HideAction -= ContinuePlay;

            if (cardCount == DrawCardCount.Ten)
            {
                tenAnimation.ContinuePlay();
                foreach (var item in cardItems_BigDrawCardItem)
                {
                    item.glowAnimation.ContinuePlay();
                }
                // PauseItemAnim();
            }
            else if (cardCount == DrawCardCount.One)
            {
                oneAnimation_Animation.ContinuePlay();
            }
        }

        /// <summary>
        /// 停止高质量魔灵后面卡牌的glow动画
        /// </summary>
        private void PauseItemAnim()
        {
            if (highQualityPetIndex.Count > 0)
            {
                int lastPetIndex = highQualityPetIndex.First();
                for (int i = lastPetIndex - 1; i >= 0; --i)
                {
                    cardItems_BigDrawCardItem[i].glowAnimation.PausePlay();
                }
                highQualityPetIndex.Remove(lastPetIndex);
            }

        }

        protected override void OnShow()
        {
            RefreshView();
            manager.drawNoramlCard += OnDragNoraml;
            manager.drawFriendShipCard += OnDrawFriendShipCard;
            ancientTempleManager.DrawCardHandle += OnDrawAncientTemple;
        }



        protected override void OnHide()
        {
            manager.drawNoramlCard -= OnDragNoraml;
            manager.drawFriendShipCard -= OnDrawFriendShipCard;
            ancientTempleManager.DrawCardHandle -= OnDrawAncientTemple;
            PetBriefIinformation view = GameDocument.Instance.UIManager.GetUIViewModel<PetBriefIinformation>();
            if (view != null)
            {
                view.HideAction -= ContinuePlay;
            }
        }

        public void OnDrawFriendShipCard(List<Reward> rewards)
        {
            cardType = DrawCardType.FriendDraw;
            PlayAnimation(rewards, cardType, true);
        }

        public void OnDragNoraml(List<Reward> rewards)
        {
            cardType = DrawCardType.NormalDraw;
            PlayAnimation(rewards, cardType, true);
        }

        public void OnDrawAncientTemple(List<Reward> rewards)
        {
            cardType = DrawCardType.AncientTemple;
            PlayAnimation(rewards, cardType, true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rewards"></param>
        /// <param name="cardType"></param>
        /// <param name="isInPanel">是否在抽卡view里抽卡</param>
        public void PlayAnimation(List<Reward> rewards, DrawCardType cardType, bool isInPanel)
        {
            AudioManager.PlaySound(500020);
            isPlaying = true;
            Operation.gameObject.SetActive(false);
            drawTen.gameObject.SetActive(false);
            drawOne.gameObject.SetActive(false);
            scence.gameObject.SetActive(false);
            this.cardType = cardType;
            needShowRewards = rewards;
            cardCount = rewards.Count == 1 ? DrawCardCount.One : DrawCardCount.Ten;
            if (isInPanel)
            {
                bg.Play(bgAnimationName2);
            }
            else
            {
                bg.Play(bgAnimationName1);
            }

            switch (cardCount)
            {
                case DrawCardCount.One:
                    drawOne.gameObject.SetActive(true);
                    scence.gameObject.SetActive(true);
                    scenceAnimation.Play();
                    oneAnimation_Animation.Play();
                    oneCardItem_BigDrawCardItem.SetReward(needShowRewards[0]);
                    break;
                case DrawCardCount.Ten:
                    scence.gameObject.SetActive(true);
                    scenceAnimation.Play();
                    highQualityPetIndex.Clear();
                    for (int i = 9; i >= 0; i--)
                    {
                        if (needShowRewards.Count != 10)
                        {
                            Debug.LogError($"十连抽返回的卡片数量为 {needShowRewards.Count}");
                        }
                        cardItems_BigDrawCardItem[i].SetReward(needShowRewards[9 - i]);
                        if (cardItems_BigDrawCardItem[i].isHighQuality && cardItems_BigDrawCardItem[i].isTotal)
                        {
                            highQualityPetIndex.Add(i);
                        }
                    }
                    // PauseItemAnim();
                    drawTen.gameObject.SetActive(true);
                    tenAnimation.Play();
                    break;
                default:
                    break;
            }

        }
        public void EnableClickItem()
        {
            Operation.gameObject.SetActive(true);
        }


        void RefreshView()
        {
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    oneConsum_ConsumeBar.Show();
                    oneConsum_ConsumeBar.SetCfgInfo(manager.drawCardConfig.frienddrawcardconsume);
                    tenConsumItem_ConsumeBar.Show();
                    tenConsumItem_ConsumeBar.SetItemInfo(manager.drawCardConfig.frienddrawcardconsume[1], manager.drawCardConfig.frienddrawcardconsume[2] * 10);
                    tenConsumDiamond_ConsumeBar.Hide();
                    break;
                case DrawCardType.NormalDraw:
                    var res1 = manager.GetDrawNormalNeedResCount(DrawCardCount.One);
                    var res2 = manager.GetDrawNormalNeedResCount(DrawCardCount.Ten);
                    if (res1.ItemCount > 0)
                    {
                        oneConsum_ConsumeBar.SetItemInfo(manager.drawCardConfig.commomdrawcardconsumeitem, res1.ItemCount);
                    }
                    else
                    {
                        oneConsum_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, res1.ReplaceResCount);
                    }

                    if (res2.ItemCount > 0)
                    {
                        tenConsumItem_ConsumeBar.Show();
                        tenConsumItem_ConsumeBar.SetItemInfo(manager.drawCardConfig.commomdrawcardconsumeitem, res2.ItemCount);
                    }
                    else
                    {
                        tenConsumItem_ConsumeBar.Hide();
                    }
                    if (res2.ReplaceResCount > 0)
                    {
                        tenConsumDiamond_ConsumeBar.Show();
                        tenConsumDiamond_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, res2.ReplaceResCount);
                    }
                    else
                    {
                        tenConsumDiamond_ConsumeBar.Hide();
                    }
                    break;
                case DrawCardType.AncientTemple:
                    ResUtil.NeedRes resDrawOnce = ancientTempleManager.GetResNeedCount(AncientTempleManager.DrawCount.One);
                    ResUtil.NeedRes resDrawTen = ancientTempleManager.GetResNeedCount(AncientTempleManager.DrawCount.Ten);
                    //单抽道具足够，显示道具，否则显示需要的代替资源与数量
                    if (resDrawOnce.ItemCount > 0)
                    {
                        oneConsum_ConsumeBar.SetItemInfo(ancientTempleManager.activityPool.othercost1[1], resDrawOnce.ItemCount);
                    }
                    else
                    {
                        oneConsum_ConsumeBar.SetMoneyInfo(MoneyType.Coupon, resDrawOnce.ReplaceResCount);
                    }

                    //十连道具充足，显示道具，否则隐藏并显示代替资源
                    if (resDrawTen.ItemCount > 0)
                    {
                        tenConsumItem_ConsumeBar.Show();
                        tenConsumItem_ConsumeBar.SetItemInfo(ancientTempleManager.activityPool.othercost10[1], resDrawTen.ItemCount);
                    }
                    else
                    {
                        tenConsumItem_ConsumeBar.Hide();
                    }

                    //十连资源充足则显示，否则隐藏，此时会改为显示道具
                    if (resDrawTen.ReplaceResCount > 0)
                    {
                        tenConsumDiamond_ConsumeBar.Show();
                        tenConsumDiamond_ConsumeBar.SetMoneyInfo(MoneyType.Coupon, resDrawTen.ReplaceResCount);
                    }
                    else
                    {
                        tenConsumDiamond_ConsumeBar.Hide();
                    }

                    break;
            }
        }

    }
}