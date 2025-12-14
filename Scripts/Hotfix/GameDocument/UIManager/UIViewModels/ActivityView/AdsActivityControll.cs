using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class AdsActivityControll : UIControllerBase
    {
        [UIFieldInit("BonusList")]
        public List<ETHotfix.CommItem> BonusList;
        [UIFieldInit("Btn_WatchAd")]
        public UnityEngine.UI.Image Btn_WatchAd_Image;
        [UIFieldInit("Btn_WatchAd")]
        public ButtonEx Btn_WatchAd_ButtonEx;

        protected override void OnAwake()
        {
            Btn_WatchAd_ButtonEx.onClick.Add(OnClickWatchAd);

            List<RewardView> bonus = GameDocument.Instance.AdBonusManager.GetAdBonusReward();
            for (int i = 0; i < BonusList.Count; i++)
            {
                if (bonus.Count <= i)
                    BonusList[i].gameObject.SetActive(false);
                else
                {
                    BonusList[i].gameObject.SetActive(true);
                    BonusList[i].SetData(bonus[i]);
                }
            }
        }
        private async void OnClickWatchAd()
        {
            await GameDocument.Instance.AdBonusManager.BeginGetAdBonus();
        }
        protected override void OnShow()
        {
            UpdateUI();

            GameDocument.Instance.AdBonusManager.OnStateChanged += UpdateUI;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.AdBonusManager.OnStateChanged -= UpdateUI;
        }

        private void UpdateUI()
        {
            Btn_WatchAd_ButtonEx.interactable = GameDocument.Instance.AdBonusManager.AdBonusChanceCount > 0;
        }
    }
}
