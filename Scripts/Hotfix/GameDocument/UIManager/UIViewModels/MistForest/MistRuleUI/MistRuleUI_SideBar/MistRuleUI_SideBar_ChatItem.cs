using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_ChatItem : UIControllerBase, IUILateUpdator, ILoopListResizableItem<Message>
    {
        [UIFieldInit("Left")]
        public UnityEngine.GameObject Left;
        [UIFieldInit("LeftText")]
        public GameClass.UI.LinkImageText LeftText;
        [UIFieldInit("TimeGo")]
        public UnityEngine.GameObject TimeGo;
        [UIFieldInit("TimeText")]
        public UnityEngine.UI.Text TimeText_Text;
        [UIFieldInit("TimeText")]
        public UnityEngine.UI.ContentSizeFitter TimeText_ContentSizeFitter;

        [UIFieldInit("MessageItem")]
        public RectTransform MessageItemRect;

        [UIFieldInit("LeftCommMessageImage")]
        public UnityEngine.UI.HorizontalLayoutGroup LeftCommMessageImage_HorizontalLayoutGroup;
        [UIFieldInit("LeftCommMessageImage")]
        public UnityEngine.UI.ContentSizeFitter LeftCommMessageImage_ContentSizeFitter;

        [UIFieldInit("LeftCommMessageImage")]
        public RectTransform LeftCommMessageImageRect;

        [UIFieldInit("LeftTextBg")]
        public Image LeftTextBg;

        [UIFieldInit("ReportBtn")]
        public ButtonEx ReportBtn;

        [UIFieldInit("Btn")]
        public SimpleRaycast Btn_SimpleRaycast;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;

        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public UnityEngine.UI.LayoutElement Name_LayoutElement;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("ArenaDanIdentify")]
        public ETHotfix.TitleIdentifyControl ArenaDanIdentify_TitleIdentifyControl;
        [UIFieldInit("ArenaDanIdentify")]
        public UnityEngine.UI.LayoutElement ArenaDanIdentify_LayoutElement;

        [UIFieldInit("ChatItemViewPort")]
        public RectTransform ChatItemViewPort;


        static readonly string mycolor = "#ce4110";
        static readonly string othercolor2 = "#21a8ed";


        static readonly string Allcolor = "#FF8919";
        static readonly string Teamcolor = "#1cea2f";

        public Action<Message> clickAction;

        public Action isShowChangeAction;

        protected override void OnAwake()
        {
            ReportBtn.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<ReportView>().SetData(message); });
            Btn_ButtonEx.onClick.Add(() => { clickAction?.Invoke(message); });
        }

        public event Action OnSizeChanged;
        private Message message;
        private readonly string ViewModelName = "MistForestBattleUI";

        public void SetData(Message data)
        {
            message = data;
            var player = GameDocument.Instance.PlayerManager;
            TimeGo.gameObject.SetActive(data.sender == null && data.recreceive == null);
            TimeText_Text.text = data.sendTime.ToString();
            Left.gameObject.SetActive(data.sender != null);
            if (data.sender != null)
            {
                //if (data.sender.PlayerIdx.Equals(player.PlayerId))
                //{
                //    LeftText.text =$"<color={mycolor}>{data.sender.Name}\n</color>{data.sendText}";
                //}
                //else
                //{
                //    LeftText.text = $"<color={othercolor2}>{data.sender.Name}\n</color>{data.sendText}";
                //}
                ArenaDanIdentify_TitleIdentifyControl.SetTitle(data.sender.TitleId);
                if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam && data.channelId.Equals(GameDocument.Instance.MistBattleManager.MistChatChannle + GameDocument.Instance.MistBattleManager.MistEnv.TeamId))
                {
                    Name_Text.text = $"<color={Teamcolor}>{GameDocument.Instance.StrLib[644]}{data.sender.Name}</color>";
                }
                else
                {
                    Name_Text.text = $"<color={Allcolor}>{GameDocument.Instance.StrLib[643]}{data.sender.Name}</color>";
                }
                LeftText.text = data.sendText;
                //强制刷新算图片宽度
                Canvas.ForceUpdateCanvases();
                if (LeftTextBg.rectTransform.rect.height > 52f)
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 80f - 52f + LeftTextBg.rectTransform.rect.height);
                    OnSizeChanged?.Invoke();
                }
                else
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 80f);
                    OnSizeChanged?.Invoke();
                }
            }
            else
            {
                MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 30);
                OnSizeChanged?.Invoke();
            }
            //ReportBtn.gameObject.SetActive(data.sender!=null&&!data.sender.PlayerIdx.Equals(GameDocument.Instance.PlayerManager.PlayerId));
        }

        public void OnLateUpdate()
        {
            if (message!=null && message.isShow == false)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel(ViewModelName) as MistForestBattleUI;
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    message.isShow = MonoCommonTools.IsIntersect(ChatItemViewPort, gameObject.transform as RectTransform);
                    if (message.isShow)
                    {
                        isShowChangeAction?.Invoke();
                    }

                }
            }
        }
    }


}
