using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ETHotfix.MessageBox;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("UseConfirmMessageBox", EnumUIType.Window)]
    public partial class UseConfirmMessageBox : UIViewModelBase
    {
        private Action<MessageBoxStyleFlag> m_callBack;
        private MessageBoxStyleFlag m_style;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            }
            );

            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            });

            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                if (!(consumeBar_ConsumeBar.gameObject.activeSelf && ResUtil.TryUseResNotShowTip(consumeBar_ConsumeBar.resList) == false))
                {
                    InvokeCallback(MessageBoxStyleFlag.BTN_OK);
                }
            });

        }

        protected override void OnClickMask()
        {

        }
        private void InvokeCallback(MessageBoxStyleFlag flag)
        {
            Hide();

            if (m_callBack != null)
                m_callBack.Invoke(flag);
        }
        private void ShowCostParam(string title, string content, string tips, string times, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            InitParam(title, content, tips, times, style, callBack, oKBtnText, cancelBtnText);
            consumeBar_ConsumeBar.gameObject.SetActive(true);
            consumeBar_ConsumeBar.SetRewardView(reward, true, true);

        }
        private void InitParam(string title, string content, string tips, string count, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            TitleText_LocalizationText.text = title;
            Tips_LocalizationText.text = tips;
            times.text = count;
            ContentText.text = CommonTools.ParsingNetworkIssu(content);
            m_style = style;
            m_callBack = callBack;
            Btn_Yellow_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            Btn_Red_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            oKBtnText = oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText = cancelBtnText == null ? GameDocument.Instance.StrLib[2] : cancelBtnText;
            Btn_Yellow_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            Btn_Red_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;
        }

        public static async void Invoke(string title, string content, string tips, string count, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<UseConfirmMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<UseConfirmMessageBox>();
            msgBox.ShowCostParam(title, content, tips, count, style, reward, callBack, oKBtnText, cancelBtnText);
        }

        public static async void Invoke(string title, string content, string tips, string count, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<UseConfirmMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<UseConfirmMessageBox>();
            msgBox.InitParam(title, content, tips, count, style, callBack, oKBtnText, cancelBtnText);
        }
    }

}

