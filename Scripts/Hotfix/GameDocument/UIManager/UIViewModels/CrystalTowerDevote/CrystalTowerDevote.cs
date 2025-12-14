using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Text;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("CrystalTowerDevote", EnumUIType.Window)]
    public partial class CrystalTowerDevote : UIViewModelBase
    {
        private int m_devoteMaxValue;
        private int m_willDevoteValue;

        public LogicCell_CrystalTower DataContext { get; private set; }

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            btn_add_RepeatedButton.onClick.Add(ClickAdd);
            btn_Subtraction_RepeatedButton.onClick.Add(ClickSubtra);
            Btn_Devote_ButtonEx.onClick.Add(ClickDevote);
            btn_max_ButtonEx.onClick.Add(ClickMax);
            input_InputField.onValueChanged.Add(OnUserInput);
            Href_Portal_ButtonEx.onClick.Add(OnClickHref);
            Btn_OK_ButtonEx.onClick.Add(Hide);
        }

        private void OnClickHref()
        {
            TheWarMapController.Instance.CameraJumpToTile(DataContext.LinkedPortalPos);
            Hide();
        }

        private void OnUserInput(string inputString)
        {
            if (int.TryParse(inputString, out int inputValue))
            {
                m_willDevoteValue = Mathf.Clamp(inputValue, 0, m_devoteMaxValue);
                UpdateUI();
            }
        }

        private void ClickMax()
        {
            var temp = m_willDevoteValue;
            m_willDevoteValue = m_devoteMaxValue;
            if (temp != m_willDevoteValue) UpdateUI();
        }

        private async void ClickDevote()
        {
            if (DataContext.CheckBeTouchWithSelfPlayer())
            {
                Btn_Devote_ButtonEx.interactable = false;
                if (await DataContext.LoadDoorPoint(m_willDevoteValue))
                {
                    var warGold = (int)(m_willDevoteValue * DataContext.ExchangeWarGoldFactor + 0.00001f);
                    var holyWater = (int)(m_willDevoteValue * DataContext.ExchangeHolyWaterFactor + 0.00001f);

                    List<RewardView> getBonus = new List<RewardView>();
                    if (warGold != 0) getBonus.Add(new RewardView(new WarReward { RewardCount = warGold, RewardType = ETModel.Proto.TheWarResourceType.TwrtWarGold }));
                    if (holyWater != 0) getBonus.Add(new RewardView(new WarReward { RewardCount = holyWater, RewardType = ETModel.Proto.TheWarResourceType.TwrtWarHolyWater }));
                    CommGetView.Invoke(getBonus);
                }
                Btn_Devote_ButtonEx.interactable = true;
                Hide();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3919]);
                GameDocument.Instance.UIManager.ShowUI<NewbeeIntroImage>().SetImage(UISpriteLoader.NewbeeTheWar._xsyd_yuanzheng1);
            }
        }

        private void ClickAdd()
        {
            var temp = m_willDevoteValue;
            m_willDevoteValue = Mathf.Clamp(m_willDevoteValue + 1, 0, m_devoteMaxValue);
            if (temp != m_willDevoteValue) UpdateUI();
        }

        private void ClickSubtra()
        {
            var temp = m_willDevoteValue;
            m_willDevoteValue = Mathf.Clamp(m_willDevoteValue - 1, 0, m_devoteMaxValue);
            if (temp != m_willDevoteValue) UpdateUI();
        }

        public void SetData(LogicCell_CrystalTower cryTower)
        {
            DataContext = cryTower;
            Btn_Devote_ButtonEx.interactable = true;
            Title_LocalizationText.text = cryTower.GetCellNameWithLevel();
            m_willDevoteValue = 0;
            var maxValue = cryTower.MaxLoadValue;
            var currentValue = cryTower.CurrentLoadValue;
            loadProgress.maxValue = maxValue;
            loadProgress.value = currentValue;

            loadValue_Text.text = $"{currentValue}/{maxValue}";

            var dpCount = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.WarDP_Amount;
            var gap = maxValue - currentValue;

            m_devoteMaxValue = Mathf.Min(dpCount, gap);
            var portal = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(DataContext.LinkedPortalPos);
            Href_Portal_LocalizationText.text = $"{GameDocument.Instance.StrLib[portal.TileNameLocal]}(<color=#00ff00>{portal.Position}</color>)";
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (DataContext.CurrentLoadValue >= DataContext.MaxLoadValue)
            {
                devoteControlNode.SetActiveEx(false);
                LoadedOverNode.SetActiveEx(true);
            }
            else
            {
                LoadedOverNode.SetActiveEx(false);
                devoteControlNode.SetActiveEx(true);

                btn_add_RepeatedButton.interactable = m_willDevoteValue != m_devoteMaxValue;
                btn_Subtraction_RepeatedButton.interactable = m_willDevoteValue > 0;

                Text.text = $"{m_willDevoteValue}/{m_devoteMaxValue}";

                StringBuilder devoteRewardSB = new StringBuilder();
                if (DataContext.ExchangeWarGoldFactor != 0)
                {
                    var temp = RewardView.GetDetailDataByWarReward(new WarReward { RewardType = ETModel.Proto.TheWarResourceType.TwrtWarGold });
                    devoteRewardSB.AppendFormat(GameDocument.Instance.StrLib[3985],
                        temp.Icon,
                        (int)(m_willDevoteValue * DataContext.ExchangeWarGoldFactor + 0.5f));
                    devoteRewardSB.Append(" ");
                }
                if (DataContext.ExchangeHolyWaterFactor != 0)
                {
                    var temp = RewardView.GetDetailData(RewardTypeEnum.RteHolyWater, 0);
                    devoteRewardSB.AppendFormat(GameDocument.Instance.StrLib[3985],
                        temp.Icon,
                        (int)(m_willDevoteValue * DataContext.ExchangeHolyWaterFactor + 0.5f));
                }

                TipTxt.text = string.Format(GameDocument.Instance.StrLib[3449],
                    m_willDevoteValue,
                    devoteRewardSB);

                btn_max_ButtonEx.interactable = m_willDevoteValue != m_devoteMaxValue;

                var value = m_willDevoteValue.ToString();
                if (input_InputField.text != value)
                    input_InputField.text = value;
            }
        }
    }
}
