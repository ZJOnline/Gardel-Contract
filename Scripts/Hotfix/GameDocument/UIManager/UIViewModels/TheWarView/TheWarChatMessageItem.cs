using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GameClass.UI;

namespace ETHotfix
{
    public class TheWarChatMessageItem : UIControllerBase, IUILateUpdator, ILoopListResizableItem<Message>
    {
        private readonly string ViewModelName = "TheWarChatView";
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
        public ButtonEx reportBtn_ButtonEx;
        [UIFieldInit("LeftTheWarJobController")]
        public ETHotfix.TheWarJobController LeftTheWarJobController;
        [UIFieldInit("RightTheWarJobController")]
        public ETHotfix.TheWarJobController RightTheWarJobController;
        [UIFieldInit("System")]
        public UnityEngine.GameObject System;
        [UIFieldInit("SystemText")]
        public GameClass.UI.LinkImageText SystemText;
        [UIFieldInit("SystemTexttBg")]
        public UnityEngine.UI.Image SystemTexttBg_Image;
        [UIFieldInit("SystemTexttBg")]
        public UnityEngine.UI.LayoutElement SystemTexttBg_LayoutElement;

        public event Action OnSizeChanged;

        public Action isShowChangeAction;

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
        public void SetData(Message data)
        {
            message = data;
            ///等于-1表示是自己构造的 系统消息
            if (message.id == -1)
            {
                TimeGo.gameObject.SetActive(false);
                RightGo.gameObject.SetActive(false);
                LeftGo.gameObject.SetActive(false);
                System.gameObject.SetActive(true);
                SystemText.text = message.sendText;
                Image image = SystemTexttBg_Image;
                Canvas.ForceUpdateCanvases();
                if (image.rectTransform.rect.height > 45)
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 45 - 30 + image.rectTransform.rect.height);
                    OnSizeChanged?.Invoke();
                }
                else
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 45f);
                    OnSizeChanged?.Invoke();
                }
            }
            else
            {
                System.gameObject.SetActive(false);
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
                        RightTheWarJobController.SetData(GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.JobTileLevel);
                        RightAvatar.SetSelfData();
                        image = data.friendMessage == null ? RightTextBg : RightinviteTextBg;
                    }
                    else
                    {
                        LeftName.text = data.sender.Name;
                        LeftText.text = data.sendText;
                        LeftLv.text = CommonTools.GetLvlString(data.sender.Lv);
                        int.TryParse(data.sender.ExtInfo, out int Lv);
                        LeftTheWarJobController.SetData(Lv);
                        LeftVip.text = $"VIP{ data.sender.VIPLv}";
                        LeftAvatar.SetData(data.sender.AvatarBorder, data.sender.AvatarId, data.sender.AvatarBorderRank);
                        image = data.friendMessage == null ? LeftTextBg : LeftinviteTextBg;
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

        public void OnLateUpdate()
        {
            if (message.isShow == false)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel(ViewModelName) as TheWarChatView;
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    message.isShow = MonoCommonTools.IsIntersect(view.ScrollView_LoopListView.transform as RectTransform, gameObject.transform as RectTransform);
                    if (message.isShow)
                    {
                        isShowChangeAction?.Invoke();
                    }

                }
            }
        }
    }
}

