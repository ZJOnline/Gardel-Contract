using ETHotfix;
using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;

namespace ETHotfix
{
    [UIViewModel("AdBonusBannerView", EnumUIType.Window)]
    public partial class AdBonusBannerView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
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
            Btn_WatchAd_ButtonEx.interactable = false;
            await GameDocument.Instance.AdBonusManager.BeginGetAdBonus();
            Btn_WatchAd_ButtonEx.interactable = true;

            if (GameDocument.Instance.AdBonusManager.AdBonusChanceCount < 1)
                Hide();
        }
    }
}

