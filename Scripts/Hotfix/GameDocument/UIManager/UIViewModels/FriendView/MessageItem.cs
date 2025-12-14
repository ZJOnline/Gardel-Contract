using ETHotfix.GameManager;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
namespace ETHotfix
{
    public class MessageItem : UIControllerBase, IUIUpdator, ILoopListResizableItem<Message>
    {
        [UIFieldInit("MessageItem")]
        public RectTransform MessageItemRect;

        [UIFieldInit("Right")]
        public GameObject RightGo;

        [UIFieldInit("Left")]
        public GameObject LeftGo;

        [UIFieldInit("TimeGo")]
        public GameObject TimeGo;

        [UIFieldInit("TimeText")]
        public Text TimeText;

        [UIFieldInit("LeftAvatar")]
        public AvatarController LeftAvatar;

        [UIFieldInit("LeftText")]
        public LinkImageText LeftText;
        [UIFieldInit("LeftName")]
        public Text LeftName;
        [UIFieldInit("LeftLv")]
        public Text LeftLv;
        [UIFieldInit("LeftVip")]
        public Text LeftVip;
        [UIFieldInit("LeftTextBg")]
        public Image LeftTextBg;

        [UIFieldInit("LeftCommMessageImage")]
        public GameObject LeftCommMessageGo;
        [UIFieldInit("RightCommMessageImage")]
        public GameObject RightCommMessageGo;
        [UIFieldInit("LeftinviteMessageImage")]
        public GameObject LeftinviteMessagego;
        [UIFieldInit("RightinviteMessageImage")]
        public GameObject RightinviteMessagego;

        [UIFieldInit("LeftinviteTextBg")]
        public Image LeftinviteTextBg;
        [UIFieldInit("LeftinviteText")]
        public LinkImageText LeftinviteText;

        [UIFieldInit("RightinviteTextBg")]
        public Image RightinviteTextBg;
        [UIFieldInit("RightinviteText")]
        public LinkImageText RightinviteText;

        [UIFieldInit("RightAvatar")]
        public AvatarController RightAvatar;
        [UIFieldInit("RightText")]
        public LinkImageText RightText;
        [UIFieldInit("RightName")]
        public Text RightName;
        [UIFieldInit("RightLv")]
        public Text RightLv;
        [UIFieldInit("RightVip")]
        public Text RightVip;
        [UIFieldInit("RightTextBg")]
        public Image RightTextBg;
        [UIFieldInit("CFitter")]
        public ContentSizeFitter Fitter;
        [UIFieldInit("agreeBtn")]
        public Button agreeBtn;
        [UIFieldInit("refuseBtn")]
        public Button refuseBtn;

        [UIFieldInit("LIdleNode")]
        public GameObject LIdleNode;
        [UIFieldInit("LRefuseNode")]
        public GameObject LRefuseNode;
        [UIFieldInit("LAcceptNode")]
        public GameObject LAcceptNode;
        [UIFieldInit("RIdleNode")]
        public GameObject RIdleNode;
        [UIFieldInit("RRefuseNode")]
        public GameObject RRefuseNode;
        [UIFieldInit("RAcceptNode")]
        public GameObject RAcceptNode;

        [UIFieldInit("reportBtn")]
        public ButtonEx reportBtn;

        [UIFieldInit("LeftTitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl LeftArenaDanIdentify;
        [UIFieldInit("RightTitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl RightArenaDanIdentify_ArenaDanIdentify;

        public event Action OnSizeChanged;

        public Action isShowChangeAction;

        private readonly string ViewModelName = "ChatMessageView";

        private Message message;
        protected override void OnAwake()
        {
            if (LeftAvatar != null)
            {
                LeftAvatar.OnClick += () =>
                {
                    if (message != null)
                    {
                        GameDocument.Instance.PlayerManager.QueryPlayerInfo(message.sender.PlayerIdx, (baseInfo) =>
                        {
                            var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                            view.SetInfo(baseInfo);
                        });
                    }
                };
            }


            if (reportBtn != null)
            {
                reportBtn.onClick.Add(() =>
                {
                    if (message != null)
                    {
                        GameDocument.Instance.UIManager.ShowUI<ReportView>().SetData(message);
                    }
                });
            }

            agreeBtn?.onClick.Add(() => { if (message.friendMessage != null) { message.friendMessage.AcceptOrRefuse(true); } });
            refuseBtn?.onClick.Add(() => { if (message.friendMessage != null) { message.friendMessage.AcceptOrRefuse(false); } });

        }

        public void OnUpdate()
        {
            if (message.isShow == false)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel(ViewModelName) as ChatMessageView;
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    message.isShow = MonoCommonTools.IsIntersect(view.ScrollView_LoopListView.transform as RectTransform, gameObject.transform as RectTransform);
                    if (message.isShow)
                    {
                        isShowChangeAction?.Invoke();
                    }

                }
            }
            if (message.friendMessage == null) return;

            bool isLeft = message.sender != null && !message.sender.PlayerIdx.Equals(GameDocument.Instance.PlayerManager.PlayerId) && message.friendMessage != null;
            if (isLeft)
            {
                LIdleNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Idle);
                LAcceptNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Accept);
                LRefuseNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Refuse);
            }
            else
            {
                RIdleNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Idle);
                RAcceptNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Accept);
                RRefuseNode.SetActive(message.friendMessage.State == FriendFormRequestData.RequestState.Refuse);
            }
        }

        public void SetData(Message data)
        {
            message = data;
            var player = GameDocument.Instance.PlayerManager;
            TimeGo.gameObject.SetActive(data.sender == null && data.recreceive == null);
            TimeText.text = data.sendTime.ToString();
            RightGo.gameObject.SetActive(data.sender != null && data.sender.PlayerIdx.Equals(player.PlayerId));
            LeftGo.gameObject.SetActive(data.sender != null && !data.sender.PlayerIdx.Equals(player.PlayerId));

            LeftCommMessageGo.SetActive(data.sender != null && !data.sender.PlayerIdx.Equals(player.PlayerId) && data.friendMessage == null);
            if (LeftinviteMessagego != null)
            {
                LeftinviteMessagego.SetActive(data.sender != null && !data.sender.PlayerIdx.Equals(player.PlayerId) && data.friendMessage != null);
                LeftinviteText.text = data.sendText;
            }
            RightCommMessageGo.SetActive(data.sender != null && data.sender.PlayerIdx.Equals(player.PlayerId) && data.friendMessage == null);
            if (RightinviteMessagego != null)
            {
                RightinviteMessagego.SetActive(data.sender != null && data.sender.PlayerIdx.Equals(player.PlayerId) && data.friendMessage != null);
                RightinviteText.text = data.sendText;
            }
            if (data.sender != null)
            {
                Image image = null;
                if (data.sender.PlayerIdx.Equals(player.PlayerId))
                {
                    RightName.text = GameDocument.Instance.PlayerManager.PlayerName;
                    RightText.text = data.sendText;
                    RightLv.text = CommonTools.GetLvlString(GameDocument.Instance.PlayerManager.PlayerLv);
                    RightVip.text = $"VIP{GameDocument.Instance.PlayerManager.VipLevel}";
                    RightAvatar.SetSelfData();
                    RightArenaDanIdentify_ArenaDanIdentify.SetTitle(GameDocument.Instance.PlayerManager.PlayerTitle);
                    image = data.friendMessage == null ? RightTextBg : RightinviteTextBg;
                }
                else
                {
                    LeftName.text = data.sender.Name;
                    LeftText.text = data.sendText;
                    LeftLv.text = CommonTools.GetLvlString(data.sender.Lv);
                    LeftVip.text = $"VIP{ data.sender.VIPLv}";
                    LeftAvatar.SetData(data.sender.AvatarBorder, data.sender.AvatarId, data.sender.AvatarBorderRank);
                    image = data.friendMessage == null ? LeftTextBg : LeftinviteTextBg;
                    LeftArenaDanIdentify.SetTitle(data.sender.TitleId);
                }
                //强制刷新算图片宽度
                Canvas.ForceUpdateCanvases();
                if (image.rectTransform.rect.height > 48)
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 95.1f - 48 + image.rectTransform.rect.height);
                    OnSizeChanged?.Invoke();
                }
                else
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 95.1f);
                    OnSizeChanged?.Invoke();
                }
            }
            else
            {
                MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 30);
                OnSizeChanged?.Invoke();
            }

        }

    }

}
