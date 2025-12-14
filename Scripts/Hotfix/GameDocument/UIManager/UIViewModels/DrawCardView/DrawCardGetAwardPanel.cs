using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using Excel;
using ETHotfix.Proto;
using System.Linq;

namespace ETHotfix
{

    /// <summary>
    /// 
    /// </summary>
    public class DrawCardFragment
    {
        List<int> newFragments = new List<int>();
        Dictionary<int, bool> IsNewPetDic = new Dictionary<int, bool>();
        Dictionary<int, int> fragmentCount = new Dictionary<int, int>();
        public void Init(List<Reward> rewards)
        {
            newFragments.Clear();
            IsNewPetDic.Clear();
            fragmentCount.Clear();
            for (int i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                bool isNew = false;
                if ((!newFragments.Contains(reward.Id)) && GameDocument.Instance.PetMapManager.HasNotCollectedPet(reward.Id))//图鉴里没有
                {
                    PetFragmentConfig config = GameDocument.Instance.PetViewManager.PetDebrisFindById(reward.Id);
                    var petframent = GameDocument.Instance.PetViewManager.PetDebrisInfoDic.FirstOrDefault((s) => s.Value.petDebrisConfig.id == reward.Id).Value;

                    int bagCount = petframent == null ? 0 : petframent.petDebrisProto.Number;

                    if (bagCount < config.amount)//背包里有可以合成的宠物则不需要显示
                    {
                        int lastCount = fragmentCount.ContainsKey(reward.Id) ? fragmentCount[reward.Id] : 0;
                        int currentCount = reward.Count;
                        int sumCount = config.amount;

                        if ((bagCount + lastCount + currentCount >= sumCount) && (!newFragments.Contains(reward.Id)))//背包数量加上当前抽卡数量大于等于融合数量，并且本次抽卡前面没有该宠物
                        {
                            isNew = true;
                            newFragments.Add(reward.Id);
                        }
                        if (lastCount > 0)
                        {
                            fragmentCount[reward.Id] += currentCount;
                        }
                        else
                        {
                            fragmentCount[reward.Id] = currentCount;
                        }
                    }
                }
                IsNewPetDic.Add(i, isNew);
            }
        }
        /// <summary>
        /// 是否是可以合成新的宠物
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public bool IsCompNewPet(int index)
        {
            return IsNewPetDic[index];
        }
    }
    public class DrawCardGetAwardPanel : UIControllerBase
    {
        [UIFieldInit("BackBtn")]
        public Button BackBtn;
        [UIFieldInit("Operation")]
        GameObject Operation;
        [UIFieldInit("showAwardPanel")]
        public GameObject showAwardPanel;
        [UIFieldInit("showAwardPanel")]
        public Animation showAwardAniamtion;
        [UIFieldInit("tenConsumDiamond")]
        public ConsumeBar tenConsumDiamond;
        [UIFieldInit("tenConsumItem")]
        public ConsumeBar tenConsumItem;
        [UIFieldInit("oneConsum")]
        public ConsumeBar oneConsum;
        [UIFieldInit("tenBtn")]
        public Button tenBtn;
        [UIFieldInit("oneBtn")]
        public Button oneBtn;
        [UIFieldInit("awards")]
        public GameObject awards;
        [UIFieldInit("awardItems")]
        public List<NormalCardAwardItem> awardItems;
        [UIFieldInit("oneAwardItem")]
        NormalCardAwardItem oneAwardItem;
        [UIFieldInit("showAwardOkBtn")]
        ButtonEx showAwardOkBtn;
        [UIFieldInit("currencyBars")]
        GameObject currencyBars_ContentSizeFitter;
        [UIFieldInit("paritles")]
        Transform paritles;
        ParticleSystem[] particleSystems;
        public string onceClipName = "ui_chouka_yici";
        public string tenClipName = "ui_chouka_shilci";

        public List<NormalCardAwardItem> needShowAwardItems = new List<NormalCardAwardItem>();
        public float interval = 0f;
        bool isPlaying = false;
        private ThatCardManager manager;
        Coroutine coroutine;
        DrawCardType cardType;
        float animationTime = 1f;
        List<CurrecyBar> currecyBarItems;
        /// <summary>
        /// 每个卡牌在动画上出现的时机 （注意改动画后要改这个）
        /// </summary>
        public List<int> animationFrame = new List<int> { 17, 29, 38, 46, 56, 66, 76, 83, 91, 99 };
        public static Action OpenAction;
        public static Action CloseAction;
        DrawCardFragment newFragment = new DrawCardFragment();
        protected override void OnAwake()
        {
            currecyBarItems = new List<CurrecyBar>();
            manager = GameDocument.Instance.ThatCardManager;

            foreach (CurrecyBar it in currecyBarItems)
            {
                it.Hide();
            }
            int i = 0;
            foreach (var it in manager.drawCardConfig.showres)
            {
                CurrecyBar bar = null;
                if (currecyBarItems.Count > i)
                {
                    bar = currecyBarItems[i];
                }
                else
                {
                    bar = CreateChildController<CurrecyBar>(AssetList.CurrencyBar, currencyBars_ContentSizeFitter.transform);
                    currecyBarItems.Add(bar);
                }
                bar.Show();
                bar.SetType((MoneyType)it[0], null, it[1]);
                i++;
            }
            showAwardOkBtn.onClick.Add(() =>
            {
                ClosePanle();
            });
            BackBtn.onClick.Add(() =>
            {
                ClosePanle();
            });
            oneBtn.onClick.Add(OnClickOne);
            tenBtn.onClick.Add(OnClickTen);
            foreach (NormalCardAwardItem item in awardItems)
            {
                item.ClickAction = OnClickItem;
            }
            oneAwardItem.ClickAction = OnClickItem;
            showAwardAniamtion.AddAnimationEventUtil();
            showAwardAniamtion.AddClipPlayEnd(showAwardAniamtion.GetClip(onceClipName), OnPlayEnd);
            int s = 0;
            foreach (var it in animationFrame)
            {
                showAwardAniamtion.AddClipByFrameEvent(showAwardAniamtion.GetClip(tenClipName), it, (s++).ToString(), OnTenAnimation);
            }
            particleSystems = paritles.GetComponentsInChildren<ParticleSystem>();
        }

        private void OnTenAnimation(string clipName, string arg2)
        {
            int index = int.Parse(arg2);
            int frame = animationFrame[index];
            if (needShowAwardItems.Count > index)
            {
                needShowAwardItems[index].PlaySound();
            }
            else
            {
                isPlaying = false;
                EnableClickItem();
                return;
            }
            if (needShowAwardItems[index].rewardView.Quality >= ThatCardManager.NeedShowQuilty)
            {
                bool isNewPet = newFragment.IsCompNewPet(index);
                if (isNewPet)
                {
                    PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(needShowAwardItems[index].rewardView.Id);
                    if (petFragment != null)
                    {
                        PetBriefIinformation view = GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>();
                        view.SetInfo(petFragment.petid);
                        PauseAniamtion();
                        view.HideAction += OnPetInfoHide;
                    }
                }
            }
            if (needShowAwardItems.Count == index + 1)//最后一个退出
            {
                isPlaying = false;
                EnableClickItem();
                return;
            }
        }


        public void OnPlayEnd(string clipName)
        {
            isPlaying = false;
            oneAwardItem.PlaySound();
            EnableClickItem();
        }
        private void OnClickOne()
        {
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
            }
        }

        private void OnClickTen()
        {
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

        protected override void OnShow()
        {
            showAwardPanel.SetActive(false);
            RefreshView();
            manager.drawNoramlCard += OnDragNoraml;
            manager.drawFriendShipCard += OnDrawFriendShipCard;
        }



        protected override void OnHide()
        {
            manager.drawNoramlCard -= OnDragNoraml;
            manager.drawFriendShipCard -= OnDrawFriendShipCard;

            StopAnimation();
            PetBriefIinformation view = GameDocument.Instance.UIManager.GetUIViewModel<PetBriefIinformation>();
            if (view != null)
            {
                view.HideAction -= OnPetInfoHide;
            }
        }

        private async void OnDrawFriendShipCard(List<Reward> rewards)
        {
            cardType = DrawCardType.FriendDraw;
            ShowPanel();
            PlayAnimation(rewards);
        }

        public void ClosePanle()
        {
            showAwardPanel.SetActive(false);
            StopAnimation();
            CloseAction?.Invoke();
        }
        public void ShowPanel()
        {
            showAwardPanel.SetActive(true);
            OpenAction?.Invoke();
            RefreshView();
        }
        private void OnDragNoraml(List<Reward> rewards)
        {
            cardType = DrawCardType.NormalDraw;
            ShowPanel();
            PlayAnimation(rewards);
        }
        public void StopAnimation()
        {
            if (isPlaying)
            {
                foreach (var it in needShowAwardItems)
                {
                    it.StopAnimation();
                }
                needShowAwardItems.Clear();
                if (coroutine != null)
                    StopCoroutine(coroutine);
                isPlaying = false;
                EnableClickItem();
            }
        }
        public void PlayAnimation(List<Reward> rewards)
        {
            isPlaying = true;
            EnableClickItem();
            needShowAwardItems.Clear();
            Operation.gameObject.SetActive(false);
            newFragment.Init(rewards);
            if (rewards.Count == 1)
            {
                oneAwardItem.SetReward(rewards[0], newFragment.IsCompNewPet(0));
                needShowAwardItems.Add(oneAwardItem);
                showAwardAniamtion.clip = showAwardAniamtion.GetClip(onceClipName);
            }
            else
            {
                showAwardAniamtion.clip = showAwardAniamtion.GetClip(tenClipName);
                List<Reward> list = rewards;
                for (int i = 0; i < list.Count; i++)
                {
                    awardItems[i].SetReward(list[i], newFragment.IsCompNewPet(i));
                    needShowAwardItems.Add(awardItems[i]);
                }
            }
            showAwardAniamtion.Play();
        }
        public void EnableClickItem()
        {
            foreach (NormalCardAwardItem item in awardItems)
            {
                item.EnableClick(!isPlaying);
            }
            Operation.gameObject.SetActive(true);
        }


        private void OnPetInfoHide(PetBriefIinformation view)
        {
            view.HideAction -= OnPetInfoHide;
            ContinuePlay();
        }
        public void PauseAniamtion()
        {
            showAwardAniamtion.PausePlay();
            foreach (ParticleSystem p in particleSystems)
            {
                if (p.isPlaying)
                {
                    p.Pause();
                }
            }
        }
        public void ContinuePlay()
        {
            showAwardAniamtion.ContinuePlay();
            foreach (ParticleSystem p in particleSystems)
            {
                if (p.isPaused)
                {
                    p.Play();
                }
            }
        }

        void RefreshView()
        {
            awards.SetActive(false);
            oneAwardItem.Hide();
            switch (cardType)
            {
                case DrawCardType.FriendDraw:
                    oneConsum.Show();
                    oneConsum.SetCfgInfo(manager.drawCardConfig.frienddrawcardconsume);
                    tenConsumItem.Show();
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
    }
}

