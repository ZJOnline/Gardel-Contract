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
using static ETHotfix.MessageBox;

namespace ETHotfix
{
    [UIViewModel("RewardMessageBox", EnumUIType.Window)]
    public partial class RewardMessageBox : UIViewModelBase
    {

        private Action<MessageBoxStyleFlag> m_callBack;
        private MessageBoxStyleFlag m_style;
        protected override void OnAwake()
        {
            CancelBtn_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            }
            );

            Btn_Close.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            });

            OkBtn_ButtonEx.onClick.Add(() =>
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


        private void InitParam(string title, List<RewardView> rewardViews, MessageBoxStyleFlag style, string tip1, string tip2 = null, RewardView consume = null, bool isShowCloseBtn = true, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            Title_LocalizationText.text = title;
            m_style = style;
            m_callBack = callBack;
            OkBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            CancelBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            oKBtnText = oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText = cancelBtnText == null ? GameDocument.Instance.StrLib[2] : cancelBtnText;
            OkBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            CancelBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;
            if (consume != null)
            {
                consumeNode.gameObject.SetActive(true);
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetRewardView(consume, true, true);
            }
            else
            {
                consumeNode.gameObject.SetActive(false);
                consumeBar_ConsumeBar.gameObject.SetActive(false);
            }
            if (!string.IsNullOrEmpty(tip1))
            {
                Tip.text = tip1;
                Tip.gameObject.SetActive(true);
            }
            else
            {
                Tip.gameObject.SetActive(false);
            }
            if (!string.IsNullOrEmpty(tip2))
            {
                Tip2.text = tip2;
                Tip2.gameObject.SetActive(true);
            }
            else
            {
                Tip2.gameObject.SetActive(false);
            }
            CommItems_UIControlPool.UpdateList<RewardView, CommItem>(rewardViews);
            Btn_Close.gameObject.SetActive(isShowCloseBtn);
        }

        public static async void Invoke(string title, List<RewardView> rewardViews, MessageBoxStyleFlag style, string tip1, Action<MessageBoxStyleFlag> callBack = null, RewardView consume = null, string tip2 = null, bool isShowCloseBtn = false, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<RewardMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;

            msgBox = GameDocument.Instance.UIManager.ShowUI<RewardMessageBox>();
            msgBox.InitParam(title, rewardViews, style, tip1, tip2, consume, isShowCloseBtn, callBack, oKBtnText, cancelBtnText);
        }

    }
}