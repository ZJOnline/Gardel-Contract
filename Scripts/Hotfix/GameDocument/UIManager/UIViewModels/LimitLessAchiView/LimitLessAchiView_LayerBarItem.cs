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
    public class LimitLessAchiView_LayerBarItem : UIControllerBase
    {
        [UIFieldInit("activeFlag")]
        public GameObject activeFlag;
        [UIFieldInit("RewardItem")]
        public CommItem ReawrdItem;
        [UIFieldInit("CanClaimFlag")]
        public Button CanClaimFlag;
        [UIFieldInit("ClaimedFlag")]
        public GameObject ClaimedFlag;
        [UIFieldInit("layerNumTxt")]
        public Text layerNumTxt;

        protected override void OnAwake()
        {
            CanClaimFlag.onClick.Add(OnClickClaim);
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
                SetData(DataContext);
            }
        }

        public LLA_StepData.NodeData DataContext { get; private set; }

        public void SetData(LLA_StepData.NodeData stepNode)
        {
            DataContext = stepNode;

            var layer = GameDocument.Instance.EndlessSpireManager.SaveSpireLv;
            activeFlag.SetActiveEx(layer >= stepNode.LayerCount);
            ReawrdItem.SetData(stepNode.RewardList[0]);
            CanClaimFlag.gameObject.SetActiveEx(stepNode.State == LLA_StepData.NodeState.Claimable);
            ClaimedFlag.SetActiveEx(stepNode.State == LLA_StepData.NodeState.Claimed);
            layerNumTxt.text = string.Format(GameDocument.Instance.StrLib[2596], stepNode.LayerCount);
        }
    }
}
