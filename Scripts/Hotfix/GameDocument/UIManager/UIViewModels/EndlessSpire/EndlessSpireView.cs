using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;
using DG.Tweening;
using FightLogic_Hotfix.Scripts.LogicObject;
using System;
using Excel;

namespace ETHotfix
{
    [UIViewModel("EndlessSpireView", EnumUIType.Page)]
    public partial class EndlessSpireView : UIViewModelBase
    {

        private int tierLvl;
        private bool isDownModelMove = false;
        private bool isTopModelMove = true;

        private Vector3 saveStairs1Pos;
        private Vector3 saveStairs2Pos;

        private Vector3 downModelPos;
        private Vector3 topModelPos;
        private List<RewardView> reswrdView;

        private EndlessSpireManager manager;

        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_EndlessSpire;

        private FightManager fightManager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.EndlessSpireManager;

            fightManager = GameDocument.Instance.FightManager;
            reswrdView = new List<RewardView>();

            goldCurrencyBar.SetType(MoneyType.Gold);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            back_ButtonEx.onClick.Add(() => { this.Hide(); });
            AwardGuide_ButtonEx.onClick.Add(() => { OnAwardClick(); });

            ranking_ButtonEx.onClick.Add(OnClickRank);
            AchiBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<LimitLessAchiView>(); });
            AchiBtn_ButtonEx.gameObject.SetActive(false);       //按钮隐藏了
            UIPoolItem.GetPrfabNameFunc = OnGetPrfabNameFunc;
        }

        private void OnClickRank()
        {
            //GameDocument.Instance.UIManager.ShowUI<RankingListView>();
            UniversalRankView.Invoke(Proto.EnumRankingType.ErtSpire, true);
        }

        private string OnGetPrfabNameFunc(Type arg1, object arg2)
        {
            return GameDocument.Instance.StrImgeLib[manager.EndlessSpireByLv((int)(arg2)).skinprefab];
        }
        public async void PlayeUnLockEffect()
        {

            await 1f;
            UnlockAnimation.gameObject.SetActive(true);
            await 2f;
            UnlockAnimation.gameObject.SetActive(false);
        }
        protected override void OnShow()
        {
            var lvl = PlayerPrefsUtils.GetInt(PlayerPrefsUtils.InEndlessPlayerLvl);
            if (lvl != -1)
            {
                int currentLvl = GameDocument.Instance.PlayerManager.PlayerLv;
                if (GameDocument.Instance.PlayerManager.PlayerLv > lvl)
                {
                    foreach (EndlessSpireConfig it in manager.EndLessSprireDataInfo)
                    {
                        if (it.lvlimit > lvl && currentLvl >= it.lvlimit)
                        {
                            PlayeUnLockEffect();
                            break;
                        }
                    }
                }
            }
            PlayerPrefsUtils.SetInt(PlayerPrefsUtils.InEndlessPlayerLvl, GameDocument.Instance.PlayerManager.PlayerLv);
            manager.ClaimEndlessSpire += OnInitData;
            manager.UpdateSpireLvlAction += Manager_UpdateSpireLvlAction;
            manager.RewardSuccessAction += OnRewardCuccess;
            if (manager.IsDataChange || manager.SaveSpireLv < 0)
            {
                manager.ClaimEndlessSpireInfo();
            }
            else
            {
                if (manager.IsNew)
                {
                    if (manager.SaveSpireLv > 0)
                    {
                        PlayOpenDoor(openDoorTime);
                    }
                }
                else
                {
                    ClaimEndlessSpireLvl(manager.SaveSpireLv);
                }
                ShowAwardGuide();
            }
        }

        private void Manager_UpdateSpireLvlAction()
        {
            if (manager.SaveSpireLv > 0)
            {
                PlayOpenDoor(0);
            }
            ShowAwardGuide();
        }

        protected override void OnHide()
        {
            manager.ClaimEndlessSpire -= OnInitData;
            manager.UpdateSpireLvlAction -= Manager_UpdateSpireLvlAction;
            manager.RewardSuccessAction -= OnRewardCuccess;
            clickMask.gameObject.SetActive(false);
            UnlockAnimation.gameObject.SetActive(false);
        }
        List<EndlessFloorItemData> endlessFloorItemDatas = new List<EndlessFloorItemData>();
        public void OnInitData()
        {
            ClaimEndlessSpireLvl(manager.SaveSpireLv);
            ShowAwardGuide();
        }
        /// <summary>
        /// 最多多显示的数量
        /// </summary>
        public int maxShowIndex = 10;
        float offsetScroll = 142f;
        /// <summary>
        /// 初始化无尽尖塔界面数据
        /// </summary>
        /// <param name="maxLvl"></param>
        public void ClaimEndlessSpireLvl(int currentLvl)
        {
            endlessFloorItemDatas.Clear();
            int maxLevel = Mathf.Min((currentLvl + maxShowIndex), manager.GetMaxLvl());
            for (int i = 1; i <= maxLevel; i++)
            {
                EndlessFloorItemData item = new EndlessFloorItemData() { floorIndex = i, selfIndex = currentLvl + 1 };
                endlessFloorItemDatas.Add(item);
            }
            LoopList_LoopListView.UpdateList<EndlessFloorItemData, EndlessFloorItemLoader>(this, endlessFloorItemDatas);
            LoopList_LoopListView.MovePanelToItemIndex(currentLvl, offsetScroll);
        }
        float openDoorTime = 3.5f;
        float moveDuration = 0.5f;
        public async void PlayOpenDoor(float time)
        {
            manager.IsNew = false;
            RectTransform itemRect = LoopList_ScrollRect.content.GetChild(0).transform as RectTransform;

            clickMask.gameObject.SetActive(true);
            ClaimEndlessSpireLvl(manager.SaveSpireLv);
            LoopList_LoopListView.MovePanelToItemIndex(manager.SaveSpireLv - 1, offsetScroll);

            LoopList_LoopListView.ForEach<EndlessFloorItemLoader>(this, (it) =>
            {
                it.PlayOpenDoor(manager.SaveSpireLv);
            });

            await time;
            clickMask.gameObject.SetActive(false);
            LoopList_ScrollRect.content.DOLocalMoveY(LoopList_ScrollRect.content.transform.localPosition.y - itemRect.sizeDelta.y, moveDuration);
        }

        #region 无尽成就神器引导提示
        private void ShowAwardGuide()
        {
            LLA_StepData CurrentStep = GameDocument.Instance.LimitLessAchiManager.GetCurrentStep(manager.SaveSpireLv);
            if (CurrentStep == null)
            {
                // AwardGuide_ButtonEx.gameObject.SetActive(false);
                AwardGuidePro_Image.gameObject.SetActive(false);
            }
            else
            {
                // ShowAwardGuide(CurrentStep);
                manager.OnShowRewardGuide?.Invoke(CurrentStep);
            }
        }

        private void ShowAwardGuide(LLA_StepData CurrentStep)
        {
            //如果当前阶段最后的奖励已经领取，显示下一阶段
            if (CurrentStep.FinalNode.State == LLA_StepData.NodeState.Claimed)
            {
                LLA_StepData NextStep = GameDocument.Instance.LimitLessAchiManager.GetNextStep(CurrentStep);
                if (NextStep == null)
                {
                    //没有下一阶段，已经是最后
                    NextGet.SetActive(false);
                    RewardNode.gameObject.SetActive(false);
                    AwardGuide_ButtonEx.gameObject.SetActive(true);
                    CommItem_Relic.SetData(CurrentStep.FinalNode.RewardList[0]);
                }
                else
                {
                    ShowAwardGuide(NextStep);
                }
            }
            else
            {
                //先获取之前所有阶段的数据
                List<LLA_StepData> prveStepList = new List<LLA_StepData>();
                prveStepList.Add(CurrentStep);
                while (true)
                {
                    var _step = GameDocument.Instance.LimitLessAchiManager.GetLastStep(prveStepList[0]);
                    if (_step == null)
                    {
                        break;
                    }
                    else
                    {
                        prveStepList.Insert(0, _step);
                    }
                }

                AwardGuide_ButtonEx.gameObject.SetActive(true);
                CommItem_Relic.SetData(CurrentStep.FinalNode.RewardList[0]);
                //之前层是否有奖励可以领取
                bool cangetaward = prveStepList.FindAll(s => { return s.FinalNode.State == LLA_StepData.NodeState.Claimable || s.StepNodeList.FindAll(x => { return x.State == LLA_StepData.NodeState.Claimable; }).Count > 0; }).Count > 0;
                if (cangetaward)
                {
                    NextGet.SetActive(false);
                    RewardNode.gameObject.SetActive(true);
                }
                else
                {
                    RewardNode.gameObject.SetActive(false);
                    NextGet.SetActive(true);
                    var nextnode = CurrentStep.FinalNode;
                    foreach (var item in CurrentStep.StepNodeList)
                    {
                        if (item.LayerCount > manager.SaveSpireLv && item.State == LLA_StepData.NodeState.NotClaimable)
                        {
                            nextnode = item;
                            break;
                        }
                    }
                    TextEx_Next.text = string.Format(GameDocument.Instance.StrLib[8203], nextnode.LayerCount - manager.SaveSpireLv);
                    CommItem_Chip.SetData(nextnode.RewardList[0]);
                }
            }
        }

        private void OnAwardClick()
        {
            GameDocument.Instance.UIManager.ShowUI<LimitLessAchiView>();
        }

        private void OnRewardCuccess()
        {
            ShowAwardGuide();
        }
        #endregion
    }
}