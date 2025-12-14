using System.Collections;
using System.Collections.Generic;
using ETHotfix.GameManager;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using static ETHotfix.GameManager.PointInstancePlan;
using System;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class PointInstanceRewardView_RewardItem : UIControllerBase, ILoopListItem<PointReward>
    {
        [UIFieldInit("ClaimFlag")]
        public GameObject ClaimFlag;
        [UIFieldInit("Needpoint")]
        public Text Needpoint;
        [UIFieldInit("Head")]
        public Text HeadTxt;
        [UIFieldInit("RewardItemList")]
        public List<PointInstanceRewardView_RewardItem_Item> RewardItemList;
        [UIFieldInit("ClaimBtn")]
        public Button ClaimBtn;
        [UIFieldInit("ClaimDisable")]
        public GameObject DisableFlag;
        [UIFieldInit("bgCanvas")]
        public CanvasGroup canvasGroup;

        public PointReward DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClaimBtn.onClick.Add(OnClickClaimBtn);
        }

        private async void OnClickClaimBtn()
        {
            if (DataContext == null) return;

            var response = await GameDocument.Instance.PoinInstanceManager.ClaimReward(DataContext);

            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

            //刷新UI
            SetData(DataContext);
        }

        public void SetData(PointReward data)
        {
            DataContext = data;
            if (data.PointCondition <= GameDocument.Instance.PoinInstanceManager.PointValue)
            {
                ClaimFlag.SetActive(data.IsClaimed);
                ClaimBtn.gameObject.SetActive(!data.IsClaimed);
                DisableFlag.SetActive(false);

                canvasGroup.alpha = data.IsClaimed ? 0.5f : 1;
            }
            else
            {
                ClaimFlag.SetActive(false);
                ClaimBtn.gameObject.SetActive(false);
                DisableFlag.SetActive(true);

                canvasGroup.alpha = 1;
            }
            Needpoint.text = data.PointCondition.ToString();
            for (int i = 0; i < RewardItemList.Count; i++)
            {
                if (data.Rewards.Count > i) RewardItemList[i].SetData(data.Rewards[i]);
                else RewardItemList[i].SetData(null);
            }

            SetIndex(DataContext.ListIndex);
        }

        public void SetIndex(int index)
        {
            HeadTxt.text = string.Format(GameDocument.Instance.StrLib[2212], index + 1);
        }
    }
}
