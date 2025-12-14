using ETHotfix.GameManager;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WishWellView_PetWishSelector : UIControllerBase
    {
        [UIFieldInit("wishBtn")]
        public Button WishBtn;
        [UIFieldInit("wishBtnTxt")]
        public Text WishBtnTxt;
        [UIFieldInit("claimBtn")]
        public Button ClaimBtn;
        [UIFieldInit("claimBtnTxt")]
        public Text ClaimBtnTxt;
        [UIFieldInit("consumeBar")]
        public ConsumeBar CostUI;
        [UIFieldInit("PetInfoPanel")]
        public GameObject PetInfoPanel;
        [UIFieldInit("dragRegion")]
        public SimpleRaycast DragRegion;
        [UIFieldInit("PetDes")]
        public Text PetDesTxt;
        [UIFieldInit("PetName")]
        public Text PetNameTxt;
        [UIFieldInit("PetModelClickerList")]
        public List<ClickListener> ClickListenerList;
        [UIFieldInit("TipContent")]
        public Text TipContent;
        [UIFieldInit("WishTimeTips")]
        public GameObject WishTimeTips;

        private WishWellScene m_scene;
        private WishFSM UIFSM;
        private WishData wishData;
        private UnitUIModel m_currentSelectModel;
        private GPCommon.Timer updateTimer;

        private UnitUIModel CurrentSelectModel
        {
            get => m_currentSelectModel;
            set
            {
                if (m_currentSelectModel == value) return;
                m_currentSelectModel = value;

                UpdateSelectModelUI();
            }
        }

        protected override void OnAwake()
        {
            DragRegion.AddListener(EventTriggerType.Drag, OnDrag);
            DragRegion.AddListener(EventTriggerType.EndDrag, OnDragEnd);
            WishBtn.onClick.Add(OnClickWish);
            ClaimBtn.onClick.Add(OnClickClaim);
        }

        private void OnDragEnd(BaseEventData obj)
        {
            m_scene.DragEnd();
        }

        private async void OnClickClaim()
        {
            if (wishData.NeedRemedySelectWish && CurrentSelectModel != null)
            {
                RewardView selectReward = null;
                foreach (var reward in wishData.WishOptions)
                {
                    if (reward.Id == CurrentSelectModel.LogicUIModel.SpineId)
                    {
                        selectReward = reward;
                        break;
                    }
                }

                if (wishData.NeedRemedyClaim)
                {
                    if (!ResUtil.TryUseResNotShowTip((int)wishData.Price_RemedyClaim.Type, wishData.Price_RemedyClaim.Id, wishData.Price_RemedyClaim.Num))
                    {
                        return;
                    }
                }

                if (await WishConfirmView.ConfirmWish(selectReward, wishData.NeedRemedySelectWish ? wishData.Price_RemedyOption : null))
                {
                    if (await wishData.BeginClaim(selectReward))
                    {
                        UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                    }
                }

            }
            else
            {
                if (await wishData.BeginClaim())
                {
                    UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                }
            }
        }

        private async void OnClickWish()
        {
            foreach (var reward in wishData.WishOptions)
            {
                if (wishData.NeedRemedySelectWish)
                {
                    if (!ResUtil.TryUseResNotShowTip((int)wishData.Price_RemedyOption.Type, wishData.Price_RemedyOption.Id, wishData.Price_RemedyOption.Num))
                    {
                        return;
                    }
                }

                if (reward.Id == CurrentSelectModel.LogicUIModel.SpineId)
                {
                    if (await WishConfirmView.ConfirmWish(reward, wishData.NeedRemedySelectWish ? wishData.Price_RemedyOption : null))
                    {
                        if (wishData.NeedRemedySelectWish)
                        {
                            if (await wishData.BeginClaim(reward))
                            {
                                UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                            }
                        }
                        else
                        {
                            if (await wishData.BeginSelectWish(reward))
                            {
                                UIFSM.State = WishFSM.CalcCurrentWish(wishData);
                            }
                        }
                        return;
                    }
                }
            }
        }

        private void OnDrag(BaseEventData obj)
        {
            m_scene.OnDrag();

            CurrentSelectModel = m_scene.FrontPetModel;
        }

        public void SetData(WishData wish, WishWellScene scene)
        {
            m_scene = scene;
            wishData = wish;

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
            CurrentSelectModel = m_scene.FrontPetModel;
            m_scene.OnClickPetModel = M_scene_OnClickPetModel;
        }

        private void M_scene_OnClickPetModel(UnitUIModel obj)
        {
            var infoView = GameDocument.Instance.UIManager.GetUIViewModel<PetBriefIinformation>();
            if (infoView != null && infoView.UIState == EnumViewState.Shown) return;

            if (CurrentSelectModel == obj)
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(obj.LogicUIModel.SpineId);
            }
            else
            {
                m_scene.FrontPetModel = obj;
                CurrentSelectModel = m_scene.FrontPetModel;
                OnDragEnd(null);
            }
        }

        private async ETTask UIFSM_OnStateExit(UIStateEnum state, UIStateEnum newState)
        {
            if (state == UIStateEnum.WaitSelectWish)
            {
                m_scene.PlayFrontPetEffect();
                var targetWishUI = GameDocument.Instance.UIManager.GetUIViewModel<WishWellView>().GetWishBarItemByWishData(wishData);
                var targetPos = targetWishUI.gameObject.transform.position;
                var flyEff = CreateUIEffect(UIEffectloader.ui_xuyuanchi_fly, gameObject.transform.parent);
                flyEff.gameObject.transform.position = ClaimBtn.gameObject.transform.position;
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
            }

            if (newState == UIStateEnum.Claimed)
            {
                CommGetView.Invoke(new List<RewardView> { wishData.CurrentSelectView });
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
                    PetInfoPanel.SetActiveEx(false);
                    m_scene.HidePet();
                    CostUI.gameObject.SetActiveEx(false);
                    break;
                case UIStateEnum.WaitClaim:
                    WishTimeTips.SetActiveEx(false);
                    WishBtn.gameObject.SetActiveEx(false);
                    ClaimBtn.gameObject.SetActiveEx(true);
                    ClaimBtn.interactable = true;
                    ClaimBtnTxt.text = GameDocument.Instance.StrLib[wishData.NeedRemedyClaim ? 3467 : 205];
                    PetInfoPanel.SetActiveEx(true);
                    m_scene.SetPet(NonBattleObjectManager.Instance.CreateBrightZModel(wishData.CurrentSelectView.Id));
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
                        }
                        else
                        {
                            UIFSM.State = UIStateEnum.WaitClaim;
                        }
                    };
                    updateAction.Invoke();
                    updateTimer = GPCommon.Timer.EndlessRepeat(1, updateAction);
                    PetInfoPanel.SetActiveEx(true);
                    m_scene.SetPet(NonBattleObjectManager.Instance.CreateBrightZModel(wishData.CurrentSelectView.Id));
                    CostUI.gameObject.SetActiveEx(false);
                    break;
                case UIStateEnum.WaitSelectWish:
                    WishTimeTips.SetActiveEx(false);
                    WishBtn.gameObject.SetActiveEx(true);
                    WishBtnTxt.text = GameDocument.Instance.StrLib[wishData.NeedRemedySelectWish ? 3467 : 3466];
                    WishBtn.interactable = true;
                    ClaimBtn.gameObject.SetActiveEx(false);
                    UnitUIModel[] temp = new UnitUIModel[wishData.WishOptions.Count];
                    for (int i = 0; i < wishData.WishOptions.Count; i++)
                    {
                        temp[i] = NonBattleObjectManager.Instance.CreateBrightZModel(wishData.WishOptions[i].Id);
                    }
                    PetInfoPanel.SetActiveEx(true);
                    m_scene.SetPet(temp);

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
                    UnitUIModel[] temp2 = new UnitUIModel[wishData.WishOptions.Count];
                    for (int i = 0; i < wishData.WishOptions.Count; i++)
                    {
                        temp2[i] = NonBattleObjectManager.Instance.CreateBrightZModel(wishData.WishOptions[i].Id);
                    }
                    PetInfoPanel.SetActiveEx(true);
                    m_scene.SetPet(temp2);
                    CostUI.gameObject.SetActiveEx(false);
                    break;
            }

            CurrentSelectModel = m_scene.FrontPetModel;
            GameDocument.Instance.UIManager.GetUIViewModel<WishWellView>().UpdateWishItemUI();

            for (int i = 0; i < ClickListenerList.Count; i++)
            {
                if (m_scene.m_PetModels.Length - 1 >= i)
                {
                    ClickListenerList[i].Track(m_scene.Camera, GameDocument.Instance.UIManager.UICamera, m_scene.m_PetModels[i]);
                    ClickListenerList[i].OnClicked = M_scene_OnClickPetModel;
                }
                else
                {
                    ClickListenerList[i].StopTrack();
                }
            }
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

        private void UpdateSelectModelUI()
        {
            if (m_scene.FrontPetModel == null)
                PetInfoPanel.gameObject.SetActiveEx(false);
            else
            {
                PetInfoPanel.gameObject.SetActiveEx(true);

                var petConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetBaseProperties>()["petid"][CurrentSelectModel.LogicUIModel.SpineId];
                PetDesTxt.text = GameDocument.Instance.StrLib[petConf.sortdes];
                PetNameTxt.text = GameDocument.Instance.StrLib[petConf.petname];
            }

            foreach (var item in ClickListenerList)
            {
                if (item.m_target == m_scene.FrontPetModel)
                {
                    item.transform.SetAsLastSibling();
                    break;
                }
            }
        }
    }
}
