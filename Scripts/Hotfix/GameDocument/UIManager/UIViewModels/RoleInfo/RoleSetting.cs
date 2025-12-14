using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using GPPlatform;
using GameClass;
using Jing.ULiteWebView;

namespace ETHotfix
{
    public class RoleSetting : UIControllerBase
    {
        [UIFieldInit("exchangeCodeBtn")]
        public Button exchangeCodeBtn;

        [UIFieldInit("ViewSetBtn")]
        public Button ViewSetBtn;

        [UIFieldInit("LanguageBtn")]
        public Button LanguageBtn;

        [UIFieldInit("registeButton")]
        public Button registeButton;

        [UIFieldInit("SwitchAccount")]
        public Button SwitchAccount;

        [UIFieldInit("VerifiedButton")]
        public Button VerifiedButton;

        [UIFieldInit("ModifyPassButton")]
        public Button ModifyPassButton;

        [UIFieldInit("FeedBtn")]
        public Button FeedBtn;

        [UIFieldInit("Soundeffect")]
        public Toggle Soundeffect;

        [UIFieldInit("music")]
        public Toggle music;

        [UIFieldInit("Temp")]
        public GameObject Temp;

        [UIFieldInit("id")]
        public Text idText;

        [UIFieldInit("IdCard")]
        public Text IdCard;


        [UIFieldInit("realName")]
        public Text realName;

        [UIFieldInit("CerInfo")]
        public GameObject CerInfo;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Avatar")]
        public AvatarController Avatar;

        [UIFieldInit("pushToggle")]
        public UnityEngine.UI.Toggle pushToggle;

        [UIFieldInit("TitleIdentifyControl")]
        public TitleIdentifyControl TitleIdentifyControl;

        [UIFieldInit("Image")]
        public CImage Image;

        [UIFieldInit("GuestImage")]
        public CImage GuestImage;
        [UIFieldInit("PhoneImage")]
        public CImage PhoneImage;
        [UIFieldInit("PhoneTitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl PhoneTitleIdentifyControl_TitleIdentifyControl;
        [UIFieldInit("PhoneTitleIdentifyControl")]
        public UnityEngine.UI.HorizontalLayoutGroup PhoneTitleIdentifyControl_HorizontalLayoutGroup;
        [UIFieldInit("PhoneAvatarController")]
        public ETHotfix.AvatarController PhoneAvatarController;
        [UIFieldInit("PhoneGameName")]
        public UnityEngine.UI.Text PhoneGameName;
        [UIFieldInit("PhoneName")]
        public UnityEngine.UI.Text PhoneName;
        [UIFieldInit("PhoneIdCard")]
        public UnityEngine.UI.Text PhoneIdCard_Text;
        [UIFieldInit("PhoneIdCard")]
        public UnityEngine.UI.ContentSizeFitter PhoneIdCard_ContentSizeFitter;
        [UIFieldInit("PhoneSwitchAccount")]
        public CImage PhoneSwitchAccount_Image;
        [UIFieldInit("PhoneSwitchAccount")]
        public ButtonEx PhoneSwitchAccount_ButtonEx;

        [UIFieldInit("closemainlinePlotToggle")]
        public UnityEngine.UI.Toggle closemainlinePlotToggle;



        protected override void OnAwake()
        {
            exchangeCodeBtn.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ExchangeView>());
            ViewSetBtn.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ViewSetting>());
            LanguageBtn.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<LanguageSetting>());
            registeButton.onClick.Add(() =>
            {
                switch (Defines.channelType)
                {
                    case GameClass.ChannelType.Hyz: { GameDocument.Instance.UIManager.ShowUI<RegisterAccount>(); } break;
                    case GameClass.ChannelType.Firebase: { GameDocument.Instance.UIManager.ShowUI<CorrectAccountView>(); } break;
                }
            });
            SwitchAccount.onClick.Add(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[337], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                 {
                     if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         GameDocument.Instance.LoginManager.isAutoLogin = false;
                         GameDocument.Instance.ResetToLoginview();
                         GameDocument.Instance.LoginManager.DisconnectGameServer();
                         GameDocument.Instance.UIManager.ShowUI<Switchaccount>().SetEnter(true);

                     }
                 });

            });

            PhoneSwitchAccount_ButtonEx.onClick.Add(() => 
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[337], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                {
                    if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        GameDocument.Instance.LoginManager.isAutoLogin = false;
                        GameDocument.Instance.ResetToLoginview();
                        GameDocument.Instance.LoginManager.DisconnectGameServer();
                    }
                });
            });

            VerifiedButton.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<Certification>().SetData(true));
            ModifyPassButton.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ModifyPassword>());
            Soundeffect.onValueChanged.Add((isOn) =>
            {
                AudioManager.SetSFXOn(isOn);
            });
            music.onValueChanged.Add((isOn) =>
            {
                AudioManager.SetBGMOn(isOn);
            });

            pushToggle.onValueChanged.Add((isOn) =>
            {
                GameDocument.Instance.PlayerManager.PushSetting(isOn, () =>
                 {
                     PlayerPrefsTool.PushSetting.SetValue(isOn ? 1 : 0);
                 });
            });

            closemainlinePlotToggle.onValueChanged.Add((isOn) =>
            {
                if (GameDocument.Instance.PlayerManager.CloseMainlinePlot != !isOn)
                {
                    if (!isOn)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[10093], GameDocument.Instance.StrLib[10095], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (flag) =>
                        {
                            if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.PlayerManager.CloseMainlinePlot = !isOn;
                            }
                            else
                            {
                                closemainlinePlotToggle.isOn = !isOn;
                            }
                        }, null, null, 10096);

                    }
                    else
                    {
                        GameDocument.Instance.PlayerManager.CloseMainlinePlot = !isOn;
                    }
                }
            });


            LanguageBtn.gameObject.SetActive(!GameDocument.Instance.GameConfig.lockmultilingual);
        }


        protected override void OnShow()
        {

            PhoneImage.gameObject.SetActive(false);
            GuestImage.gameObject.SetActive(false);

            PhoneImage.gameObject.SetActive(Defines.channelType != GameClass.ChannelType.Firebase && Defines.HyzPhoneAccount);

            GuestImage.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Firebase || !Defines.HyzPhoneAccount);

            var loginManager = GameDocument.Instance.LoginManager;
            loginManager.OnbindidcardUpdate += Login_OnbindidcardUpdate;
            loginManager.updateUserAccount += LoginManager_updateUserAccount;
            Name.text = GameDocument.Instance.PlayerManager.PlayerName;
            PhoneGameName.text = GameDocument.Instance.PlayerManager.PlayerName;
            TitleIdentifyControl.SetTitle(GameDocument.Instance.PlayerManager.PlayerTitle);
            PhoneTitleIdentifyControl_TitleIdentifyControl.SetTitle(GameDocument.Instance.PlayerManager.PlayerTitle);
            ModifyPassButton.gameObject.SetActive(false);
            Init();
            Soundeffect.isOn = PlayerPrefsTool.Sound_ON.GetValue() == 1;
            music.isOn = PlayerPrefsTool.MUSIC_ON.GetValue() == 1;
            pushToggle.isOn = PlayerPrefsTool.PushSetting.GetValue() == 1;
            closemainlinePlotToggle.isOn = GameDocument.Instance.PlayerManager.CloseMainlinePlot == false;
            Avatar.SetSelfData();
            PhoneAvatarController.SetSelfData();
            LoginManager_updateUserAccount();
            pushToggle.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Firebase && Defines.iOSPlatform);
            VerifiedButton.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Hyz && GameDocument.Instance.LoginManager.accountInfo.Certification == false);
            SwitchAccount.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Hyz);
            ModifyPassButton.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Hyz && !TouristsRegisterExtension.IsTouristRegisterAccount(loginManager.accountInfo.Account));
            registeButton.gameObject.SetActive(Defines.channelType == GameClass.ChannelType.Hyz && TouristsRegisterExtension.IsTouristRegisterAccount(loginManager.accountInfo.Account) ||
               Defines.channelType == GameClass.ChannelType.Hyz && !loginManager.accountInfo.Account.Contains("@") ||
               Defines.channelType == GameClass.ChannelType.Firebase && PlatformAPISetting.Channel == GPPlatform.ChannelType.Hyz);
            CerInfo.SetActive(Defines.channelType == GameClass.ChannelType.Hyz && GameDocument.Instance.LoginManager.accountInfo.Certification == true);
        }

        private void LoginManager_updateUserAccount()
        {
            var loginManager = GameDocument.Instance.LoginManager;
            switch (Defines.channelType)
            {

                case GameClass.ChannelType.Firebase:
                    {
                        if (PlatformAPISetting.Channel == GPPlatform.ChannelType.Hyz && TouristsRegisterExtension.IsTouristRegisterAccount(loginManager.accountInfo.Account) ||
                PlatformAPISetting.Channel == GPPlatform.ChannelType.Hyz && !loginManager.accountInfo.Account.Contains("@"))
                        {
                            idText.gameObject.SetActive(false);
                            Temp.gameObject.SetActive(true);
                            registeButton.gameObject.SetActive(true);
                            ModifyPassButton.gameObject.SetActive(false);
                        }
                        else
                        {
                            idText.gameObject.SetActive(true);
                            idText.text = GameDocument.Instance.PlayerManager.PlayerShortId.ToString();
                            Temp.gameObject.SetActive(false);
                            registeButton.gameObject.SetActive(false);
                            VerifiedButton.gameObject.SetActive(false);
                        }
                    }
                    break;
                case GameClass.ChannelType.Hyz:
                    if (TouristsRegisterExtension.IsTouristRegisterAccount(loginManager.accountInfo.Account) || !loginManager.accountInfo.Account.Contains("@"))
                    {
                        idText.gameObject.SetActive(false);
                        Temp.gameObject.SetActive(true);
                        registeButton.gameObject.SetActive(true);
                        ModifyPassButton.gameObject.SetActive(false);
                    }
                    else
                    {
                        idText.gameObject.SetActive(true);
                        idText.text = loginManager.accountInfo.Account;
                        Temp.gameObject.SetActive(false);
                        registeButton.gameObject.SetActive(false);
                        ModifyPassButton.gameObject.SetActive(true);
                    }
                    break;
                default: 
                    {
                        {
                            idText.gameObject.SetActive(true);
                            idText.text = GameDocument.Instance.PlayerManager.PlayerShortId.ToString();
                            Temp.gameObject.SetActive(false);
                            registeButton.gameObject.SetActive(false);
                            VerifiedButton.gameObject.SetActive(false);
                        }
                    }
                    break;
            }
        }

        async void Init(bool shownotic = false)
        {
            if (!AntiAddictController.Enabled)
            {
                goto TAB_OLDCHECK;
            }
            GetAntiInfo.Output info = await AntiAddictController.Refresh();
            if (info == null)
            {
                goto TAB_OLDCHECK;
            }
            else
            {
                switch (info.state)
                {
                    case 1:
                        VerifiedButton.gameObject.SetActive(false);
                        CerInfo.gameObject.SetActive(true);
                        IdCard.gameObject.SetActive(false);
                        Image.gameObject.SetActive(false);
                        realName.text = GameDocument.Instance.StrLib[9501];     // "认证中";
                        return;
                    case 3:
                    case 4:
                        VerifiedButton.gameObject.SetActive(true);
                        CerInfo.gameObject.SetActive(false);
                        return;
                    case 5:
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9502]/*"实名认证失败已达3次,请重新登录"*/, MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.ResetToLoginview();
                                GameDocument.Instance.LoginManager.DisconnectGameServer();
                                GameDocument.Instance.UIManager.ShowUI<Switchaccount>().SetEnter(true);
                            }
                        });
                        return;
                    default:
                        //if (shownotic)
                        //{
                        //    if (info.identity == 1)
                        //    {
                        //        await AntiAddictController.AntiAddictHandler.ShowAntiAddictTouristBox();
                        //    }
                        //    else if (info.identity == 2)
                        //    {
                        //        await AntiAddictController.AntiAddictHandler.ShowAntiAddictEffectBox();
                        //    }
                        //}
                        goto TAB_OLDCHECK;
                }
            }
        TAB_OLDCHECK:
            var login = GameDocument.Instance.LoginManager;
            if (login != null && login.accountInfo != null)
            {
                VerifiedButton.gameObject.SetActive(login.accountInfo.Certification == false);
                CerInfo.gameObject.SetActive(login.accountInfo.Certification == true);
                if (login.accountInfo.Certification)
                {
                    IdCard.gameObject.SetActive(login.accountInfo.BindIDNumber != null);
                    Image.gameObject.SetActive(true);
                    if (login.accountInfo.BindIDNumber != null)
                    {
                        IdCard.text = login.accountInfo.BindIDNumber.Substring(0, 3) + "*************" + login.accountInfo.BindIDNumber.Substring(login.accountInfo.BindIDNumber.Length - 2, 2);
                        PhoneIdCard_Text.text = IdCard.text;
                    }
                    realName.text = login.accountInfo.RealName;
                    PhoneName.text= login.accountInfo.RealName; 
                }
            }
        }

        private void Login_OnbindidcardUpdate(bool success)
        {
            Init(true);
        }
        protected override void OnHide()
        {
            GameDocument.Instance.LoginManager.OnbindidcardUpdate -= Login_OnbindidcardUpdate;
            GameDocument.Instance.LoginManager.updateUserAccount -= LoginManager_updateUserAccount;
        }
    }

}
