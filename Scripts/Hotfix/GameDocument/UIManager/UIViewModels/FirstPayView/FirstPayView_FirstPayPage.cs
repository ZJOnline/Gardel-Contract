using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public class FirstPayView_FirstPayPage : UIControllerBase
    {
        [UIFieldInit("InteractNode")]
        public GameObject InteractNode;
        [UIFieldInit("NotInteractNode")]
        public GameObject NotInteractNode;
        [UIFieldInit("RewardsNode")]
        public Transform RewardsNode;
        [UIFieldInit("DayGroupItem")]
        public GameObject DayGroupItem;
        [UIFieldInit("Btn_PayOrClaim")]
        public Button PayOrClaimButton;
        [UIFieldInit("BtnTxt")]
        public Text BtnTxt;

        private FirstPayActivity.Bonus CurrentBonus;
        private bool IsClaimedOver;

        private List<FirstPayView_BonusItem> m_runtimeBonusItemUI = new List<FirstPayView_BonusItem>();

        protected override void OnAwake()
        {
            DayGroupItem.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PlayerManager.RechargeWatch(1, "首冲福利", 1);
            var firstPayActivity = GameDocument.Instance.ActivityManager.FirstPayActivity;
            if (firstPayActivity == null) return;

            UpdateUI();

            firstPayActivity.OnInfoChange += UpdateUI;
        }

        protected override void OnHide()
        {
            var firstPayActivity = GameDocument.Instance.ActivityManager.FirstPayActivity;
            if (firstPayActivity == null) return;
            firstPayActivity.OnInfoChange -= UpdateUI;

            remainClaimTimer?.TryKill();
            remainClaimTimer = null;
        }

        private void UpdateUI()
        {
            var firstPayActivity = GameDocument.Instance.ActivityManager.FirstPayActivity;
            if (firstPayActivity == null) return;

            var bonus = firstPayActivity.FirstPayBonusList;
            foreach (var itemUI in m_runtimeBonusItemUI)
            {
                itemUI.gameObject.SetActive(false);
            }
            for (int i = 0; i < bonus.Count; i++)
            {
                if (m_runtimeBonusItemUI.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(DayGroupItem, RewardsNode) as GameObject;
                    go.SetActive(true);
                    var itemUI = AddMissingController<FirstPayView_BonusItem>(go);
                    m_runtimeBonusItemUI.Add(itemUI);
                }

                m_runtimeBonusItemUI[i].SetData(bonus[i], i);
            }

            CurrentBonus = null;
            if (firstPayActivity.IsFirstPayEnable)
            {
                int claimedBonus = 0;
                foreach (var bonusInfo in firstPayActivity.FirstPayBonusList)
                {
                    claimedBonus += bonusInfo.ClaimState == 1 ? 1 : 0;

                    if (bonusInfo.ClaimState == 2)
                    {
                        CurrentBonus = bonusInfo;
                        break;
                    }
                }
                IsClaimedOver = claimedBonus == firstPayActivity.FirstPayBonusList.Count;

            }

            UpdateButtonBehaviour();
        }

        void ClaimBonus()
        {
            if (CurrentBonus != null)
            {
                CurrentBonus.ClaimBonus();
            }
        }

        void GoToRechargeView()
        {
            GameDocument.Instance.PlayerManager.RechargeWatch(2, "前往充值", 1);
            TargetManager.GoToView(TargetView.Recharge);
        }

        GPCommon.Timer remainClaimTimer;
        private void UpdateButtonBehaviour()
        {
            remainClaimTimer?.TryKill();
            remainClaimTimer = null;

            if (IsClaimedOver)
            {
                PayOrClaimButton.gameObject.SetActive(false);
            }
            else if (CurrentBonus == null)
            {
                PayOrClaimButton.onClick.RemoveAllListeners();
                PayOrClaimButton.onClick.Add(GoToRechargeView);

                PayOrClaimButton.gameObject.SetActive(true);
                BtnTxt.text = GameDocument.Instance.StrLib[2273];
            }
            else
            {
                PayOrClaimButton.onClick.RemoveAllListeners();
                PayOrClaimButton.onClick.Add(ClaimBonus);

                PayOrClaimButton.gameObject.SetActive(true);
                var remainClaimTime = CurrentBonus.GetRemainTimeToClaim();
                if (remainClaimTime.TotalMilliseconds <= 0)
                {
                    PayOrClaimButton.interactable = true;
                    InteractNode.gameObject.SetActiveEx(PayOrClaimButton.interactable);
                    NotInteractNode.gameObject.SetActiveEx(!PayOrClaimButton.interactable);

                    BtnTxt.text = GameDocument.Instance.StrLib[2584];
                }
                else
                {
                    PayOrClaimButton.interactable = false;
                    InteractNode.gameObject.SetActiveEx(PayOrClaimButton.interactable);
                    NotInteractNode.gameObject.SetActiveEx(!PayOrClaimButton.interactable);

                    BtnTxt.text = string.Format(GameDocument.Instance.StrLib[2585], remainClaimTime.ToAutoDayOrHMS());
                    if (remainClaimTimer == null)
                    {
                        remainClaimTimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainClaimText);
                    }
                }
            }
        }

        void UpdateRemainClaimText()
        {
            if (CurrentBonus == null) return;

            var remainClaimTime = CurrentBonus.GetRemainTimeToClaim();
            if (remainClaimTime.TotalMilliseconds <= 0)
            {
                UpdateButtonBehaviour();
            }
            else
            {
                BtnTxt.text = string.Format(GameDocument.Instance.StrLib[2585], remainClaimTime.ToAutoDayOrHMS());
            }
        }
    }
}
