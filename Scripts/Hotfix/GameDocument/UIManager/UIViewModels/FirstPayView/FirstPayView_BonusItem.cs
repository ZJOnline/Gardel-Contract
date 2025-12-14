using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class FirstPayView_BonusItem : UIControllerBase
    {
        [UIFieldInit("CommItemList")]
        public List<CommItem> RewardItemList;
        [UIFieldInit("text")]
        public Text DayDetail;
        [UIFieldInit("ClaimedFlag")]
        public GameObject ClaimedFlag;

        public void SetData(FirstPayActivity.Bonus bonusData, int dayIndex)
        {
            gameObject.SetActive(true);
            var bonusRewardList = bonusData.GetBonusList();
            for (int i = 0; i < RewardItemList.Count; i++)
            {
                if (bonusRewardList.Count - 1 < i)
                {
                    RewardItemList[i].gameObject.SetActive(false);
                }
                else
                {
                    RewardItemList[i].gameObject.SetActive(true);
                    RewardItemList[i].SetData(bonusRewardList[i]);
                }
            }

            DayDetail.text = string.Format(GameDocument.Instance.StrLib[2498], dayIndex + 1);
            ClaimedFlag.SetActive(bonusData.ClaimState == 1);
        }
    }
}
