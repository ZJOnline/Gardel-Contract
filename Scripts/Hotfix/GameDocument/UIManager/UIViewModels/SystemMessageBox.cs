using GameClass;
using System;
using ETModel;
using ETHotfix.Proto;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("SystemMessageBox", EnumUIType.Window)]
    public partial class SystemMessageBox : UIViewModelBase
    {
        public override bool Topmonst => true;
        private Action<MessageBoxStyleFlag> m_callBack;
        private MessageBoxStyleFlag m_style;

        public override string BasedPage { get => string.Empty; set => base.BasedPage = value; }

        protected override void OnAwake()
        {
            CancelBtn_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            }
            );

            CloseBtn.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            });

            OkBtn_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_OK);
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


        private void InitParam(string title, string content, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            Line.gameObject.transform.localPosition = new UnityEngine.Vector3(0, -46f, 0);
            Title_LocalizationText.text = title;
            ContentText.text = content;
            m_style = style;
            m_callBack = callBack;
            OkBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            CancelBtn_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            oKBtnText = oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText = cancelBtnText == null ? GameDocument.Instance.StrLib[2] : cancelBtnText;
            OkBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            CancelBtn_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;
        }

        private void ShowCostParam(string title, string content, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            InitParam(title, content, style, callBack, oKBtnText, cancelBtnText);
            consumeBar_ConsumeBar.gameObject.SetActive(true);
            consumeBar_ConsumeBar.SetRewardView(reward, true, true);
            Line.gameObject.transform.localPosition = new UnityEngine.Vector3(0, -36.3f, 0);
        }
        public static async void Invoke(string title, string content, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<SystemMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;


            msgBox = GameDocument.Instance.UIManager.ShowUI<SystemMessageBox>();
            msgBox.InitParam(title, content, style, callBack, oKBtnText, cancelBtnText);
        }

        public static async void Invoke(string title, string content, MessageBoxStyleFlag style, RewardView reward, Action<MessageBoxStyleFlag> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<SystemMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<SystemMessageBox>();
            msgBox.ShowCostParam(title, content, style, reward, callBack, oKBtnText, cancelBtnText);
        }

        public enum MessageBoxStyleFlag
        {
            BTN_OK = 0,
            BTN_CANCEL = 1
        }


    }

}
