using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class ScratchCreditItem : UIControllerBase
    {
        [UIFieldInit("ClaimButton")]
        private Button ClaimButton;
        [UIFieldInit("Number")]
        private Text Number;
        [UIFieldInit("HasGet")]
        private GameObject HasGet;
        [UIFieldInit("CommItem")]
        private CommItem CommItem;
        [UIFieldInit("Effect")]
        private GameObject Effect;
        [UIFieldInit("KeDu")]
        private GameObject KeDu;

        public ScratchFunActivity.ScratchCumuBonus DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClaimButton.onClick.Add(OnClaimThis);
        }

        private async void OnClaimThis()
        {
            if (DataContext.IsClaim) return;

            ClaimButton.interactable = false;
            await GameDocument.Instance.ActivityManager.ScratchActivity.ClaimCumuReward(DataContext);
            ClaimButton.interactable = true;
            UpdateUI();
        }

        public void SetData(ScratchFunActivity.ScratchCumuBonus cumuBonus)
        {
            DataContext = cumuBonus;

            UpdateUI();
        }

        public void UpdateUI()
        {
            if (DataContext == null) return;

            Number.text = DataContext.TargetTime.ToString();
            HasGet.SetActive(DataContext.IsClaim);
            CommItem.SetData(DataContext.Bonus);
            Effect.SetActive(
                !DataContext.IsClaim &&
                GameDocument.Instance.ActivityManager.ScratchActivity.CumuScratchTime >= DataContext.TargetTime
                );
        }
    }
}