using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("WheelView", EnumUIType.Window)]
    public partial class WheelView : UIViewModelBase
    {
        public TweenerCore<Vector3, Vector3, VectorOptions> wheelAni { get; private set; }
        static readonly System.Random r = new System.Random();

        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);
            WheelButton_ButtonEx.onClick.Add(OnClickWheelButton);
        }

        protected override void OnShow()
        {
            SetRewardList();
            updatrWheelButtonState();
            GameDocument.Instance.AdBonusManager.OnStateChanged += updatrWheelButtonState;
        }

        protected override void OnWillShow()
        {
            GameDocument.Instance.AdBonusManager.OnStateChanged -= updatrWheelButtonState;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.AdBonusManager.OnStateChanged -= updatrWheelButtonState;
        }
        private void SetRewardList()
        {
            for (int i = 0; i < GameDocument.Instance.AdBonusManager.WheelBonusRewardList.Count; i++)
            {
                BonusItemList_CommItemWithName[i].SetData(GameDocument.Instance.AdBonusManager.WheelBonusRewardList[i]);
            }
        }

        private async void OnClickWheelButton()
        {
            WheelButton_ButtonEx.interactable = false;
            var adManager = GameDocument.Instance.AdBonusManager;
            if (adManager.HasWheelBonusChance)
            {
                var index = await adManager.BeginWheelBonus();
                if (index != -1)
                {
                    await StartWheelAni(index);
                }
            }
            updatrWheelButtonState();
        }

        private void updatrWheelButtonState()
        {
            if (GameDocument.Instance.AdBonusManager.HasWheelBonusChance)
                WheelButton_ButtonEx.interactable = true;

            if (GameDocument.Instance.AdBonusManager.WheelBonusChanceCount > 0)
            {
                WheelButtonTxt_LocalizationText.text = GameDocument.Instance.StrLib[2837];
                WatchAdIcon.gameObject.SetActive(false);
            }
            else if (GameDocument.Instance.AdBonusManager.WheelBonusChanceCount_Ad > 0)
            {
                WheelButtonTxt_LocalizationText.text = GameDocument.Instance.StrLib[2838];
                WatchAdIcon.gameObject.SetActive(true);
            }
            else
            {
                WatchAdIcon.gameObject.SetActive(false);
                WheelButtonTxt_LocalizationText.text = GameDocument.Instance.StrLib[2839];
            }

            chanceText_Text.text = string.Format(GameDocument.Instance.StrLib[2840], GameDocument.Instance.AdBonusManager.WheelBonusChanceCount);
        }

        bool showOutPlayed = false;
        private async ETTask StartWheelAni(int bonusIndex)
        {
            if (wheelAni != null) return;
            var rotationPer = 360 / GameDocument.Instance.AdBonusManager.WheelBonusRewardList.Count;

            bonusNode.gameObject.SetActive(false);
            WheelBg.enabled = false;

            mohuBg.SetAlpha(1);
            mohuBg.gameObject.SetActive(true);
            showOutPlayed = false;

            select.gameObject.SetActive(true);

            float eulerOffset = r.Next(-25, 26);
            WheelBg.transform.rotation = Quaternion.Euler(0, 0, eulerOffset);
            wheelAni = ILDotween.To(
                () => WheelBg.transform.rotation.eulerAngles,
                (value) =>
                {
                    var temp = Mathf.Repeat(value.z, rotationPer + 1);
                    if (temp > rotationPer / 2) temp = temp - rotationPer;
                    select.transform.rotation = Quaternion.Euler(0, 0, temp);

                    WheelBg.transform.rotation = Quaternion.Euler(value);
                    if (!showOutPlayed && wheelAni.ElapsedDirectionalPercentage() > wheelCurve.Curve.keys[wheelCurve.Curve.keys.Length - 2].time)
                    {
                        SetJackPotBonusItem(bonusIndex);
                        playShowOutAni();
                        showOutPlayed = true;
                    }
                },
                new Vector3(0, 0, 360 * 50 + eulerOffset),
                10f
                ).SetEase(wheelCurve.Curve);

            await 10f;
            wheelAni = null;
            var reward = GameDocument.Instance.AdBonusManager.WheelBonusRewardList[bonusIndex];
            CommGetView.Invoke(new List<RewardView> { reward });
        }

        private void playShowOutAni()
        {
            bonusNode.gameObject.SetActive(true);
            WheelBg.enabled = true;

            bonusNode.alpha = 0;
            WheelBg.SetAlpha(0);
            ILDotween.To(() => bonusNode.alpha, (alpha) =>
            {
                bonusNode.alpha = alpha;
                WheelBg.SetAlpha(alpha);
                mohuBg.SetAlpha(1 - alpha);
            }, 1, 1.5f);
        }

        private void SetJackPotBonusItem(int jackPotBonusIndex)
        {
            for (int i = 0; i < BonusItemList_PositionBinder.Count; i++)
            {
                var binder = BonusItemList_PositionBinder[i];
                var targetPosIndex = (int)Mathf.Repeat(i - jackPotBonusIndex, BonusItemPosList.Count);
                binder.Target = BonusItemPosList[targetPosIndex].transform;
            }
        }
    }
}
