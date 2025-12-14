using GameClass;
using System;
using ETModel;
using ETHotfix.Proto;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("MessageBox", EnumUIType.Window)]
    public partial class MessageBox : UIViewModelBase
    {
        public override bool Topmonst => true;
        private Action<MessageBoxStyleFlag> m_callBack;
        private MessageBoxStyleFlag m_style;
        private Action<bool> m_toggleCallBack;
        protected override void OnAwake()
        {
            CancelBtn_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            }
            );

            CloseBtn.onClick.Add(() =>
            {
                if ((m_style & MessageBoxStyleFlag.BTN_CLOSE) == MessageBoxStyleFlag.BTN_CLOSE)
                {
                    InvokeCallback(MessageBoxStyleFlag.BTN_CLOSE);
                }
                else
                {
                    InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
                }
            });

            OkBtn_ButtonEx.onClick.Add(() =>
            {
                if (!(consumeBar_ConsumeBar.gameObject.activeSelf&& ResUtil.TryUseResNotShowTip(consumeBar_ConsumeBar.resList)==false))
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

            m_toggleCallBack?.Invoke(Toggle_Toggle.isOn);
        }

        
        private void InitParam(string title, string content, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null,int tipsId=0,Action<bool> toggleCallBack=null)
        {
            tips_LinkImageText.gameObject.SetActive(tipsId != 0);
            tips_LinkImageText.text = GameDocument.Instance.StrLib[tipsId];
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            Line.gameObject.transform.localPosition = new UnityEngine.Vector3(0, -46f, 0);
            Title_LocalizationText.text = string.IsNullOrEmpty(title) ? GameDocument.Instance.StrLib[333] : title;
            ContentText.text = CommonTools.ParsingNetworkIssu(content);
            m_style = style;
            m_callBack = callBack;
            m_toggleCallBack = toggleCallBack;
            OkBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            CancelBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            Toggle_Toggle.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_TOGGLE) == MessageBoxStyleFlag.BTN_TOGGLE);
            oKBtnText= oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText= cancelBtnText == null ? GameDocument.Instance.StrLib[2] :cancelBtnText;
            OkBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            CancelBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;
        }

        private void ShowCostParam(string title, string content, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            InitParam(title, content, style, callBack, oKBtnText, cancelBtnText);
            consumeBar_ConsumeBar.gameObject.SetActive(true);
            consumeBar_ConsumeBar.SetRewardView(reward, true, true);
            Line.gameObject.transform.localPosition = new UnityEngine.Vector3(0,-36.3f,0); 
        }
        public static async void Invoke(string title, string content, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null, int tipsId = 0,Action<bool> toggleCallBack=null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;


            msgBox = GameDocument.Instance.UIManager.ShowUI<MessageBox>();
            msgBox.InitParam(title, content, style, callBack, oKBtnText, cancelBtnText,tipsId,toggleCallBack);
        }

        public static async void Invoke(string title, string content, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<MessageBox>();
            msgBox.ShowCostParam(title, content, style, reward, callBack, oKBtnText, cancelBtnText);
        }

        public static void Invoke(string NoticeDesc, Action action=null)
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], NoticeDesc, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
            {
                action?.Invoke();

            });
        }

        public enum MessageBoxStyleFlag
        {
            BTN_OK = 1,
            BTN_CANCEL = 2,
            BTN_TOGGLE = 4,
            BTN_CLOSE = 8,
        }

    }

}
