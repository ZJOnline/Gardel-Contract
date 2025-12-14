using ETHotfix;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class FeatView_BonusItemTemplate : UIControllerBase,ILoopListItem<FeatBonus>
    {
        [UIFieldInit("Btn_Function")]
        public Button Btn_Function;
        [UIFieldInit("Btn_FunctionTxt")]
        public Text Btn_FunctionTxt;
        [UIFieldInit("Btn_Claim")]
        public Button Btn_Claim;
        [UIFieldInit("Btn_ClaimTxt")]
        public Text Btn_ClaimTxt;
        [UIFieldInit("ClaimedFlag")]
        public GameObject ClaimedFlag;
        [UIFieldInit("vipRewardItemTemplate")]
        public GameObject vipRewardItemTemplate;
        [UIFieldInit("NormalRewardItem1")]
        public FeatView_RewardItem NormalRewardItem1;
        [UIFieldInit("NormalRewardItem2")]
        public FeatView_RewardItem NormalRewardItem2;
        [UIFieldInit("targetFeatValue")]
        public Text targetFeatValue;

        private List<FeatView_RewardItem> m_runtimeExtraItem = new List<FeatView_RewardItem>();
        public FeatBonus m_dataContext { get; private set; }

        public Action action;
        protected override void OnAwake()
        {
            Btn_Function.onClick.Add(OnClickFunction);
            Btn_Claim.onClick.Add(OnClickClaim);
            vipRewardItemTemplate.gameObject.SetActive(false);
        }

        public void SetData(FeatBonus bonus)
        {
            m_dataContext = bonus;

            _updateBtnUI();
            _updateExtraReward();
            _updateTargetFeatValue();
        }

        private void OnClickClaim()
        {
            m_dataContext.BeginClaim();
        }

        private void OnClickFunction()
        {
            if (m_dataContext.State == FeatBonus.EnumState.ClaimedBasicButExtraBonusLocked)
            {
                action?.Invoke();
                //GameDocument.Instance.UIManager.ShowUI<FeatUnlockView>();
            }
        }

        private void _updateTargetFeatValue()
        {
            targetFeatValue.text = m_dataContext.FeatTargetValue.ToString();
        }

        private void _updateExtraReward()
        {
            NormalRewardItem1.SetData(m_dataContext.NormalBonus[0]);
            NormalRewardItem2.SetData(m_dataContext.NormalBonus[1]);

            FeatView_RewardItem itemUI;
            int count = m_runtimeExtraItem.Count;
            for(var i=0;i< count;i++)
            {
                itemUI = m_runtimeExtraItem[i];
                //itemUI.gameObject.transform.localScale = Vector3.zero;
                itemUI.gameObject.SetActive(false);
            }

            for (int i = 0; i < m_dataContext.ExtraBonus.Count; i++)
            {
                if (m_runtimeExtraItem.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(vipRewardItemTemplate, vipRewardItemTemplate.transform.parent);
                    var rewardItem = AddMissingController<FeatView_RewardItem>(go);
                    rewardItem.gameObject.SetActive(true);
                    m_runtimeExtraItem.Add(rewardItem);
                }
                itemUI = m_runtimeExtraItem[i];
                //itemUI.gameObject.transform.localScale = Vector3.one;
                itemUI.gameObject.SetActive(true);
                itemUI.SetData(m_dataContext.ExtraBonus[i]);
            }
        }

        private void _updateBtnUI()
        {
            Btn_Function.gameObject.SetActive(false);
            Btn_Claim.gameObject.SetActive(false);
            ClaimedFlag.gameObject.SetActive(false);

            switch (m_dataContext.State)
            {
                case FeatBonus.EnumState.CanClaim:
                    Btn_Claim.gameObject.SetActive(true);
                    Btn_ClaimTxt.text = GameDocument.Instance.StrLib[2607];
                    break;
                case FeatBonus.EnumState.ClaimedAll:
                    ClaimedFlag.gameObject.SetActive(true);
                    break;
                case FeatBonus.EnumState.ClaimedBasicButExtraBonusLocked:
                    Btn_Function.gameObject.SetActive(true);
                    Btn_Function.interactable = true;
                    Btn_FunctionTxt.text = GameDocument.Instance.StrLib[2608];
                    break;
                case FeatBonus.EnumState.ClaimedBasicButExtraBonusUnClaimed:
                    Btn_Claim.gameObject.SetActive(true);
                    Btn_ClaimTxt.text = GameDocument.Instance.StrLib[2608];
                    break;
                case FeatBonus.EnumState.NotEnoughFeatValue:
                    Btn_Function.gameObject.SetActive(true);
                    Btn_Function.interactable = false;
                    Btn_FunctionTxt.text = GameDocument.Instance.StrLib[2609];
                    break;
            }
            if (GameDocument.Instance.GameConfig.islockpayment)
            {//充值屏蔽
                switch (m_dataContext.State)
                {
                    case FeatBonus.EnumState.CanClaim:
                        break;
                    case FeatBonus.EnumState.ClaimedAll:
                        break;
                    case FeatBonus.EnumState.ClaimedBasicButExtraBonusLocked:
                        Btn_Function.gameObject.SetActive(false);
                        ClaimedFlag.gameObject.SetActive(true);
                        break;
                    case FeatBonus.EnumState.ClaimedBasicButExtraBonusUnClaimed:
                        Btn_Function.gameObject.SetActive(false);
                        ClaimedFlag.gameObject.SetActive(true);
                        break;
                    case FeatBonus.EnumState.NotEnoughFeatValue:
                        break;
                }
            }
        }
    }
}
