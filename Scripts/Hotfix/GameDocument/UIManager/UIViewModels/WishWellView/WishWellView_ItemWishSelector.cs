using ETHotfix.GameManager;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WishWellView_ItemWishSelector : UIControllerBase
    {
        [UIFieldInit("wishBtn")]
        public Button WishBtn;
        [UIFieldInit("wishBtnTxt")]
        public Text WishBtnTxt;
        [UIFieldInit("claimBtn")]
        public Button ClaimBtn;
        [UIFieldInit("claimBtnTxt")]
        public Text ClaimBtnTxt;
        [UIFieldInit("SelectWishNode")]
        public GameObject SelectWishNode;
        [UIFieldInit("SelectItem")]
        public CommItemWithName SelectItem;
        [UIFieldInit("consumeBar")]
        public ConsumeBar CostUI;
        [UIFieldInit("wishItemSelector")]
        public WishView_ItemSelector WishItemSelector;
        [UIFieldInit("wishBoxController")]
        public WishView_BoxController WishBoxController;
        [UIFieldInit("TipContent")]
        public Text TipContent;
        [UIFieldInit("WishTimeTips")]
        public GameObject WishTimeTips;

        private WishWellScene m_scene;
        private WishData wishData;
        private WishFSM UIFSM;
        private GPCommon.Timer updateTimer;

        protected override void OnAwake()
        {
            ClaimBtn.onClick.Add(OnClickClaim);
            WishBtn.onClick.Add(OnClickWish);
        }

        private void OnClickWish()
        {
            if (WishItemSelector.AnimationController.isPlaying) return;

            if (wishData.NeedRemedySelectWish)
            {
                if (!ResUtil.TryUseResNotShowTip((int)wishData.Price_RemedyOption.Type, wishData.Price_RemedyOption.Id, wishData.Price_RemedyOption.Num))
                {
                    return;
                }
            }
            SelectWish(WishItemSelector.CurrentSelect);
        }

        private async void OnClickClaim()
        {
            if (wishData.NeedRemedySelectWish) return;

            if (wishData.NeedRemedyClaim)
            {
                if (!ResUtil.TryUseResNotShowTip((int)wishData.Price_RemedyClaim.Type, wishData.Price_RemedyClaim.Id, wishData.Price_RemedyClaim.Num))
                {
                    return;
                }
            }

            if (await wishData.BeginClaim())
            {
                UIFSM.State = WishFSM.CalcCurrentWish(wishData);
            }
        }

        public async void SelectWish(RewardView selectWish)
        {
            if (await WishConfirmView.ConfirmWish(selectWish, wishData.NeedRemedySelectWish ? wishData.Price_RemedyOption : null))
            {
                if (wishData.NeedRemedySelectWish)
                {
                    if (await wishData.BeginClaim(selectWish))
                    {
                        UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                    }
                }
                else
                {
                    if (await wishData.BeginSelectWish(selectWish))
                    {
                        UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                    }
                }
            }
        }

        public void SetData(WishData wish, WishWellScene scene)
        {
            m_scene = scene;
            wishData = wish;
            m_scene.HidePet();

            var state = WishFSM.CalcCurrentWish(wish);
            if (UIFSM == null)
            {
                UIFSM = new WishFSM(WishFSM.CalcCurrentWish(wish));
                UIFSM.OnStateEnter += UIFSM_OnStateEnter;
                UIFSM.OnStateExit += UIFSM_OnStateExit;
            }
            else
            {
                UIFSM.ResetState(state);
            }
            UIFSM_OnStateEnter(UIFSM.State);
        }

        private async ETTask UIFSM_OnStateExit(UIStateEnum state, UIStateEnum newState)
        {
            if (gameObject == null) return;

            switch (state)
            {
                case UIStateEnum.WaitClaim:
                    WishItemSelector.gameObject.SetActiveEx(false);
                    await WishBoxController.PlayOpenAnimation(false);
                    break;
                case UIStateEnum.WaitSelectWish:
                    WishBoxController.PlayAbsorAnimation();
                    WishItemSelector.PlayAbsorAnimation();

                    var targetWishUI = GameDocument.Instance.UIManager.GetUIViewModel<WishWellView>().GetWishBarItemByWishData(wishData);
                    var targetPos = targetWishUI.gameObject.transform.position;
                    var flyEff = CreateUIEffect(UIEffectloader.ui_xuyuanchi_fly, gameObject.transform.parent);
                    flyEff.gameObject.transform.position = WishItemSelector.CenterItem.gameObject.transform.position;
                    ILDotween.To(() => flyEff.gameObject.transform.position,
                        (pos) =>
                        {
                            flyEff.gameObject.transform.position = pos;
                            var angle = Vector2.SignedAngle(Vector2.right, targetPos - pos);
                            flyEff.gameObject.transform.eulerAngles = new Vector3(0, 0, angle);
                        },
                         targetPos,
                         1f
                    );
                    await 1f;
                    ReleaseUIEffect(flyEff);
                    var hitEff = CreateUIEffect(UIEffectloader.ui_xuyuanchi_hit, gameObject.transform.parent);
                    hitEff.gameObject.transform.position = targetPos;
                    GPCommon.Timer.DelayAction(3f, () => ReleaseUIEffect(hitEff));
                    break;
            }

            if (newState == UIStateEnum.Claimed)
            {
                CommGetView cgv = CommGetView.Invoke(new List<RewardView> { wishData.CurrentSelectView });
                cgv.HideAction = () => { GameDocument.Instance.ActivityManager.action_UpdateView?.Invoke(); };
            }
        }

        private void UIFSM_OnStateEnter(UIStateEnum state)
        {
            if (gameObject == null) return;

            updateTimer.TryKill();

            switch (state)
            {
                case UIStateEnum.Claimed:
                    WishTimeTips.SetActiveEx(false);
                    WishBtn.gameObject.SetActiveEx(false);
                    ClaimBtn.gameObject.SetActiveEx(false);
                    SelectWishNode.SetActiveEx(false);
                    WishItemSelector.gameObject.SetActiveEx(false);
                    WishBoxController.PlayOpenAnimation(true);
                    CostUI.gameObject.SetActiveEx(false);
                    break;
                case UIStateEnum.WaitClaim:
                    WishTimeTips.SetActiveEx(false);
                    WishBtn.gameObject.SetActiveEx(false);
                    ClaimBtn.gameObject.SetActiveEx(true);
                    ClaimBtn.interactable = true;
                    ClaimBtnTxt.text = GameDocument.Instance.StrLib[wishData.NeedRemedyClaim ? 3467 : 205];
                    SelectWishNode.SetActiveEx(true);
                    SelectItem.SetData(wishData.CurrentSelectView);
                    WishItemSelector.gameObject.SetActiveEx(false);
                    WishBoxController.PlayerCloseAnimation(true);
                    WishBoxController.RemainClaimTime.text = GameDocument.Instance.StrLib[205];
                    if (wishData.NeedRemedyClaim)
                    {
                        CostUI.gameObject.SetActiveEx(true);
                        CostUI.SetRewardView(wishData.Price_RemedyClaim);
                    }
                    else
                    {
                        CostUI.gameObject.SetActiveEx(false);
                    }
                    break;
                case UIStateEnum.WaitClaimDay:
                    WishTimeTips.SetActiveEx(true);
                    WishBtn.gameObject.SetActiveEx(false);
                    ClaimBtn.gameObject.SetActiveEx(true);
                    Action updateAction = () =>
                    {
                        if (gameObject == null) return;

                        if (wishData.BeginClaimTime >= CommonTools.ServerTime)
                        {
                            ClaimBtn.interactable = false;
                            var remain = wishData.BeginClaimTime - CommonTools.ServerTime;
                            TipContent.text = string.Format(GameDocument.Instance.StrLib[3469], remain.ToAutoDayOrHMS());
                            WishBoxController.RemainClaimTime.text = TipContent.text;
                        }
                        else
                        {
                            UIFSM.State = UIStateEnum.WaitClaim;
                        }
                    };
                    updateAction.Invoke();
                    updateTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);
                    SelectWishNode.SetActiveEx(true);
                    SelectItem.SetData(wishData.CurrentSelectView);
                    WishItemSelector.gameObject.SetActiveEx(false);
                    WishBoxController.PlayerCloseAnimation(true);
                    CostUI.gameObject.SetActiveEx(false);
                    break;
                case UIStateEnum.WaitSelectWish:
                    WishTimeTips.SetActiveEx(false);
                    WishBtn.gameObject.SetActiveEx(true);
                    WishBtnTxt.text = GameDocument.Instance.StrLib[wishData.NeedRemedySelectWish ? 3467 : 3466];
                    WishBtn.interactable = true;
                    ClaimBtn.gameObject.SetActiveEx(false);
                    SelectWishNode.SetActiveEx(false);
                    WishItemSelector.gameObject.SetActiveEx(true);
                    WishItemSelector.SetCenterItem(wishData.WishOptions[0]);
                    WishItemSelector.SetLeftItem(wishData.WishOptions[1]);
                    WishItemSelector.SetRightItem(wishData.WishOptions[2]);
                    WishItemSelector.ResetState();
                    WishBoxController.PlayerCloseAnimation(true);
                    if (wishData.NeedRemedySelectWish)
                    {
                        CostUI.gameObject.SetActiveEx(true);
                        CostUI.SetRewardView(wishData.Price_RemedyOption);
                    }
                    else
                    {
                        CostUI.gameObject.SetActiveEx(false);
                    }
                    break;
                case UIStateEnum.WaitWishTime:
                    WishTimeTips.SetActiveEx(true);
                    WishBtn.gameObject.SetActiveEx(true);
                    Action updateAction2 = () =>
                    {
                        if (gameObject == null) return;

                        if (wishData.OpenWishTime >= CommonTools.ServerTime)
                        {
                            WishBtn.interactable = false;
                            var remain = wishData.OpenWishTime - CommonTools.ServerTime;
                            TipContent.text = string.Format(GameDocument.Instance.StrLib[3468], remain.ToAutoDayOrHMS());
                        }
                        else
                        {
                            UIFSM.State = UIStateEnum.WaitSelectWish;
                        }
                    };
                    updateAction2.Invoke();
                    updateTimer = GPCommon.Timer.EndlessRepeat(1, updateAction2);
                    ClaimBtn.gameObject.SetActiveEx(false);
                    SelectWishNode.SetActiveEx(false);
                    WishItemSelector.gameObject.SetActiveEx(true);
                    WishItemSelector.SetCenterItem(wishData.WishOptions[0]);
                    WishItemSelector.SetLeftItem(wishData.WishOptions[1]);
                    WishItemSelector.SetRightItem(wishData.WishOptions[2]);
                    WishItemSelector.ResetState();
                    WishBoxController.PlayerCloseAnimation(true);
                    CostUI.gameObject.SetActiveEx(false);
                    break;
            }

            GameDocument.Instance.UIManager.GetUIViewModel<WishWellView>().UpdateWishItemUI();
        }

        protected override void OnHide()
        {
            updateTimer.TryKill();
            updateTimer = null;
        }

        protected override void OnDispose()
        {
            if (UIFSM != null)
            {
                UIFSM.OnStateEnter -= UIFSM_OnStateEnter;
                UIFSM.OnStateExit -= UIFSM_OnStateExit;
            }
        }

    }

    public enum UIStateEnum
    {
        /// <summary> 等待许愿开放时间 </summary>
        WaitWishTime,
        /// <summary> 等待选择愿望 </summary>
        WaitSelectWish,
        /// <summary> 等待领取时间 </summary>
        WaitClaimDay,
        /// <summary> 等待领取奖励 </summary>
        WaitClaim,
        /// <summary> 奖励已领取 </summary>
        Claimed
    }

    public class WishFSM : SimpleFSM<UIStateEnum>
    {
        public WishFSM(UIStateEnum defaultState) : base(defaultState) { }

        public static UIStateEnum CalcCurrentWish(WishData wish)
        {
            if (wish.CurrentSelectView == null && !wish.IsClaimd)
            {
                if (CommonTools.ServerTime < wish.OpenWishTime) return UIStateEnum.WaitWishTime;
                else return UIStateEnum.WaitSelectWish;
            }

            if (wish.CurrentSelectView != null)
            {
                if (wish.IsClaimd) return UIStateEnum.Claimed;
                else if (!wish.IsClaimd)
                {
                    if (CommonTools.ServerTime < wish.BeginClaimTime) return UIStateEnum.WaitClaimDay;
                    else return UIStateEnum.WaitClaim;
                }
            }

            throw new Exception("不可能的状态");
        }
    }
}
