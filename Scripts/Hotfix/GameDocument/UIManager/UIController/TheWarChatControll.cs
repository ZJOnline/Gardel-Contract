using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;
using GPCommon;

namespace ETHotfix
{
    public class TheWarChatControll : UIControllerBase
    {
        [UIFieldInit("content")]
        public GameClass.UI.LinkImageText content;
        [UIFieldInit("contentBg")]
        public UnityEngine.UI.Image contentBg_Image;
        [UIFieldInit("contentBg")]
        public UnityEngine.CanvasGroup contentBg_CanvasGroup;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;


        private Tweener doAlpha;
        GPCommon.Timer timer;
        protected override void OnAwake()
        {
            contentBg_CanvasGroup.alpha = 0f;

            Btn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<TheWarChatView>();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate += ChatMessageView_OnWorldMessageUpdate;
        }
        private void ChatMessageView_OnWorldMessageUpdate(string channelId)
        {
            if (GameDocument.Instance.TheWarManager.Environment.RoomIdx.Equals(channelId))
            {
                var MessageList = GameDocument.Instance.ChatManager.GetMessageIdx(GameDocument.Instance.TheWarManager.Environment.RoomIdx);
                var newMessage = MessageList[MessageList.Count - 1];
                var tips = string.Empty;
                if (newMessage.id == -1)
                {
                    tips = GameDocument.Instance.StrLib[1963];
                }
                else
                {
                    if (newMessage.sender.PlayerIdx.Equals(GameDocument.Instance.PlayerManager.PlayerId))
                    { tips = $"{GameDocument.Instance.PlayerManager.PlayerName}:"; }
                    else
                    {
                        tips = $"{newMessage.sender.Name}:";
                    }
                }
                content.text = $"{tips}{newMessage.sendText}";
                doAlpha?.Kill();
                timer.TryKill();
                if (contentBg_CanvasGroup.alpha < 1)
                {
                    doAlpha = ILDotween.To(() => contentBg_CanvasGroup.alpha, (value) => { contentBg_CanvasGroup.alpha = value; }, 1, 0.5f);
                    doAlpha.OnCompleteEx(() =>
                    {
                        HideImage();
                    });
                }
                else
                {
                    HideImage();
                }
            }
        }

        private void HideImage()
        {
            timer = GPCommon.Timer.DelayAction(2f, () =>
            {
                doAlpha = ILDotween.To(() => contentBg_CanvasGroup.alpha, (value) => { contentBg_CanvasGroup.alpha = value; }, 0, 0.5f);
            });
        }

        protected override void OnHide()
        {
            timer.TryKill();
            doAlpha?.Kill();
            GameDocument.Instance.ChatManager.OnWorldMessageUpdate -= ChatMessageView_OnWorldMessageUpdate;
        }

    }
}
