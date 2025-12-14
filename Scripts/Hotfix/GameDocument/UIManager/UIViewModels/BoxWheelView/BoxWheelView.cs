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
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("BoxWheelView", EnumUIType.Window)]
    public partial class BoxWheelView : UIViewModelBase
    {
        private bool waitRefreshAnimation = false;
        private int m_boxItemCfg;
        private List<BoxBonusItem> m_currentBonusList;

        private bool isAnimating => wheelAni != null || refreshAnimation.isPlaying;

        public TweenerCore<Vector3, Vector3, VectorOptions> wheelAni { get; private set; }
        static readonly System.Random r = new System.Random();
        float delayShowAwards = 0.6f;
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(OnClickHide);
            WheelButton_ButtonEx.onClick.Add(()=> { useNum = 1; OnClickWheelButton(); });
            WheelButton_ButtonEx.OnInValidClick.Add(OnClickWheelButtonInvalid);
            refreshAnimation.Stop();
            refreshAnimation.playAutomatically = false;
            refreshEffect.gameObject.SetActiveEx(false);
            refreshAnimation.AddAnimationEventUtil().RegistFunc(OnRefreshAnimation);

            for (int i = 0; i < RateTxtList.Count; i++)
            {
                RateTxtList[i].text = $"{GameDocument.Instance.GameConfig.blindboxreardweight[i].KiloPerToPercentFormatString()}";
            }
        }

        private void OnClickWheelButtonInvalid()
        {
            if (isAnimating) return;

            var itemConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Item>()["id"][m_boxItemCfg];
            if (itemConf != null)
            {
                if (GameDocument.Instance.BagManager.GetItemNumber(m_boxItemCfg) == 0)
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4118], GameDocument.Instance.StrLib[itemConf.name])); //道具数量不足
                else if (GameDocument.Instance.BagManager.GetItemUseChance(m_boxItemCfg) == 0)
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4119], GameDocument.Instance.StrLib[itemConf.name])); //道具数量不足
            }

        }

        private void OnRefreshAnimation(string arg1, string arg2)
        {
            waitRefreshAnimation = false;
        }

        private void OnClickHide()
        {
            if (isAnimating) return;

            Hide();
        }

        protected override void OnClickMask()
        {
            if (isAnimating) return;

            base.OnClickMask();
        }
        private int useNum;
        public async void SetData(int boxItemCfgId,int num=1)
        {
            WheelButton_ButtonEx.interactable = false;
            bonusNode.gameObject.SetActive(false);
            m_boxItemCfg = boxItemCfgId;
            bonusNode.gameObject.SetActive(true);
            useNum = num;
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Item>()["id"][m_boxItemCfg];
            var titleSprite = config.blindtitleimg.IsNullOrAllSpace() ? UISpriteLoader.BoxWheelView._mh_shilianmibao : config.blindtitleimg;
            Title.SetSprite(titleSprite);

            await updateUI();

            if (WheelButton_ButtonEx.interactable)
                OnClickWheelButton();
        }

        private void SetRewardList(IList<BoxBonusItem> bonusItems)
        {
            for (int i = 0; i < bonusItems.Count; i++)
            {
                BonusItemList_BoxWheelView_BonusItem[i].SetData(bonusItems[i]);
            }
        }

        private async void OnClickWheelButton()
        {
            WheelButton_ButtonEx.interactable = false;
            WheelButtonTxt_LocalizationText.gameObject.SetActiveEx(false);

            var bbMan = GameDocument.Instance.BagManager.BBManul;
            if (bbMan.HasWheelBonusChance(m_boxItemCfg))
            {
                var index = await bbMan.BeginWheelBonus(m_boxItemCfg, useNum);
                if (index != -1)
                {
                    await StartWheelAni(index);
                }
            }
            updateUI();
        }

        private async ETTask updateUI()
        {
            SetWheelHitSound(0);

            var bbMan = GameDocument.Instance.BagManager.BBManul;

            if (!bbMan.HasWheelBonusChance(m_boxItemCfg))
            {
                WheelButton_ButtonEx.interactable = false;
            }
            else
            {
                WheelButton_ButtonEx.interactable = true;
                m_currentBonusList = await bbMan.GetBonusInfo(m_boxItemCfg);
                SetRewardList(m_currentBonusList);
            }
            var item = GameDocument.Instance.BagManager.GetItemByCfgId(m_boxItemCfg);
            if (item != null)
                RemainItem_ConsumeBar.SetRewardView(new RewardView(RewardTypeEnum.RteItem, m_boxItemCfg, item.Num), false);
            else
                RemainItem_ConsumeBar.SetRewardView(new RewardView(RewardTypeEnum.RteItem, m_boxItemCfg, 0), false);

            WheelButtonTxt_LocalizationText.gameObject.SetActiveEx(true);

            int remainChance = GameDocument.Instance.BagManager.GetItemUseChance(m_boxItemCfg);
            if (remainChance == int.MaxValue)
            {
                chanceText_Text.text = "∞";
            }
            else
            {
                chanceText_Text.text = $"{remainChance}";
            }

        }

        bool showOutPlayed = false;
        AudioSource wheelSound;
        private async ETTask StartWheelAni(int bonusIndex)
        {
            if (wheelAni != null) return;
            var rotationPer = 360 / GameDocument.Instance.BagManager.BBManul.BonusCount;

            SetWheelHitSound(30);

            bonusNode.alpha = 0;
            WheelBg.enabled = false;

            mohuBg.SetAlpha(1);
            mohuBg.gameObject.SetActive(true);
            showOutPlayed = false;

            float eulerOffset = 0;// r.Next(-25, 26);
            WheelBg.transform.rotation = Quaternion.Euler(0, 0, eulerOffset);
            wheelAni = ILDotween.To(
                () => WheelBg.transform.rotation.eulerAngles,
                (value) =>
                {
                    var temp = Mathf.Repeat(value.z, rotationPer + 1);
                    if (temp > rotationPer / 2) temp = temp - rotationPer;

                    WheelBg.transform.rotation = Quaternion.Euler(value);
                    if (!showOutPlayed && wheelAni.ElapsedDirectionalPercentage() > wheelCurve.Curve.keys[wheelCurve.Curve.keys.Length - 2].time)
                    {
                        SetJackPotBonusItem(bonusIndex);
                        playShowOutAni();
                        showOutPlayed = true;
                    }
                },
                new Vector3(0, 0, 360 * 50 + eulerOffset),
                wheelCurve.AnimationDuration
                ).SetEase(wheelCurve.Curve);

            await (wheelCurve.AnimationDuration + delayShowAwards);
            var reward = m_currentBonusList[bonusIndex];
            var bbMan = GameDocument.Instance.BagManager.BBManul;
            var view = CommGetView.Invoke(bbMan.ShowReward);
            await Awaiters.Until(() => view.UIState == EnumViewState.Hidden);
            wheelAni = null;

            if (GameDocument.Instance.BagManager.GetItemNumber(m_boxItemCfg) > 0)
            {
                waitRefreshAnimation = true;
                refreshAnimation.Play();
                await Awaiters.Until(() => !waitRefreshAnimation);
            }
        }

        private void playShowOutAni()
        {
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
                binder.angleSelGo = binder.Target.GetChild(0).gameObject;
            }
        }

        private void SetWheelHitSound(int audioId)
        {
            for (int i = 0; i < BonusItemList_PositionBinder.Count; i++)
            {
                BonusItemList_PositionBinder[i].HitAudioId = audioId;
            }
        }
    }
}
