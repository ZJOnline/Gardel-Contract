using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    public class LimitLessAchiView_KlayerReward : UIControllerBase
    {
        [UIFieldInit("Title")]
        public Text TitleTxt;
        [UIFieldInit("CommItemList")]
        public List<CommItem> CommItemList;
        [UIFieldInit("ClaimButton")]
        public Button ClaimBtn;
        [UIFieldInit("ClaimBtnTxt")]
        public Text ClaimBtnTxt;
        [UIFieldInit("notEnableBg")]
        public GameObject notEnableBg;
        [UIFieldInit("enableBg")]
        public GameObject enableBg;

        protected override void OnAwake()
        {
            ClaimBtn.onClick.Add(OnClickClaim);
        }

        private void OnClickClaim()
        {
            DataContext.BeginClaim();
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.OnStepNodeStateChanged, OnStateChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnStepNodeStateChanged, OnStateChanged);
        }

        private void OnStateChanged(object obj_node)
        {
            if (obj_node == DataContext)
            {
                UpdateClaimBtnState();
            }
        }

        public LLA_StepData.NodeData DataContext { get; private set; }

        public void SetData(LLA_StepData.NodeData stepNode)
        {
            DataContext = stepNode;

            TitleTxt.text = string.Format(GameDocument.Instance.StrLib[3611], stepNode.LayerCount);
            for (int i = 0; i < CommItemList.Count; i++)
            {
                var rewardUI = CommItemList[i];
                if (stepNode.RewardList.Count <= i)
                    rewardUI.gameObject.SetActiveEx(false);
                else
                {
                    rewardUI.gameObject.SetActiveEx(true);
                    rewardUI.SetData(stepNode.RewardList[i]);
                }
            }

            UpdateClaimBtnState();
        }

        private void UpdateClaimBtnState()
        {
            ClaimBtn.interactable = DataContext.State == LLA_StepData.NodeState.Claimable;
            notEnableBg.SetActiveEx(!ClaimBtn.interactable);
            enableBg.SetActiveEx(ClaimBtn.interactable);

            if (DataContext.State == LLA_StepData.NodeState.Claimable || DataContext.State == LLA_StepData.NodeState.NotClaimable)
                ClaimBtnTxt.text = GameDocument.Instance.StrLib[205];
            else
                ClaimBtnTxt.text = GameDocument.Instance.StrLib[72];
        }
    }
}
