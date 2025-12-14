using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using GameClass;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using FightLogic_Hotfix.Scripts.Skill;
using DG.Tweening;
using UnityEngine.EventSystems;
using FightLogic_Hotfix.Scripts.LogicObject;
using ETHotfix.PetUtils;
using Google.Protobuf.Collections;
using Spine;

namespace ETHotfix
{
    [UIViewModel("DrawCardView", EnumUIType.Page)]
    public partial class DrawCardView : UIViewModelBase, IUIUpdator
    {
        private ThatCardManager manager;
        private BagManager bagManager;
        List<CurrecyBar> currecyBarItems;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_DrawCard;
        bool isReqing = false;
        protected override void OnAwake()
        {
            currecyBarItems = new List<CurrecyBar>();
            manager = GameDocument.Instance.ThatCardManager;
            back_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            Btn_Super.onClick.Add(OnSuperDraw);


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

            itemIcon.SetItemSprite(manager.drawCardConfig.commomdrawcardconsumeitem);
            CommToggle_Toggle.onValueChanged.Add(OnChoesUseItem);
            friendSummon.StartEffectAction = OnStartShakeScreenEffect;
            highSummon.StartEffectAction = OnStartShakeScreenEffect;
            //probabilityTipBtn_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<DrawProbabilityDescView>());
            AcitivtyBtn_ButtonEx.onClick.Add(OnClick);
            //guaranteed.gameObject.SetActive(GameDocument.Instance.GameConfig.drawcardguaranteed);
            MapBtn_ButtonEx.onClick.Add(OnMapBtn);
        }

        private async void OnMapBtn()
        {
            if (isReqing)
                return;
            isReqing = true;
            await manager.ReqDrawRateInfo();
            isReqing = false;
            GameDocument.Instance.UIManager.ShowUI<DrawcardMapView>().SetData();
        }

        private void OnClick()
        {
            //跳转到活动
            var activity = GameDocument.Instance.ActivityManager.FindActivtyByTag(ActivityTagEnum.TagDrawCard);
            if (activity != null)
            {
                GameDocument.Instance.ActivityManager.ShowAcitivty(activity);
            }
        }

        /// <summary>
        /// 震频特效
        /// </summary>
        private void OnStartShakeScreenEffect()
        {
            shakeEffect.Shake(0.5f, 0.02f, 6, 6, 0, -1);
        }

        private void OnSuperDraw()
        {
            if (!isEnableSuperBtn)
            {
                GameDocument.Instance.UIManager.ShowUI<NewbeeIntroImage>().SetImage(manager.drawCardConfig.superguideimgs.ToArray());
                return;
            }
            if (manager.HighPools.Count > 0)
            {
                SuperDrawPanel.ShowAwardPanel();
            }
            else
            {
                SuperDrawPanel.ShowStartPoolAnimation();
            }

        }

        private void OnChoesUseItem(bool arg2)
        {
            manager.LocalUseItemFirst = arg2;
            highSummon.RefreshView();
        }
        bool isEnableSuperBtn = false;
        void UpdateView()
        {
            isEnableSuperBtn = (manager.CurExp >= manager.GetCurrentNeedExp()) || (manager.HighPools.Count > 0);
            if (!isEnableSuperBtn)
            {
                superBtnIcon.SetUIGray();
            }
            else
            {
                superBtnIcon.Recovery();
            }
            canGetAwardEffect.gameObject.SetActive(manager.CurExp >= manager.GetCurrentNeedExp());
            canEnterSuper.gameObject.SetActive((manager.CurExp >= manager.GetCurrentNeedExp()) || (manager.HighPools.Count > 0));
            UpdateExpView();
            RefreshMustDrawTime();
        }
        void UpdateExpView()
        {
            progressSlider.value = ((float)manager.CurExp) / manager.GetCurrentNeedExp();
            progressText.text = manager.CurExp + "/" + manager.GetCurrentNeedExp();
        }

        private void RefreshMustDrawTime()
        {
            MinGuaranteeProgressTip.text = string.Format(GameDocument.Instance.StrLib[1677], manager.drawCardConfig.commonmustdrawcount - manager.CommonMustDrawTimes);
            //MinGuaranteeProgressSlider.value = manager.CommonMustDrawTimes / (float)manager.drawCardConfig.commonmustdrawcount;
        }

        protected override void OnShow()
        {
            manager.drawNoramlCard += Manager_drawNoramlCard;
            manager.drawFriendShipCard += OnDrawFriendShipCard;
            manager.RestDrawCardAction += Manager_RestDrawCardAction;
            manager.InitDrawCardAction += Manager_InitDrawCard;
            manager.ExpChange += Manager_ExpChange;
            DrawCardGetAwardPanel.CloseAction += OnCloseAwardPanle;
            DrawCardGetAwardPanel.OpenAction += OnOpenAwardPanle;
            manager.RefreshCommonMustDrawTimeAction += Manager_RefreshCommonMustDrawTimeAction;
            manager.OnCountDownFinish += CountDownFinish;
            manager.OnCountDownStart += CountDownStart;

            manager.ReqClaimDrawCardInfo();//初始化抽奖信息
            spiritAniamtion.AnimationState.SetAnimation(0, "idle", false);
            spiritAniamtion.AnimationState.Complete += AnimationState_End;
            //
            ActivityItem.gameObject.SetActive(GameDocument.Instance.ActivityManager.FindActivtyByTag(ActivityTagEnum.TagDrawCard) != null);
        }

        private void CountDownFinish()
        {
            oneBtnText.text = GameDocument.Instance.StrLib[949];
            oneConsum_ConsumeBar.Hide();
        }

        private void CountDownStart()
        {
            oneBtnText.text = GameDocument.Instance.StrLib[954];
            oneConsum_ConsumeBar.Show();
        }

        int count = 1;
        /// <summary>
        /// 没播放几次播放一次action
        /// </summary>
        int eachCount = 6;
        private void AnimationState_End(TrackEntry trackEntry)
        {
            Debug.Log("playEnd");
            if (count % eachCount == 0)
            {
                count = 1;
                spiritAniamtion.AnimationState.SetAnimation(0, "action", false);
            }
            else
            {
                spiritAniamtion.AnimationState.SetAnimation(0, "idle", false);
            }
            count++;
        }

        private void Manager_RefreshCommonMustDrawTimeAction()
        {
            RefreshMustDrawTime();
        }

        private void Manager_RestDrawCardAction(bool obj)
        {
            UpdateView();
            SuperDrawPanel.PlayShowAnimation(obj);
        }

        private void Manager_ExpChange(int obj)
        {
            UpdateView();
        }

        private void Manager_InitDrawCard()
        {
            CommToggle_Toggle.isOn = manager.LocalUseItemFirst;
            UpdateView();
        }

        protected override void OnHide()
        {
            count = 0;
            isReqing = false;
            manager.drawNoramlCard -= Manager_drawNoramlCard;
            manager.drawFriendShipCard -= OnDrawFriendShipCard;
            manager.InitDrawCardAction -= Manager_InitDrawCard;
            manager.ExpChange -= Manager_ExpChange;
            manager.RestDrawCardAction -= Manager_RestDrawCardAction;
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.DRAWNORAMLCARD_LEAF);
            DrawCardGetAwardPanel.CloseAction -= OnCloseAwardPanle;
            DrawCardGetAwardPanel.OpenAction -= OnOpenAwardPanle;
            manager.RefreshCommonMustDrawTimeAction -= Manager_RefreshCommonMustDrawTimeAction;
            spiritAniamtion.AnimationState.End -= AnimationState_End;
            manager.OnCountDownFinish -= CountDownFinish;
            manager.OnCountDownStart -= CountDownStart;
        }


        private void OnOpenAwardPanle()
        {
            Title.DOPlay();
            shakeEffect.Shake(0.3f, 0.02f, 10, 0, 0, -1);
        }

        private void OnCloseAwardPanle()
        {
            Title.DORewind();
        }

        private void OnDrawFriendShipCard(List<Reward> obj)
        {
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<BigDrawCardPanel>())
            {
                GameDocument.Instance.UIManager.ShowUI<BigDrawCardPanel>().PlayAnimation(obj, DrawCardType.FriendDraw, false);
            }
        }
        private void Manager_drawNoramlCard(List<Reward> obj)
        {
            UpdateView();
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.DRAWNORAMLCARD_LEAF);
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<BigDrawCardPanel>())
            {
                GameDocument.Instance.UIManager.ShowUI<BigDrawCardPanel>().PlayAnimation(obj, DrawCardType.NormalDraw, false);
            }
        }

        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                manager.ReqDrawCommonCard(10);
            }
            //if (Input.GetKeyDown(KeyCode.U))
            //{
            //    SuperDrawPanel.PlayShowAnimation(true);
            //}
            //if (Input.GetKeyDown(KeyCode.D))
            //{
            //    SuperDrawPanel.PlayShowAnimation(false);
            //}
            //if (Input.GetKeyDown(KeyCode.H))
            //{
            //    SuperDrawPanel.HideTest();
            //}
            //if (Input.GetKeyDown(KeyCode.I))
            //{
            //    SuperDrawPanel.InvokeTest();
            //}
        }
    }
}