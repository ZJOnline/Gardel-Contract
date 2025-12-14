using ETHotfix.GameManager;
using ETModel;
using GameClass;
using GPCommon;
using SuperScrollView;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("FeatView", EnumUIType.Page)]
    public partial class FeatView : UIViewModelBase, ILockPay
    {
        private GPCommon.Timer resetTimer;
        //public GameObjectPool templatePool { get; private set; }
        private FeatInfo featInfo;
        private LoopListViewInitParam initParam;

        protected override void OnAwake()
        {
            //templatePool = GameObjectPool.CreateSetActivePool("bonusTemplate", gameObject.transform, false);
            //BonusItemTemplate.gameObject.SetActiveEx(false);
            initParam = new LoopListViewInitParam();
            initParam.mItemDefaultWithPaddingSize = 105;

            BtnGoMissionView_ButtonEx.onClick.Add(() =>
            {
                if (featInfo != null)
                {
                    if (featInfo.FeatType == 0)
                    {
                        GameDocument.Instance.UIManager.ShowUI<MissionView>();
                    }
                    if (featInfo.FeatType == 1)
                    {
                        TargetManager.GoToView(TargetView.EndlessSpire);
                    }
                    if (featInfo.FeatType == 2)
                    { TargetManager.GoToView(TargetView.Patrol); }
                }

            });

            IconBtn_Unlock_ButtonEx.onClick.Add(OnClickUnlock);
            Btn_Unlock_ButtonEx.onClick.Add(OnClickUnlock);

            //FeatViewBonusItemTemplate.SetActive(false);
            pointNodeTemplate.gameObject.SetActive(false);

            BackBtn_ButtonEx.onClick.Add(Hide);
            LockPay();
        }

        protected override void OnDispose()
        {
            //templatePool.ClearAll();
        }


        private void ChoesAction(object parameter, bool isOn)
        {
            if (isOn)
            {
                if (parameter is FeatInfo mfeatInfo)
                {
                    featInfo = mfeatInfo;
                    GameDocument.Instance.FeatManager.ViewSelectFeatType = mfeatInfo.FeatType;
                }
                UpdateUI();
            }
        }

        protected override void OnShow()
        {
            var FeatInfos = GameDocument.Instance.FeatManager.FeatInfoDic.Values.ToList();
            List<CommToggleData> commToggleDatas = new List<CommToggleData>();
            for (int i = 0; i < FeatInfos.Count; i++)
            {
                commToggleDatas.Add(new CommToggleData() { Name = GameDocument.Instance.StrLib[FeatInfos[i].FeatName], parameter = FeatInfos[i], ToggleGroup = toggleGroup_ToggleGroup, Sprite = FeatInfos[i].Icon });
            }
            toggleGroup_UIControlPool.UpdateList<CommToggleData, FeatViewToggle>(commToggleDatas, (it) =>
            {
                it.SetAction(ChoesAction);
            });
            SelectOneCommToggle();

            Action updateResetTime = () =>
            {
                resetTimeValue_Text.text = featInfo.ResetTime.ToAutoDayOrHMS();
                toggleGroup_UIControlPool.Forech<FeatViewToggle>((it) =>
                {
                    if (it.toggle_CommToggle.parameter is FeatInfo mfeatInfo && mfeatInfo.FeatType == 1)
                    {
                        if(mfeatInfo.ResetTime.TotalSeconds <= 0 && it.gameObject.activeInHierarchy)
                        {
                            GameDocument.Instance.FeatManager.ViewSelectFeatType = 0;
                            SelectOneCommToggle();
                            it.gameObject.SetActive(false);
                        }
                        //it.gameObject.SetActive(mfeatInfo.ResetTime.TotalSeconds > 0);
                        //if (it.toggle_CommToggle.IsOn && it.gameObject.activeSelf == false)
                        //{
                        //    SelectOneCommToggle();
                        //}
                    }
                });
            };
            updateResetTime.Invoke();
            resetTimer = GPCommon.Timer.EndlessRepeat(1, updateResetTime);

            GameDocument.Instance.FeatManager.OnFeatBonusDataChanged += UpdateUI;
        }

        private void SelectOneCommToggle()
        {
            toggleGroup_UIControlPool.Forech<FeatViewToggle>((item) =>
            {
                if (item.toggle_CommToggle.parameter is FeatInfo mfeatInfo && mfeatInfo.FeatType == GameDocument.Instance.FeatManager.ViewSelectFeatType)
                {
                    item.ChoesIt();
                    //ChoesAction(item.toggle_CommToggle.parameter, item.toggle_CommToggle.IsOn);
                }
            });
        }

        private void UpdateUI()
        {
            if (featInfo != null)
            {
                featValue_Text.text = featInfo.CurrentFeatValue.ToString();
                resetTime_LocalizationText.text = GameDocument.Instance.StrLib[featInfo.RestTimeTip];
                introDesTxt.text = GameDocument.Instance.StrLib[featInfo.TipInfo];
                featItemname_LocalizationText.text = GameDocument.Instance.StrLib[featInfo.FeatItemName];
                resetTimeValue_Text.text = featInfo.ResetTime.ToAutoDayOrHMS();
                if (GameDocument.Instance.GameConfig.islockpayment)//屏蔽付费功能
                {
                    IconBtn_Unlock_ButtonEx.gameObject.SetActiveEx(false);
                    UnlockedFlag.gameObject.SetActiveEx(true);
                }
                else
                {
                    if (featInfo.State == FeatManager.EnumFeatServiceState.Normal)
                    {
                        IconBtn_Unlock_ButtonEx.gameObject.SetActiveEx(true);
                        UnlockedFlag.gameObject.SetActiveEx(false);
                    }
                    else
                    {
                        IconBtn_Unlock_ButtonEx.gameObject.SetActiveEx(false);
                        UnlockedFlag.gameObject.SetActiveEx(true);
                    }
                }
                UpdateFeatItemListView();
                _updateProgressBarUI(featInfo.FeatBonusList);
            }
        }

        private List<FeatView_BonusItem> m_runtimeItems = new List<FeatView_BonusItem>();
        private List<FeatView_PointItem> m_runtimePointItems = new List<FeatView_PointItem>();
        private void UpdateFeatItemListView()
        {
            StartCoroutine(IE_UpdateFeatItemListView());
        }
        System.Collections.IEnumerator IE_UpdateFeatItemListView()
        {
            if (featInfo != null)
            {
                LoopListScrollView_LoopListView.gameObject.SetActive(false);
                yield return null;
                var bonusDataList = featInfo.FeatBonusList;
                LoopListScrollView_LoopListView.UpdateList<FeatBonus, FeatView_BonusItemTemplate>(this, bonusDataList, (item) =>
                 {
                     item.action = OnClickUnlock;
                 }, true, initParam);
                yield return null;
                var canClaimFlag = -1;
                var Currpoint = -1;
                FeatBonus featbound;
                for (int i = 0; i < featInfo.FeatBonusList.Count; i++)
                {
                    featbound = featInfo.FeatBonusList[i];
                    if (canClaimFlag == -1 && featbound.State == FeatBonus.EnumState.CanClaim ||
                       canClaimFlag == -1 && featbound.State == FeatBonus.EnumState.ClaimedBasicButExtraBonusUnClaimed)
                    {
                        canClaimFlag = i;
                    }
                    if (Currpoint == -1 && featInfo.CurrentFeatValue <= featbound.FeatTargetValue)
                    {
                        Currpoint = i;
                    }
                    if (canClaimFlag != -1 && canClaimFlag != -1)
                    {
                        break;
                    }
                }
                var index = canClaimFlag > -1 ? canClaimFlag : Currpoint;
                LoopListScrollView_LoopListView.MovePanelToItemIndex(Mathf.Clamp(index, 0, index), 0);
                Debug.Log(LoopListScrollView_LoopListView.ScrollRect.content);
                progress_Image.gameObject.SetActive(bonusDataList.Count > 0);
                for (int i = bonusDataList.Count - 1; i < m_runtimePointItems.Count; i++)
                {
                    m_runtimePointItems[i].gameObject.SetActive(false);
                }
                for (int i = 0; i < bonusDataList.Count; i++)
                {
                    FeatView_PointItem pointUI = null;
                    var bonusItem = featInfo.FeatBonusList[i];
                    if (i < m_runtimePointItems.Count)
                    {
                        pointUI = m_runtimePointItems[i];
                    }
                    else
                    {
                        var go = GameObject.Instantiate(pointNodeTemplate.gameObject, pointNodeTemplate.transform.parent);
                        pointUI = AddMissingController<FeatView_PointItem>(go);
                        m_runtimePointItems.Add(pointUI);
                    }
                    if(i == bonusDataList.Count - 1)
                    {
                        progress_LayoutElement.transform.SetAsLastSibling();
                    }
                    pointUI.gameObject.SetActiveEx(true);
                    pointUI.Flag.SetActiveEx(bonusItem.IsArrivableToClaim);
                }
            }
            LoopListScrollView_LoopListView.gameObject.SetActive(true);
            yield break;
        }

        private void _updateProgressBarUI(List<FeatBonus> bonusDataList)
        {
            if (featInfo != null)
            {
                float stepValue = 0f;
                var currentFeatValue = featInfo.CurrentFeatValue;
                var everyPointStepValue = slider.maxValue / (bonusDataList.Count - 1);
                for (int i = 0; i < bonusDataList.Count; i++)
                {
                    float currentPointFeatValue = bonusDataList[i].FeatTargetValue;
                    float nextPointFeatValue = i < (bonusDataList.Count - 1) ? bonusDataList[i + 1].FeatTargetValue : currentPointFeatValue;

                    if (currentFeatValue < currentPointFeatValue)
                        break;

                    if (currentFeatValue >= nextPointFeatValue)
                        stepValue += everyPointStepValue;
                    else //在两个点之间
                    {
                        float gap = nextPointFeatValue - currentPointFeatValue;
                        float currentGap = currentFeatValue - currentPointFeatValue;
                        stepValue += everyPointStepValue * (currentGap / gap);
                    }
                }

                slider.value = stepValue;
            }
        }

        protected override void OnHide()
        {
            resetTimer.TryKill();
            resetTimer = null;

            GameDocument.Instance.FeatManager.OnFeatBonusDataChanged -= UpdateUI;
        }

        private void OnClickUnlock()
        {
            if (featInfo != null)
            {
                GameDocument.Instance.UIManager.ShowUI<FeatUnlockView>().SetData(featInfo);
            }
        }

        public void LockPay()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)//屏蔽付费功能
            {
                queryBtn_ButtonEx.gameObject.SetActive(false);
            }
        }
    }
}
