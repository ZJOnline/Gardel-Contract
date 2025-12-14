using ETHotfix.GameManager;
using ETModel;
using GameClass;
using GPPlatform;
using LitJson;
using System.Collections.Generic;
using UnityEngine;
using static ETHotfix.UIControllerBase;
using static GPPlatform.ServerList;
using ChannelType = GameClass.ChannelType;

namespace ETHotfix
{
    [UIViewModel("LoginView", EnumUIType.Page, true)]
    public partial class LoginView : UIViewModelBase
    {
        private bool flag;
        protected override void OnAwake()
        {
            TxtVersion.text = "v" + VersionManager.FinalVersion.ToString();
            startGame_ButtonEx.onClick.Add(async () =>
            {
                if (Protocol_Toggle.isOn == false)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[24]);
                    return;
                }
                if (GameDocument.Instance.LoginManager.LoginConnectSucc == false)
                {
                    var loginManager = GameDocument.Instance.LoginManager;
                    string serverIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
                    if (loginManager != null && serverIndex != string.Empty)
                    {
                        foreach (var item in loginManager.serverLists)
                        {
                            if (item.serverIndex.Equals(serverIndex))
                            {
                                if (item.serverState == 6 || item.serverState == 0)
                                {
                                    var RetDescs = JsonMapper.ToObject<List<string>>(item.retDes);
                                    int index = StrLib.ConvertLanguageToPlatformLanguage(GameDocument.Instance.GameLanguage);
                                    if (index < RetDescs.Count)
                                    {
                                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], RetDescs[index], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                                        {
                                            loginManager.isAutoLogin = false;
                                            GameDocument.Instance.LoginManager.Reset();
                                            initView();
                                        });
                                    }
                                }
                                else
                                {
                                    LoginManager.CurServInfo = item;
                                    SDKManager.SetServerID(item.serverIndex);
                                    loginManager.ConnectGameServer(serverIndex, item.serverIpPort);
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        loginManager.ConnectGameServer(string.Empty, "");
                    }
                }
                else
                {
                    GameDocument.Instance.LoginManager.LoginGameServer();
                }
            });

            ServListBtn_ButtonEx.onClick.Add(() =>
            GameDocument.Instance.UIManager.ShowUI<ServerListView>());
            Tips_ButtonEx.onClick.Add(() => { protocolNode.gameObject.SetActive(!protocolNode.gameObject.activeSelf); });
            Close_ButtonEx.onClick.Add(() =>
            { protocolNode.gameObject.SetActive(!protocolNode.gameObject.activeSelf); });
            protocolClose.onClick.Add(() => protocolNode.gameObject.SetActive(!protocolNode.gameObject.activeSelf));
            NoticeBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.LoginManager.GetNotice(); });
            SwitchAccountBtn_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.LoginManager.baseChannelHandler.isSingleLogin == false)
                {
                    if (GameDocument.Instance.LoginManager.baseChannelHandler.curApproach == UserLoginApproach.HyzAccount)
                    {
                        GameDocument.Instance.UIManager.ShowUI<PhoneAccountSwitch>();
                    }
                    else if (GameDocument.Instance.LoginManager.baseChannelHandler.curApproach == UserLoginApproach.HyzGuest)
                    {
                        GameDocument.Instance.UIManager.ShowUI<Switchaccount>().SetEnter(true);
                    }
                    else
                    {
                        GameDocument.Instance.LoginManager.isAutoLogin = false;
                        initView();
                    }
                }
            });
            CgBtn_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<CGVideoPlayerView>().HideClosePlotBtn(); });

            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Ali:
                case GameClass.ChannelType.Xiaomi:
                case GameClass.ChannelType.Heisha:
                case GameClass.ChannelType.Bilibili:
                case GameClass.ChannelType.Firebase:
                    SwitchAccountBtn_ButtonEx.gameObject.SetActive(false);
                    break;
                case GameClass.ChannelType.Hyz:
                    break;
            }
            GameDocument.Instance.LoginManager.DeviceActive();

            Debug.Log(SystemInfo.operatingSystem);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.LoginManager.OnServListUpdate += LoginView_OnServListUpdate;
            initView();
        }



        public async void initView()
        {
            if (Defines.channelType != GameClass.ChannelType.Firebase)
            {
                var agree = PlayerPrefsUtils.GetPrivacy();
                Protocol_Toggle.isOn = agree == 1;
                if (agree != 1)
                {
                    GameDocument.Instance.UIManager.ShowUI<PrivacyView>();

                    await Awaiters.Until(() => GameDocument.Instance.UIManager.IsUIViewShowing<PrivacyView>() == false && PlayerPrefsUtils.GetPrivacy() == 1);
                }
                 agree = PlayerPrefsUtils.GetPrivacy();
                Protocol_Toggle.isOn = agree == 1;
                if (Defines.channelType == ChannelType.Xiaomi)
                {
                    var channel = GameDocument.Instance.LoginManager.baseChannelHandler as XiaomiHandler;
                    channel?.AgreedUserAgreement();
                }else if (Defines.channelType == ChannelType.Heisha)
                {
                    var channel = GameDocument.Instance.LoginManager.baseChannelHandler as HeishaHandler;
                    channel?.AgreedUserAgreement();                    
                }
            }
            else
            {
                Protocol_Toggle.isOn = true;
            }
            flag = false;
            ServListBtn_ButtonEx.gameObject.SetActive(false);
            protocolNode.gameObject.SetActive(false);
            ServName.text = string.Empty;
            startGame_ButtonEx.gameObject.SetActive(false);

            TipImage.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Firebase);
            LoaderChannel.Load();

            SwitchAccountBtn_ButtonEx.gameObject.SetActive(false);

            await GameDocument.Instance.LoginManager.doLogin();
            await Awaiters.Until(() => GameDocument.Instance.LoginManager.serverLists != null && GameDocument.Instance.LoginManager.serverLists.Count > 0);
            GameDocument.Instance.LoginManager.GetNotice();
        }

        private void GetServerListSucess()
        {
            if (GameDocument.Instance.LoginManager.serverLists != null && GameDocument.Instance.LoginManager.serverLists.Count > 0)
            {
                SwitchAccountBtn_ButtonEx.gameObject.SetActive(GameDocument.Instance.LoginManager.baseChannelHandler.isSingleLogin == false);
                if (GameDocument.Instance.LoginManager.baseChannelHandler.curApproach == UserLoginApproach.HyzAccount)
                {
                    SwitchText_LocalizationText.text = GameDocument.Instance.StrLib[45];
                }
                else
                {
                    SwitchText_LocalizationText.text = GameDocument.Instance.StrLib[314];
                }

                startGame_ButtonEx.gameObject.SetActive(true);
                LoaderChannel?.gameObject.SetActive(false);
            }
            PlatformInterface.NewUserReport(VersionManager.FinalVersion, $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}", "4", 0);
        }

        private void LoginView_OnServListUpdate()
        {
            flag = true;
            var loginManager = GameDocument.Instance.LoginManager;
            string serverIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
            if (serverIndex != string.Empty)
            {
                bool find = false;
                foreach (var item in loginManager.serverLists)
                {
                    if (item.serverIndex.Equals(serverIndex))
                    {
                        find = true;
                        RefreshServerInfo(item);
                        break;
                    }
                }
                if (find == false && loginManager.serverLists.Count > 0)
                {
                    RefreshServerInfo(loginManager.serverLists[0]);
                }
            }
            else
            {
                if (loginManager.serverLists.Count > 0)
                {
                    RefreshServerInfo(loginManager.serverLists[0]);
                }
            }
            GetServerListSucess();
        }

        public void RefreshServerInfo(ServerInfo serverInfoItem)
        {
            flag = true;
            PlayerPrefsTool.SERVER_INDEX.SetValue(serverInfoItem.serverIndex);
            ServName.text = serverInfoItem.serverName;
            ServListBtn_ButtonEx.gameObject.SetActive(true);
            Servstatus.SetSprite(UISpriteLoader.LoginView._dl_weihu);
            switch (serverInfoItem.serverState)
            {
                case 1:
                    Servstatus.SetSprite(UISpriteLoader.LoginView._dl_baoman);
                    break;
                case 2:
                    Servstatus.SetSprite(UISpriteLoader.LoginView._dl_yongji);
                    break;
                case 3:
                case 4:
                    Servstatus.SetSprite(UISpriteLoader.LoginView._dl_tongchang);
                    break;
                default:
                    Servstatus.SetSprite(UISpriteLoader.LoginView._dl_weihu);
                    break;
            }
        }
        protected override void OnHide()
        {
            flag = false;
            GameDocument.Instance.LoginManager.OnServListUpdate -= LoginView_OnServListUpdate;
        }
    }
}