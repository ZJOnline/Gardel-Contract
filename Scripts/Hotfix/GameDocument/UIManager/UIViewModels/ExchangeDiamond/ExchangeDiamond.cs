using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("ExchangeDiamond", EnumUIType.Window)]
    public partial class ExchangeDiamond : UIViewModelBase
    {
        private int singlePrice_Dianquan => GameDocument.Instance.GameConfig.price_dianquan;
        private int singlePrice_Zuanshi => GameDocument.Instance.GameConfig.price_diamond;
        private int maxTimeCount => GameDocument.Instance.PlayerManager.Coupon / singlePrice_Dianquan;


        private void UpdatePriceText(int timeCount)
        {
            price_dianquantext_Text.text = string.Format(GameDocument.Instance.StrLib[2836], singlePrice_Dianquan * timeCount);
            price_zuanshitext_Text.text = string.Format(GameDocument.Instance.StrLib[2835], singlePrice_Zuanshi * timeCount);
        }

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnClickExchangeBtn);
            btn_add_RepeatedButton.onClick.Add(() =>
            {
                int.TryParse(compoundNumber_InputField.text, out int newValue);
                newValue++;
                compoundNumber_InputField.text = newValue.ToString();
            });
            btn_Subtraction_RepeatedButton.onClick.Add(() =>
            {
                int.TryParse(compoundNumber_InputField.text, out int newValue);
                newValue--;
                compoundNumber_InputField.text = newValue.ToString();
            });
        }

        protected override void OnShow()
        {
            if (CheckExchangeBatchTime(1))
            {
                compoundNumber_InputField.text = "1";
                UpdatePriceText(1);
                UpdateButtonState(1);
            }
            else
            {
                compoundNumber_InputField.text = "0";
                UpdatePriceText(0);
                UpdateButtonState(0);
            }

            compoundNumber_InputField.onValueChanged.Add(OnValueChanged);
        }

        protected override void OnHide()
        {
            compoundNumber_InputField.onValueChanged.RemoveAllListeners();
        }

        private void OnValueChanged(string obj)
        {
            if (int.TryParse(obj, out int targetTimeCount))
            {
                if (targetTimeCount < 0)
                {
                    targetTimeCount = 0;
                }

                UpdatePriceText(targetTimeCount);
                if (!CheckExchangeBatchTime(targetTimeCount))
                {
                    compoundNumber_InputField.text = maxTimeCount.ToString();
                    targetTimeCount = maxTimeCount;
                }

                UpdateButtonState(targetTimeCount);
            }
            else
            {
                compoundNumber_InputField.text = "0";
                UpdatePriceText(1);
                UpdateButtonState(1);
            }
        }

        private void UpdateButtonState(int targetTimeCount)
        {
            btn_Subtraction_RepeatedButton.interactable = targetTimeCount > 1;
            btn_add_RepeatedButton.interactable = targetTimeCount < maxTimeCount;
        }

        public bool CheckExchangeBatchTime(int timeCount)
        {
            if (timeCount < 0) return false;

            int needCount = singlePrice_Dianquan * timeCount;
            if (needCount > GameDocument.Instance.PlayerManager.Coupon) return false;
            else return true;
        }

        private async void OnClickExchangeBtn()
        {
            int.TryParse(compoundNumber_InputField.text, out int targetTime);
            if (targetTime > 0)
            {
                OkBtn_ButtonEx.interactable = false;

                var response = await MessageSendHelper.CsExchangediamond(new CS_ExchangeDiamond { TargetExchangeTime = targetTime });
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    OkBtn_ButtonEx.interactable = true;
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    OkBtn_ButtonEx.interactable = true;
                    Hide();
                }
            }
        }
    }
}
