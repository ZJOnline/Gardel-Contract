using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using Excel;
using DG.Tweening;
using System.Linq;

namespace ETHotfix
{
    public class SuperDrawPanel : UIControllerBase
    {
        [UIFieldInit("awardPool")]
        public GameObject awardPool;
        [UIFieldInit("emptyPool")]
        public GameObject emptyPool;
        [UIFieldInit("startPoolAnimation")]
        public Animation startPoolAnimation;
        [UIFieldInit("startBtn")]
        public ButtonEx startBtn;
        [UIFieldInit("BackBtn")]
        public Button BackBtn;
        [UIFieldInit("showCardPanel")]
        public GameObject showCardPanel;
        [UIFieldInit("highContinueBtn")]
        public Button highContinueBtn;
        [UIFieldInit("giveupBtn")]
        public Button giveupBtn;
        [UIFieldInit("awards")]
        public GameObject awards;
        [UIFieldInit("coConsumeBar")]
        public ConsumeBar coConsumeBar;
        [UIFieldInit("awards")]
        public List<DrawCardAwardItem> cardItems;
        [UIFieldInit("awardsAnimation")]
        public Animation awardsAnimation;
        [UIFieldInit("awardsAnimation1")]
        public GameObject awardsAnimation1;
        [UIFieldInit("contrlMask")]
        public GameObject contrlMask;
        [UIFieldInit("currencyBars")]
        GameObject currencyBars_ContentSizeFitter;
        [UIFieldInit("btns")]
        GameObject btns;
        [UIFieldInit("endPoolItem")]
        public UnityEngine.GameObject endPoolItem;
        [UIFieldInit("highContinue")]
        public UnityEngine.GameObject highContinue;
        [UIFieldInit("exitPoolBtn")]
        public ButtonEx exitPoolBtn;

        private ThatCardManager manager;
        bool isEffectEnd = true;
        List<CurrecyBar> currecyBarItems;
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
                    bar = CreateChildController<CurrecyBar>("CurrencyBar", currencyBars_ContentSizeFitter.transform);
                    currecyBarItems.Add(bar);
                }
                bar.Show();
                bar.SetType((MoneyType)it[0], null, it[1]);
                i++;
            }
            highContinueBtn.onClick.Add(() => { if (isEffectEnd) manager.TryDrawHighCard(); });
            giveupBtn.onClick.Add(() =>
            {
                if (isEffectEnd)
                {
                    bool isAllGet = true;
                    foreach (var it in manager.HighPools)
                    {
                        if (!it.Owend)
                        {
                            isAllGet = false;
                        }
                    }
                    if (!isAllGet)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1179], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            manager.ReqAbandonHighPool();
                    });
                    }
                    else
                    {
                        manager.ReqAbandonHighPool();
                    }
                }
            });
            BackBtn.onClick.Add(() => { ExitView(); });
            exitPoolBtn.onClick.Add(() => { ExitView(); });
            startBtn.onClick.Add(() => manager.ReqResetHighCardPool());
            AnimationEventUtil eventUtil = awardsAnimation.AddAnimationEventUtil();
            eventUtil.PlayeEnd = OnPlayEnd;
            awardsAnimation.clip.AddPlayEndEvent();
            startPoolAnimation.AddClipPlayEnd(startPoolAnimation.clip, ShowStartPoolEnd);
        }

        private bool IsGetAllAward()
        {
            return manager.HighPools.FirstOrDefault((s) => !s.Owend) == null;
        }

        void ExitView()
        {
            showCardPanel.SetActive(false);
            if (IsGetAllAward())//全部放弃完了
            {//如果全部放弃，退出则会放放弃消息
                manager.ReqAbandonHighPool();
            }
        }
        public void ShowPanle()
        {
            showCardPanel.SetActive(true);
            RefreshView();
        }

        protected override void OnShow()
        {
            isEffectEnd = true;
            contrlMask.SetActive(false);
            showCardPanel.SetActive(false);
            manager.DrawHighCardAction += OnDrawHighCard;
            manager.AbandonHighPoolAction += Manager_AbandonHighPoolAction;
            manager.EnsurehighdrawAction += Manager_EnsurehighdrawAction;
            RefreshView();
            if (GameDocument.Instance.PlayerManager.Diamond < manager.GetCurrentDiamondConsume())
            {
                GameDocument.Instance.TimeLimitGiftManager.TriggerTimeLimitGift();
            }
        }
        DrawHighCardConfig getDrawHighCardConfig;
        private void Manager_EnsurehighdrawAction(bool arg1, int index)
        {
            if (getDrawHighCardConfig == null)
                return;
            if (arg1)
            {//获得奖励

                bool isShowInfo = false;
                if (getDrawHighCardConfig.quality >= ThatCardManager.NeedShowQuilty)
                {
                    if (isNewPet)//召唤到新英雄
                    {
                        CommGetView.DisableAudio();
                        isShowInfo = true;
                        //AudioManager.PlaySound(47);
                    }
                    else
                    {//召唤到高级英雄

                        CommGetView.DisableAudio();
                        //AudioManager.PlaySound(46);
                    }
                }

                if (!isShowInfo)
                {
                    CommGetView.Invoke(new List<List<int>> { getDrawHighCardConfig.rewards });
                }
                else
                {
                    PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(currentGetAwardItem.petReward.Id);
                    if (petFragment != null)
                    {
                        PetBriefIinformation view = GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>();
                        view.SetInfo(petFragment.petid);
                    }
                }
                giveupBtn.gameObject.SetActive(false);
                highContinue.gameObject.SetActive(false);
                endPoolItem.gameObject.SetActive(true);
                currentGetAwardItem.ShowGetImage();
            }
            else
            {
                currentGetAwardItem.IsAlreadyOwned = true;
                currentGetAwardItem.HideAllState();
                if (IsGetAllAward())//全部放弃完了
                {
                    giveupBtn.gameObject.SetActive(true);
                    highContinue.gameObject.SetActive(false);
                    endPoolItem.gameObject.SetActive(true);
                }
            }
            coConsumeBar.SetMoneyInfo(MoneyType.Diamond, manager.GetCurrentDiamondConsume());

        }

        protected override void OnHide()
        {
            manager.DrawHighCardAction -= OnDrawHighCard;
            manager.AbandonHighPoolAction -= Manager_AbandonHighPoolAction;
            manager.EnsurehighdrawAction -= Manager_EnsurehighdrawAction;
            awardsAnimation.Stop();
            awardsAnimation1.SetActive(false);
            RestView();
        }

        private void Manager_AbandonHighPoolAction()
        {
            showCardPanel.SetActive(false);
        }

        void RestView()
        {
            isEffectEnd = true;
            contrlMask.SetActive(false);
            awardsAnimation.StopAnimationInFirst();
            awardsAnimation1.SetActive(false);
        }
        /// <summary>
        /// 显示初始化动画(人物出来的动画)
        /// </summary>
        public async void ShowStartPoolAnimation()
        {
            giveupBtn.gameObject.SetActive(true);
            highContinue.gameObject.SetActive(true);
            endPoolItem.gameObject.SetActive(false);

            ShowPanle();
            emptyPool.SetActive(true);
            awardPool.SetActive(false);
            startBtn.gameObject.SetActive(false);
            startPoolAnimation.Play();
            AudioManager.PlaySound(138);
            await startPoolAnimation.clip.length;//防止动画卡住进程
            startBtn.gameObject.SetActive(true);
        }
        public void ShowStartPoolEnd(string clipName)
        {
            startBtn.gameObject.SetActive(true);
        }
        //显示生产卡牌动画
        public void PlayShowAnimation(bool isFirst)
        {
            ShowPanle();
            emptyPool.SetActive(false);
            awardPool.SetActive(true);
            awardsAnimation.gameObject.SetActive(true);
            ShowCardFlyEffect(isFirst);
        }
        bool isTest = false;
        public void HideTest()
        {
            isTest = false;
        }
        public void InvokeTest()
        {
            isTest = true;
            PlayShowAnimation(true);
        }
        private void RefreshView()
        {
            foreach (var it in cardItems)
            {
                it.HideChoesEffect();
            }
            coConsumeBar.SetMoneyInfo(MoneyType.Diamond, manager.GetCurrentDiamondConsume());
            RefreshBtns();
        }
        public void RefreshBtns()
        {
            if (cardItems != null)
            {
                if ((manager.HighPools != null) && (manager.HighPools.Where((it) => it.Owend).Count() < cardItems.Count))
                {
                    highContinueBtn.interactable = true;
                    coConsumeBar.Show();
                }
                else
                {
                    highContinueBtn.interactable = false;
                    coConsumeBar.Hide();
                }
            }
        }
        public void UpadteList()
        {
            if (cardItems != null)
            {
                int i = 0;
                foreach (var it in manager.HighPools)
                {
                    if (cardItems.Count > i)
                        cardItems[i].SetInfo(it);
                    i++;
                }
            }
            else
            {
                cardItems = new List<DrawCardAwardItem>();
                foreach (var it in manager.HighPools)
                {
                    DrawCardAwardItem item = CreateChildController<DrawCardAwardItem>("DrawCardAwardItem", awards.transform);
                    item.SetInfo(it);
                    cardItems.Add(item);
                }
            }
        }


        /// <summary>
        /// 获取当前需要展示的特效的卡，老虎机效果
        /// </summary>
        /// <returns></returns>
        public List<DrawCardAwardItem> GetCurrentShowEefects()
        {
            List<DrawCardAwardItem> cacheHighAwards = new List<DrawCardAwardItem>();
            foreach (var award in cardItems)
            {
                if (award.Id == manager.CurrentGainHighCfgId || !award.IsAlreadyOwned)
                {
                    cacheHighAwards.Add(award); ;
                }
            }
            return cacheHighAwards;
        }
        bool isNewPet = false;
        private void OnDrawHighCard()
        {//播放奖励动画
            ShowPanle();
            awardsAnimation.gameObject.SetActive(true);
            var item = cardItems.FirstOrDefault((it) => it.Id == manager.CurrentGainHighCfgId);
            item.IsAlreadyOwned = false;
            isNewPet = GameDocument.Instance.PetViewManager.IsCompoundNewPet(item.petReward.Id);
            PlayEffect();
        }
        public void ShowAwardPanel()
        {
            if (IsGetAllAward())
            {
                highContinue.gameObject.SetActive(false);
                endPoolItem.gameObject.SetActive(true);
            }
            else
            {
                highContinue.gameObject.SetActive(true);
                endPoolItem.gameObject.SetActive(false);
            }
            giveupBtn.gameObject.SetActive(true);

            ShowPanle();
            awardsAnimation.gameObject.SetActive(true);
            awardsAnimation.StopAnimationInLast();
            // Debug.Log("awardsAnimation is playing " + awardsAnimation.isPlaying);
            awardsAnimation1.SetActive(false);
            emptyPool.SetActive(false);
            awardPool.SetActive(true);
            startBtn.gameObject.SetActive(false);
            UpadteList();
            if (manager.CurrentGainHighCfgId != 0)
            {
                DrawHighCardConfig drawHighCardConfig = manager.GetDrawHighCardConfig(manager.CurrentGainHighCfgId);

                if (manager.curHighDrawTimes >= 9)
                {
                    RewardMessageBox.Invoke(GameDocument.Instance.StrLib[1795], new List<RewardView>() { new RewardView(drawHighCardConfig.rewards) }, MessageBox.MessageBoxStyleFlag.BTN_OK, string.Empty, (s) =>
                    {
                        GameDocument.Instance.ThatCardManager.ReqEnsurehighdrawresult(s == MessageBox.MessageBoxStyleFlag.BTN_OK);
                    }, null, null, false, null, string.Empty);
                }
                else
                {
                    RewardMessageBox.Invoke(GameDocument.Instance.StrLib[1795], new List<RewardView>() { new RewardView(drawHighCardConfig.rewards) }, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, string.Format(GameDocument.Instance.StrLib[1796], manager.GetNextDiamondConsume()), (s) =>
                    {
                        GameDocument.Instance.ThatCardManager.ReqEnsurehighdrawresult(s == MessageBox.MessageBoxStyleFlag.BTN_OK);
                    }, null, null, false, null, GameDocument.Instance.StrLib[532]);
                }

                currentGetAwardItem = cardItems.FirstOrDefault((s) => s.Id == manager.CurrentGainHighCfgId);
                if (currentGetAwardItem != null)
                {
                    getDrawHighCardConfig = drawHighCardConfig;
                    currentGetAwardItem.ShowEffect();
                    currentGetAwardItem.IsAlreadyOwned = false;
                }
            }
        }

        Dictionary<int, bool> NewPet = new Dictionary<int, bool>();
        DrawCardAwardItem currentGetAwardItem;
        /// <summary>
        /// 播放特效
        /// </summary>
        private void PlayEffect()
        {
            List<DrawCardAwardItem> highDrawCards = GetCurrentShowEefects();

            int endIndex = highDrawCards.FindIndexEx((it) => it.Id == manager.CurrentGainHighCfgId);
            if (endIndex < 0)
            {
                currentGetAwardItem = null;
                Debug.Log("未找到 manager.GainHighCfgId:" + manager.CurrentGainHighCfgId);
                return;
            }
            currentGetAwardItem = highDrawCards[endIndex];
            isEffectEnd = false;
            contrlMask.SetActive(true);
            LaoHuJiEffectUtils.PlayEffect(endIndex, highDrawCards, async (it) =>
            {
                DrawHighCardConfig drawHighCardConfig = manager.GetDrawHighCardConfig(it.Id);
                await it.ShowGetAwardEffect();
                if (highDrawCards.Count == 1)
                {
                    it.ChoesItem(false);
                }
                //it.IsAlreadyOwned = true;

                if (manager.curHighDrawTimes >= 9)
                {
                    RewardMessageBox.Invoke(GameDocument.Instance.StrLib[1795], new List<RewardView>() { new RewardView(drawHighCardConfig.rewards) }, MessageBox.MessageBoxStyleFlag.BTN_OK, string.Empty, (s) =>
                    {
                        GameDocument.Instance.ThatCardManager.ReqEnsurehighdrawresult(s == MessageBox.MessageBoxStyleFlag.BTN_OK);
                    }, null, null, false, null, string.Empty);
                }
                else
                {
                    RewardMessageBox.Invoke(GameDocument.Instance.StrLib[1795], new List<RewardView>() { new RewardView(drawHighCardConfig.rewards) }, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, string.Format(GameDocument.Instance.StrLib[1796], manager.GetNextDiamondConsume()), (s) =>
                    {
                        GameDocument.Instance.ThatCardManager.ReqEnsurehighdrawresult(s == MessageBox.MessageBoxStyleFlag.BTN_OK);
                    }, null, null, false, null, GameDocument.Instance.StrLib[532]);
                }

                getDrawHighCardConfig = drawHighCardConfig;
                isEffectEnd = true;
                contrlMask.SetActive(false);
            }, (it) =>
            {
                AudioManager.PlaySound(137);
            });
        }
        /// <summary>
        /// 是否是第一次播放动画
        /// </summary>
        /// <param name="showAllAnimation"></param>
        public void ShowCardFlyEffect(bool isFirst)
        {
            if (!isFirst)
            {
                awardsAnimation.StopAnimationInLast();
                Debug.Log("awardsAnimation is playing " + awardsAnimation.isPlaying);
                awardsAnimation1.SetActive(false);
            }
            else
            {
                contrlMask.SetActive(true);
                UpadteList();
                btns.SetActive(false);
                awardsAnimation1.SetActive(true);
                Debug.Log("ShowCardFlyEffect awardsAnimation =>" + awardsAnimation.isPlaying);
                if (awardsAnimation.isPlaying)
                {
                    awardsAnimation.Stop();
                }
                awardsAnimation.Play();
                AwardsAnimationPlayeEnd();
                AudioManager.PlaySound(136);
            }
        }
        /// <summary>
        /// 一道保险（由于动画有时会出现不播放的情况，防止卡死界面）
        /// </summary>
        public async void AwardsAnimationPlayeEnd()
        {
            await (awardsAnimation.clip.length + 0.55f);
            if (contrlMask.gameObject.activeSelf)
            {
                Debug.LogError("动画播放失败！！！");
                awardsAnimation.StopAnimationInLast();
                OnPlayEnd(null);
            }
        }
        private void OnPlayEnd(string clipName)
        {
            contrlMask.SetActive(false);
            UpadteList();
            btns.SetActive(true);
            if (isTest)
            {
                //测试动画不播放bug代码
                PlayShowAnimation(true);
            }
        }
    }
}

