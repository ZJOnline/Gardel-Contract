using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using GPPlatform;
using HotfixExcel;
using LitJson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using static ETHotfix.UIObject;
using static GPPlatform.ServerList;

namespace ETHotfix.GameManager
{
    public class Notice
    {
        public List<string> noticeCont { get; set; }
        public int noticeId { get; set; }
        public List<string> noticeTitle { get; set; }
    }


    public class LoginManager : GameDocManagerBase
    {
        private bool _isLoginLoading;
        public List<Notice> AllNoticetList;
        public delegate void OnServListHandle();
        public event OnServListHandle OnServListUpdate;

        public delegate void OnbindidcardHandle(bool success);
        public event OnbindidcardHandle OnbindidcardUpdate;

        public delegate void updateUserAccountHandle();
        public event updateUserAccountHandle updateUserAccount;

        public AccountInfo accountInfo { get { return SDKManager.AccountInfo; } }

        public static string ServerIndex = string.Empty;
        public static ServerInfo CurServInfo = null;
        public List<ServerInfo> serverLists;

        public BaseChannelHandler baseChannelHandler;

        public bool LoginSucess = false;

        public bool LoginConnectSucc = false;
        private string _lastIpAdress;

        public GPCommon.Timer CheckNewVersionTimer;

        public bool CancelBind;
        public string AntiBindIdName;
        public string AntiBindIdId;

        public static int HyzAccountOperating = 0;//0 关闭 1快速注册 2账号登录

   
        private Hotfix_GameConfig gameConfig;

        public bool isAutoLogin = true;
        public void SetHyzLoginUserInput(HyzLoginUserInput input)
        {
            var HyzHandler = GameDocument.Instance.LoginManager.baseChannelHandler as HyzHandler;
            HyzHandler.SetHyzLoginUserInput(input);
            GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.HyzAccount);
        }

        public string UrlStr = string.Empty;

        private BaseChannelHandler BaseChannelHandler;
        protected override void OnInit()
        {
            //UrlStr = NetworkHelper.UrlStrToIpStr(PlatformAPISetting.LoginServerInfo.Url);
            //以上逻辑在集群服务上有问题··
            Debug.Log(NetworkHelper.UrlStrToIpStr(PlatformAPISetting.LoginServerInfo.Url));
            Debug.Log(NetworkHelper.UrlStrToIpStr(PlatformAPISetting.AccountServerInfo.Url));
            gameConfig = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_GameConfig>()["id"][1];
            UrlStr = PlatformAPISetting.LoginServerInfo.Url;
            Debug.Log($"UrlStr===>{UrlStr}");
            ServerIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
            AllNoticetList = new List<Notice>();
         
            EventManager.Regist(EventId.SessionConnectSucc, ConnectSucc);
            EventManager.Regist(EventId.SessionConnectError, ConnectError);
            AntiAddictHandler antiAddict = (AntiAddictHandler)AntiAddictController.AntiAddictHandler;
            antiAddict.OnInputCardResult += AntiAddictView;
            antiAddict.OnShowAntiAddictTourist += AntiAddict_OnShowAntiAddictTourist;
            antiAddict.OnShowAntiAddictEffectBox += AntiAddict_OnShowAntiAddictEffectBox;
            antiAddict.OnShowAntiAddictTips += AntiAddict_OnShowAntiAddictTips;
            antiAddict.ShowBindCardAction += ShowCardInfo;
            Debug.Log(Defines.channelType.ToString());
            baseChannelHandler= BaseChannelHandler.GetChannelHandler();
        }

        public void SetChooseLogin(UserLoginApproach loginApproach)
        {
            GameDocument.Instance.LoginManager.baseChannelHandler.UserChoose(loginApproach);
            PlayerPrefsUtils.SetUserLoginType((int)loginApproach);
        }
      

        public ServerInfo GetServerInfoByIndex(int Index)
        {
            var index = Index.ToString();
            if (serverLists != null)
            {
                return serverLists.FirstOrDefault(s => s.serverIndex == index);
            }
            return null;
        }
        public string GetServerNameByIndex(int index)
        {
            ServerInfo info = GetServerInfoByIndex(index);
            //if (info == null)
            //    Debug.Log("serverId==>> " + index + "  is null");
            return info == null ? string.Empty : info.serverName;
        }

        private async Task AntiAddict_OnShowAntiAddictTips(int arg1, string arg2)
        {
            MessageBox.Invoke(GameDoc.StrLib[333], arg2, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
            {

            });
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();
            await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
        }

        private async Task<AntiBindIdCard.Output> ShowCardInfo(AntiBindIdCard.Output output)
        {

            if (output.IsSuccess())
            {
                accountInfo.Certification = true;
                accountInfo.BindIDNumber = AntiBindIdId;
                accountInfo.RealName = AntiBindIdName;
                Debug.Log($"{accountInfo.ToString()}");
                var Birthday = string.Empty;
                if (accountInfo.BindIDNumber.Length == 18)//处理18位的身份证号码从号码中得到生日和性别代码
                {
                    Birthday = accountInfo.BindIDNumber.Substring(6, 4) + "-" + accountInfo.BindIDNumber.Substring(10, 2) + "-" + accountInfo.BindIDNumber.Substring(12, 2);
                }
                if (accountInfo.BindIDNumber.Length == 15)
                {
                    Birthday = "19" + accountInfo.BindIDNumber.Substring(6, 2) + "-" + accountInfo.BindIDNumber.Substring(8, 2) + "-" + accountInfo.BindIDNumber.Substring(10, 2);
                }
                var age = CommonTools.CalculateAge(Birthday);
                if (age < 18)
                {
                    MessageBox.Invoke(GameDoc.StrLib[5001019]);
                }
                else
                {
                    MessageBox.Invoke(GameDoc.StrLib[5001020]);
                }
            }
            else
            {
                MessageBox.Invoke(output.RetDesc);
            }
            await Awaiters.Until(() => { return GameDocument.Instance.UIManager.IsUIViewShowing<MessageBox>() == false; });
            return output;
        }

        private async Task AntiAddict_OnShowAntiAddictEffectBox()
        {//Todo StrRes 
         // MessageBox.Invoke(GameDoc.StrLib[333], "您当前的身份为未成年人，每日只能游戏1.5小时请注意休息", MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) => { });
            MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[262], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) => { });
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();
            await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
        }

        private async Task AntiAddict_OnShowAntiAddictTourist()
        {//Todo StrRes 
         //MessageBox.Invoke(GameDoc.StrLib[333], "当前为游客体验模式，体验时间不超过1小时，不能充值和消费", MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) => { });
            MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[263], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) => { });
            var view = GameDocument.Instance.UIManager.ShowUI<MessageBox>();
            await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
        }

        private async Task<BindIdCardResult> AntiAddictView()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<Certification>();
            view.SetData(false);
            await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
            return new BindIdCardResult() { CancelBind = CancelBind, RealName = AntiBindIdName, IdCard = AntiBindIdId };
        }
    
        public override void Reset()
        {
            Debug.Log("LoginManager Reset");
            if (!_isLoginLoading)
            {
                DisconnectGameServer();
                _isLoginLoading = false;
                AllNoticetList.Clear();
                LoginSucess = false;
                CheckNewVersionTimer?.TryKill();
                ServerIndex = string.Empty;
                CurServInfo = null;
                serverLists.Clear();
                _lastIpAdress = string.Empty;
                CancelBind = false;
                AntiBindIdName = string.Empty;
                AntiBindIdId = string.Empty;
                HyzAccountOperating = 0;
                SDKManager.Logout();
            }
        }

        bool isAntiIng;
        public async void LoginGameServer()
        {
            try
            {

                if (isAntiIng == false)
                {
                    isAntiIng = true;
                    var request = await AntiAddictController.StartAntiAddictFlow();
                    isAntiIng = false;
                    if (request.IsSuccess())
                    {
                        if (request.state == 1)
                        {
                            MessageBox.Invoke(GameDoc.StrLib[333], GameDocument.Instance.StrLib[9503]/*"当前处于防沉迷认证中，请注意控制游戏时间"*/, MessageBox.MessageBoxStyleFlag.BTN_OK, (state) =>
                            {
                                if (state == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    RealLogin();
                                }
                            });
                        }
                        else
                        {
                            RealLogin();
                        }
                    }
                    else if (request.fcmStatus == 5)//重新登录
                    {
                        GameDocument.Instance.LoginManager.isAutoLogin = false;
                        GameDocument.Instance.LoginManager.Reset();
                        var loginview = GameDoc.UIManager.GetUIViewModel<LoginView>();
                        if (loginview != null && loginview.UIState == EnumViewState.Shown)
                        {
                            loginview.initView();
                        }
                        else
                        {
                            GameDoc.UIManager.ShowUI<LoginView>().initView();
                        }

                    }
                    else
                    {
                        //-1：用户取消绑定,不做其他操作
                        if (request.retCode != -1)
                        {
                            MessageBox.Invoke(GameDoc.StrLib[333], request.RetDesc, MessageBox.MessageBoxStyleFlag.BTN_OK);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private async void RealLogin()
        {
            var response = await SendLogin();
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CommonTools.DoResetNowTime(response.ServerTime);
                CommonTools.SetServerTimeZone(response.ServerTimeZone);
                PlatformInterface.NewUserReport(VersionManager.FinalVersion, $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}", "5", 0, CurServInfo == null ? "-1" : CurServInfo.serverIndex);
            }
            if (!LoginSucess)
            {
                ETModel.Proto.MessageSendHelper.ClearResend();
                MessageSendHelper.ClearResend();
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    LoginSuccess();
                }
                else
                {
                    LoginFail(response);
                }
            }
            else//执行闪断逻辑
            {
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    ResumeLoginSuccess();
                }
                else
                {
                    ResumeLoginFail(response);
                }
            }
        }

        async ETTask<SC_Login> SendLogin()
        {
            MakeVersionConfigKey(out string versionConfKey);
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.Login);
            var response = await MessageSendHelper.CsLogin(new CS_Login()
            {
                Token = accountInfo.Token,
                UserId = accountInfo.UserId,
                ClientData = new ClientData()
                {
                    Device = SystemInfo.deviceModel,
                    Platform = PlatformAPISetting.Platform,
                    MacAddr = SystemInfo.deviceUniqueIdentifier,
                    Channel = PlatformAPISetting.Channel.ToString(),
                    IsWify = Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork,
                    Language = (LanguageEnum)StrLib.ConvertLanguageToPlatformLanguage(GameDoc.GameLanguage),
                    ClientVersion = VersionManager.FinalVersion,
                    SourceId = SDKManager.SourceId,
                    ClientVersionType = versionConfKey
                },
                IsResume = LoginSucess
            });
            return response;
        }

        async void LoginSuccess()
        {
            if (_isLoginLoading)
            {
                GameDocument.Instance.ResetToLoginview(false);
            }
            EventManager.Dispatch(HotfixEventId.OnLoginSuccess);
            GameDocument.Instance.SendPing();
            _isLoginLoading = true;
        
            bool isNeedPlayCg = gameConfig.loginautoplayercg && string.IsNullOrEmpty(PlayerPrefsUtils.GetString(PlayerPrefsUtils.CgPlayedKey));

            LoadingView.ViewStyle loadingStyle = isNeedPlayCg ? LoadingView.ViewStyle.Function : LoadingView.ViewStyle.Normal;
            LoadingView.ViewSubStyle loadingSubStyle = isNeedPlayCg ? LoadingView.ViewSubStyle.CGLoading : LoadingView.ViewSubStyle.None;
            DateTime dt_start = DateTime.Now;
            await SceneSwitcher.BeginSwitch("MainScene", loadingStyle, loadingSubStyle, GetInitManagerTask(isNeedPlayCg).ToArray());
            PlatformInterface.NewUserReport(VersionManager.FinalVersion, $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}", "6",
                Convert.ToInt64((DateTime.Now - dt_start).TotalMilliseconds), CurServInfo == null ? "-1" : CurServInfo.serverIndex);
            _isLoginLoading = false;

            if (isNeedPlayCg)
            {
                PlayCG(LoginExtraHandle);
            }
            else
            {
                LoginExtraHandle();
            }

            CheckNewVersionTimer = GPCommon.Timer.EndlessRepeat(300, CheckVersion);
            LoginSucess = true;
            GameDoc.IsLoginFlowOver = true;
            isAutoLogin = true;
            BindDevice();
        }

        void LoginFail(SC_Login response)
        {
            DisconnectGameServer();
            if (response.RetCode.RetCode_ == RetCodeEnum.RseLoginAccountLock ||
                response.RetCode.RetCode_ == RetCodeEnum.RceKickOutBanned)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1000019], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {
                    SDKManager.Logout();
                    isAutoLogin = false;
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<LoginView>();
                    if (view != null && view.UIState == EnumViewState.Shown)
                    {
                        Reset();
                        view.initView();
                    }
                    else
                    {
                        GameDocument.Instance.ResetToLoginview();
                    }
                });
                return;
            }
            if (response.RetCode.RetCode_ == RetCodeEnum.RceLoginClientVersionError)//因版本号不匹配登录失败
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[2834], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag1) =>
                {
                    Application.Quit();
                });
            }
            else if (response.RetCode.RetCode_ == RetCodeEnum.RceLoginLoginTooFast)//一秒内频繁重连
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                {
                    if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        ReconnectGameServer();
                    }
                    else if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                    {
                        GameDocument.Instance.ResetToLoginview();
                    }
                }, GameDocument.Instance.StrLib[90], GameDocument.Instance.StrLib[91]);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                GetServerlist();
            }
        }

        async void ResumeLoginSuccess()
        {
            ETModel.Proto.MessageSendHelper.ResendMsg();
            MessageSendHelper.ResendMsg();
            await InitManagerRequest1((progress) => { });
            await InitManagerRequest2((progress) => { });
            GameDoc.IsLoginFlowOver = true;
            GameDoc.RevertManager();
            GameDoc.UIManager.RevertUI();
            EventManager.Dispatch(HotfixEventId.OnModuleReconnect);
        }

        void ResumeLoginFail(SC_Login response)
        {
            DisconnectGameServer();
            if (response.RetCode.RetCode_ == RetCodeEnum.RceLoginClientVersionError)//因版本号不匹配登录失败
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[2834], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag2) =>
                {
                    Application.Quit();
                });
            }
            else if (response.RetCode.RetCode_ == RetCodeEnum.RceLoginLoginTooFast)//一秒内频繁重连
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                {
                    if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        ReconnectGameServer();
                    }
                    else if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                    {
                        GameDocument.Instance.ResetToLoginview();
                    }
                }, GameDocument.Instance.StrLib[90], GameDocument.Instance.StrLib[91]);
            }
            else
            {
                LoginView loginView = GameDoc.UIManager.GetUIViewModel<LoginView>();
                if (loginView == null || loginView.UIState == UIObject.EnumViewState.Hidden)
                {
                    SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_OK, (flag3) =>
                    {
                        GameDocument.Instance.ResetToLoginview();
                    }, GameDocument.Instance.StrLib[91]);
                }
            }
        }


        private List<Func<Action<float>, ETTask>> GetInitManagerTask(bool isPlayCg)
        {
            List<Func<Action<float>, ETTask>> result = new List<Func<Action<float>, ETTask>>();
            if (isPlayCg)
            {
                result.Add(PrepareCG);
            }
            result.Add(InitManagerRequest1);
            result.Add(InitManagerRequest2);
            result.Add(PreloadConfig);
            result.Add(PreloadUIViewModel);

            return result;
        }

        private async ETTask PrepareCG(Action<float> setprogress)
        {
            CGVideoPlayerView.IsPrepareHot = true;
            GameDocument.Instance.UIManager.ShowUI<CGVideoPlayerView>();
            await Awaiters.NextFrame;
            setprogress(1f);
        }

        async void PlayCG(Action callBack)
        {
            Debug.Log("CgPlayed");
            PlayerPrefsUtils.AddVale(PlayerPrefsUtils.CgPlayedKey, "1");
            CGVideoPlayerView cgPlayerView = GameDoc.UIManager.GetUIViewModel<CGVideoPlayerView>();
            cgPlayerView.PlayEnd = callBack;
            cgPlayerView.StopHot();
        }

        void LoginExtraHandle()
        {
            PlatformInterface.NewUserReport(VersionManager.FinalVersion, $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}", "7", 0, CurServInfo == null ? "-1" : CurServInfo.serverIndex);
            PlayerPrefs.SetString("NEWUSERREPORT", "true");
            PlayerPrefs.Save();
            if (GameDocument.Instance.NewbeeGuideManager.HasNewbeeInstance(GameDocument.Instance.GameConfig.virtualfightnewbeeid))
            {
                GameDocument.Instance.MainLineManager.ShowChapterId = GameDocument.Instance.MainLineManager.CurChapterId;
                GameDocument.Instance.UIManager.ShowUI<MainLineView>();
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<MainView>();
                if (GameDoc.PlayerManager.PlayerLv >= GameDoc.GameConfig.loginpoplevellimit)
                {
                    if (GameDoc.CumuSignInManager.CanSign)
                        GameDoc.ActivityManager.ShowAcitivty(GameDocument.Instance.ActivityManager.CumuSignInActivity);
                }

                if ((GameDoc.ActivityManager.WishWellActivity != null) && GameDoc.ActivityManager.WishWellActivity.NeedPopBanner)
                {
                    GameDoc.UIManager.ShowWindowWithSequence<WishWellBanner>();
                }
                EventManager.Dispatch(HotfixEventId.OnLoginExtraExcuted);
            }
            EventManager.Dispatch(HotfixEventId.OnModuleReconnect);
        }

        private void MakeVersionConfigKey(out string serverVersionConfigKey)
        {
            serverVersionConfigKey = $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}";
        }

        //配置预解析
        private async ETTask PreloadConfig(Action<float> setprogress)
        {
            GameDocument.Instance.ExcelLoader.GetExcelData<PetSkillLevelConfig>();
            GameDocument.Instance.ExcelLoader.GetExcelData<PetSkillConfig>();
            setprogress(0.2f);
            await Awaiters.NextFrame;

            GameDocument.Instance.ExcelLoader.GetExcelData<BuffConfig>();
            setprogress(0.6f);
            await Awaiters.NextFrame;

            GameDocument.Instance.ExcelLoader.GetExcelData<FightMake>();
            setprogress(0.8f);
            await Awaiters.EndOfFrame;
            setprogress(1f);
        }

        private async ETTask PreloadUIViewModel(Action<float> progress)
        {
            List<UISetting> configs = GameDoc.ExcelLoader.GetExcelData<Excel.UISetting>().ToList();
            int count = configs.Count;
            for (var i = 0; i < count; i++)
            {
                var config = configs[i];
                if (config.preloadlevel == 1)
                {
                    Debug.Log($"<color=#00ff00>(Lv1)预加载UI[{config.uiname}] AssetBundle资源</color>");
                    await GameDoc.UIManager.PreloadUIAssetBundle(config.uiname);
                }
                else if (config.preloadlevel == 2)
                {
                    Debug.Log($"<color=#00ff00>(Lv2)预加载UI[{config.uiname}] AssetBundle资源</color>");
                    GameDoc.UIManager.PreInitVM(config.uiname);
                    await Awaiters.NextFrame;
                }
                progress(i / (float)count);
            }
            GameDocument.Instance.UIManager.AddNavagateQueue(typeof(MainView));
        }

        private async ETTask InitManagerRequest1(Action<float> setProgress)
        {
            try
            {
                await Awaiters.Until(() => GameDoc.PlayerManager.HasPlayerBaseInfo);
                GameDoc.RechargeManager.InitStore();
                GameDoc.RechargeManager.GetRechargeInfo();
                GameDoc.PetViewManager.IsGetAllPetData = false;
                GameDoc.RuneManager.IsInitRunePackage = false;
                GameDoc.PetViewManager.PetBagInitSend();
                GameDoc.FeatManager.GetFeatsInfo();
                await Awaiters.Until(() => GameDoc.PetViewManager.IsGetAllPetData);
                setProgress(0.4f);
                GameDoc.RuneManager.TryPackageRuneInit();
                await Awaiters.Until(() => GameDoc.RuneManager.IsInitRunePackage);
                setProgress(0.6f);
                GameDoc.PetGemManager.TryPetGemBagInit();
                await Awaiters.Until(() => GameDoc.PetGemManager.IsInitPackage);
                setProgress(0.8f);
                await Awaiters.NextFrame;

                GameDoc.PetViewManager.PetDebrisInitSend();
                await GameDoc.TimeLimitGiftManager.GetAllTimeLimitGift();
                GameDoc.AncientCallManager.ReqClaimAncient();
                setProgress(1f);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

            await new WaitForEndOfFrame();
        }

        private async ETTask InitManagerRequest2(Action<float> setprogress)
        {
            try
            {
                await Awaiters.Until(() => GameDoc.PlayerManager.HasPlayerBaseInfo);
                GameDoc.PrepareWarManager.GetTeamInfo();
                GameDoc.BagManager.GetBagInfo();
                GameDoc.FriendManager.GetFriendInfo();
                setprogress(0.2f);
                await Awaiters.NextFrame;

                GameDoc.MistBattleManager.UpdateMistLevel();
                GameDoc.MissionManager.GetMissionAchievementInfo();
                //GameDoc.MissionManager.ClaimGrowthTrackInfo();
                GameDoc.GrowthTrackManager.ClaimGrowthTrack();
                GameDoc.MailManager.OpenMailView();
                setprogress(0.4f);
                await Awaiters.NextFrame;

                GameDoc.ExchangeManager.InitExchangeItems();
                GameDoc.ResourceBattleManager.GetClaimResCopy();
                GameDoc.ShopManager.InitReqShop();
                GameDoc.FeedbackManager.GetRedStart();
                GameDoc.ResourceRecycleManager.GetResourceRecycleInfo();

                await GameDoc.MainLineManager.ClaimMainLine();
                GameDoc.ActivityManager.UpdateActivityList();
                await Awaiters.Until(() => GameDoc.ActivityManager.IsInitAllActivityData);
                await GameDoc.NewbeeGuideManager.GetNewbeeStepFromServer();
                await GameDoc.AdBonusManager.GetAdBonusInfo();
                await GameDoc.ThatCardManager.ReqClaimSelectedPet();
                await GameDoc.BossTowerManager.GetBossTowerInfo();
                await GameDoc.MistBattleManager.RuleLoader.LoginRequest();
                //await GameDoc.HonorWallManager.UpdateHonorWallInfo();
                GameDoc.ArenaManager.ReqClaimArenaMission();
                //GameDoc.MinecraftManager.RequestUpdateMineReward();
                if (!GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.Endless))
                {
                    GameDoc.EndlessSpireManager.ClaimEndlessSpireInfo();
                }

                foreach (var type in GameDoc.FunctionUnLockHashs)//功能解锁
                {
                    if (!GameDocument.Instance.PlayerManager.FunctionLockStatus(type))
                    {
                        var item = GameDoc.GetFunctionUnLock(type);
                        if (item.IsReqMessageAtLogin)
                        {
                            await item.OnUnLockFunction();
                        }
                    }
                }
                setprogress(1f);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }

            await new WaitForEndOfFrame();
        }

        private Func<Action<float>, ETTask> GetLoadingTask(Func<ETTask> taskFunc)
        {
            return new Func<Action<float>, ETTask>(
                async (setProgress) =>
                {
                    await taskFunc.Invoke();
                    setProgress(1f);
                });
        }

        private async void CheckVersion()
        {
            var res = await VersionManager.CheckNewVersionArrived();
            if (res)
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[2375], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {
                    Application.Quit();
                });
            }
        }

        private void BindDevice()
        {
            int serverIndex = -1;
            int.TryParse(ServerIndex, out serverIndex);
            SDKManager.BindDevice(accountInfo.UserId, serverIndex);
        }

        public async ETTask LoginSdk(bool isSwitch = false)
        {
            await SDKManager.Login(isSwitch);
            if (SDKManager.AccountInfo != null)
            {
                //if (!PlayerPrefsUtils.GetAaccount().Equals(SDKManager.AccountInfo.Account))//切换账号
                //{
                //    PlayerPrefsTool.PLOTSTORYRECORD.Clear();
                //}
                accountInfo.Certification = SDKManager.AccountInfo.Certification;
                accountInfo.BindIDNumber = SDKManager.AccountInfo.BindIDNumber;
                accountInfo.RealName = SDKManager.AccountInfo.RealName;
                //if (AntiAddictController.Enabled == false) //防沉迷不启用才保存账号
                {
                    PlayerPrefsUtils.SetAaccount(SDKManager.AccountInfo.Account);
                    PlayerPrefsUtils.SetPassWord(SDKManager.AccountInfo.PassWord);
                }
                GetServerlist();
            }
        }

        public async ETTask GetServerlist()
        {
            MakeVersionConfigKey(out string versionConfKey);
            var serverList = await PlatformInterface.Serverlist(PlatformAPISetting.ClientId, PlatformAPISetting.ZoneName, SDKManager.AccountInfo.UserId, SDKManager.AccountInfo.Token, SystemInfo.deviceModel, SystemInfo.deviceUniqueIdentifier, SDKManager.SourceId, versionConfKey, VersionManager.FinalVersion);
            if (PlatformInterface.IsSuccess(serverList))
            {
                Debug.Log($"{SDKManager.AccountInfo.UserId }-->");
                Debug.Log($"{serverList.userId }<--");
                SDKManager.AccountInfo.UserId = serverList.userId;
                SDKManager.AccountInfo.Token = serverList.userToken;
                serverLists = serverList.serverlist.ToList();
                string serverIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
                if (serverLists.Count > 0 && serverIndex.Equals(string.Empty))
                {
                    var newServerList = serverLists.OrderBy(s => s.GetServerW()).ToList();
                    PlayerPrefsTool.SERVER_INDEX.SetValue(newServerList[newServerList.Count - 1].serverIndex);
                }
                OnServListUpdate?.Invoke();
                if (serverList.newUser == 1)
                {
                    PlatformInterface.AppsflyerRegister(serverList.userId, PlatformAPISetting.Channel.ToString());
                    if (!VersionManager.BuildConfig.AdType.IsNullOrEmpty())
                    { PlatformInterface.ReportRegister(VersionManager.BuildConfig.AdType, string.Empty);}
                }
                PlatformInterface.AppsflyerinfoAddOrUpdate(serverList.userId);
                if (!VersionManager.BuildConfig.AdType.IsNullOrEmpty())
                {
                    PlatformInterface.DeviceInfoAddOrUpdate(serverList.userId, VersionManager.BuildConfig.AdType, string.Empty);
                }
            }
            else
            {
                MessageBox.Invoke(GameDoc.StrLib[333], serverList.RetDesc, MessageBox.MessageBoxStyleFlag.BTN_OK,
                    async (flag) =>
                    {
                        await GetServerlist();
                    });
            }
        }

        public async void ChangPass(string pass, string newpass, Action action)
        {
            var response = await PlatformInterface.Password(accountInfo.Account, pass, newpass, 0);
            if (PlatformInterface.IsSuccess(response))
            {
                accountInfo.Account = accountInfo.Account;
                accountInfo.PassWord = newpass;
                //accountInfo.SetAccount(accountInfo.Account, newpass);
                PlayerPrefsUtils.SetAaccount(accountInfo.Account);
                PlayerPrefsUtils.SetPassWord(newpass);
                action?.Invoke();
                TipsView.ShowTipsView(response.RetDesc);
            }
            else
            {
                MessageBox.Invoke(response.RetDesc);
            }
        }


        public async void UpdateUserAccount(string passportId, string password, string userId)
        {
            var response = await PlatformInterface.UpdateUserAccount(passportId, password, userId);
            TipsView.ShowTipsView(response.RetDesc);
            if (response != null)
            {
                if (PlatformInterface.IsSuccess(response))
                {
                    accountInfo.Account = passportId;
                    accountInfo.PassWord = password;

                    if (Defines.channelType == GameClass.ChannelType.Firebase)
                    {
                        PlayerPrefs.SetString("FirebaseChannel_HyzGuestAccount", passportId);
                        PlayerPrefs.SetString("FirebaseChannel_HyzGuestPass", password);
                    }
                    else
                    {
                       
                        PlayerPrefsUtils.SetAaccount(passportId);
                        PlayerPrefsUtils.SetPassWord(password);
                        GameDocument.Instance.LoginManager.SetHyzLoginUserInput(new HyzLoginUserInput() { Account = passportId, Pass = password });

                    }
                    updateUserAccount?.Invoke();
                    //AntiAddictController.StartAntiAddictFlow();
                    var r = await AntiAddictController.Refresh();
                    if (r.state != 0 && r.state != 1)
                    {
                        GameDocument.Instance.UIManager.ShowUI<Certification>().SetData(true);
                    }
                }
            }
        }
        public async void BindCard(string name, string idCard, bool isPost = true)
        {
            AntiBindIdName = name;
            AntiBindIdId = idCard;
            if (isPost)
            {
                var response = await PlatformInterface.AntiBindIdCard(accountInfo.UserId, idCard, name);
                if (PlatformInterface.IsSuccess(response))
                {
                    accountInfo.Certification = true;
                    accountInfo.RealName = name;
                    accountInfo.BindIDNumber = idCard;
                    CancelBind = false;
                    OnbindidcardUpdate?.Invoke(true);
                }
                else
                {
                    OnbindidcardUpdate?.Invoke(false);
                }
                TipsView.ShowTipsView(response.RetDesc);
            }

        }

        public async void TouristsBindAccount(string touristsUserId,
            string bindChannel,
            string bindPlatform,
            int source,
            string userId,
            string userToken,
            UserLoginApproach channelType)
        {
            var response = await PlatformInterface.TouristsBindAccount(touristsUserId,
             bindChannel,
             bindPlatform,
             source,
             userId,
             userToken);
            if (response != null)
            {
                if (PlatformInterface.IsSuccess(response))
                {
                    if (SDKManager.SDKChannel is FirebaseChannel firebaseChannel)
                    {
                        firebaseChannel.ClearHyzGuestInfo();
                        //绑定成功后UserId是不会变化的
                        //SDKManager.AccountInfo.UserId = userId;
                        SDKManager.AccountInfo.Token = userToken;
                        SDKManager.AccountInfo.PassWord = string.Empty;
                        SDKManager.AccountInfo.Account = string.Empty;
                        switch (channelType)
                        {
                            case UserLoginApproach.Google:
                                PlatformAPISetting.Channel = GPPlatform.ChannelType.Google;
                                break;
                            case UserLoginApproach.GameCenter:
                                PlatformAPISetting.Channel = GPPlatform.ChannelType.Apple;
                                break;
                            case UserLoginApproach.Facebook:
                                PlatformAPISetting.Channel = GPPlatform.ChannelType.Facebook;
                                break;
                            case UserLoginApproach.AppleSign:
                                PlatformAPISetting.Channel = GPPlatform.ChannelType.AppleSign;
                                break;
                        }
                        SetChooseLogin(channelType);
                    }
                    updateUserAccount?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
            }

        }
        public async void SubmitQuestion(string question, Action action)
        {
            var player = GameDoc.PlayerManager;
            string serverIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
            int.TryParse(serverIndex, out int index);
            var response = await PlatformInterface.SubmitQuestion(accountInfo.UserId, accountInfo.Token, player.PlayerName, CommonTools.ServerTime.ToString(), question, SystemInfo.deviceModel, index);
            if (PlatformInterface.IsSuccess(response))
            {
                action?.Invoke();
            }
            TipsView.ShowTipsView(response.RetDesc);
        }
        public async void GetNotice()
        {
            var response = await PlatformInterface.GetNotice(1);
            if (PlatformInterface.IsSuccess(response))
            {
                foreach (var item in response.noticeDetail)
                {
                    Notice t = new Notice();
                    t.noticeCont = JsonMapper.ToObject<List<string>>(item.noticeCont);
                    t.noticeId = item.noticeId;
                    t.noticeTitle = JsonMapper.ToObject<List<string>>(item.noticeTitle);
                    AllNoticetList.Add(t);
                }

                if (AllNoticetList.Count > 0)
                {
                    var view = GameDoc.UIManager.ShowUI<AnnouncementView>();
                    view.SetData(AllNoticetList[0]);
                }
            }
        }
        public async void DeviceActive()
        {
            var MacAddr = SystemInfo.deviceUniqueIdentifier;
            var SourceId = SDKManager.SourceId;
            var response = await PlatformInterface.DeviceActive(MacAddr, SourceId);
            if (PlatformInterface.IsSuccess(response))
            {

            }
        }

        public void RemovNotice(Notice notice)
        {
            AllNoticetList.Remove(notice);
            if (AllNoticetList.Count > 0)
            {
                var view = GameDoc.UIManager.ShowUI<AnnouncementView>();
                view.SetData(AllNoticetList[0]);
            }
        }

        public async ETTask<bool> Register()
        {
            var Source = SDKManager.SourceId;
            var response = await PlatformInterface.TouristsRegister(Source, SystemInfo.deviceModel, SystemInfo.deviceUniqueIdentifier);
            if (PlatformInterface.IsSuccess(response))
            {
                PlayerPrefsUtils.SetAaccount(response.passportId);
                PlayerPrefsUtils.SetPassWord(response.password);
                SetHyzLoginUserInput(new HyzLoginUserInput() { Account = response.passportId, Pass = response.password });
                if (response.newUser == 1)
                {
                    PlatformInterface.AppsflyerRegister(response.userId, PlatformAPISetting.Channel.ToString());
                }

                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetDesc);
                return false;
            }
        }

        public void CheckLogin()
        {
            if (SDKManager.isWaitLogin == false)
            {
                doLogin();
            }
        }

        public async ETTask doLogin()
        {
            //switch (Defines.channelType)
            //{
            //    case GameClass.ChannelType.Ali:
            //        break;
            //    case GameClass.ChannelType.Mi:
            //        break;
            //    case GameClass.ChannelType.M4399:
            //        M4399Channel.M4399LoginHandler = m4399ChannelHandler;
            //        break;
            //    case GameClass.ChannelType.Firebase:
            //        FirebaseChannel.FirebaseLoginHandler = firebaseChannelHandler;
            //        break;
            //    case GameClass.ChannelType.Hyz:
            //        {
            //            HyzChannel.HyzLoginHandler = hyzChannelHandler;
            //            //var account = PlayerPrefsTool.ACCOUNT_NAME.GetValue();
            //            //Debug.Log($"Acc:{account}");
            //            //if (account.Equals(string.Empty))
            //            //{
            //            //    bool isResult = false;
            //            //    while (isResult == false)
            //            //    {
            //            //        isResult = await Register();//false
            //            //        var isOjbk = false;
            //            //        if (isResult == false)
            //            //        {
            //            //            MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[93], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
            //            //            {
            //            //                isOjbk = true;
            //            //            }, GameDoc.StrLib[94]);
            //            //            await Awaiters.Until(() => isOjbk);
            //            //        }
            //            //    }
            //            //}
            //            //hyzChannelHandler.Account = PlayerPrefsTool.ACCOUNT_NAME.GetValue();
            //            //hyzChannelHandler.Password = PlayerPrefsTool.ACCOUNT_PASSWORD.GetValue();
            //        }
            //        break;
            //    case GameClass.ChannelType.Ys:
            //        YsChannel.ysLoginHandler = ysChannelHandler;
            //        break;
            //}
            await LoginSdk();
        }
        private void ConnectSucc(object data)
        {
            int sessionType = (int)data;
            if (sessionType == SessionType.GameServer)
            {
                if (accountInfo != null)
                {
                    LoginConnectSucc = true;
                    LoginGameServer();
                }

            }
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.ConnectGameServer);
        }

        private void ConnectError(object data)
        {
            int sessionType = (int)data;
            if (sessionType == SessionType.GameServer)
            {
                LoginConnectSucc = false;
                GameDocument.Instance.KillPing();
                Debug.Log("connect Error!!!");
                if (!GameDoc.IsLoginFlowOver)
                {
                    LoginView loginView = GameDoc.UIManager.GetUIViewModel<LoginView>();
                    if (loginView != null && loginView.UIState == UIObject.EnumViewState.Shown)
                    {
                        SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                ReconnectGameServer();
                            }
                        }, GameDocument.Instance.StrLib[90]);
                    }
                    else
                    {
                        SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            GameDocument.Instance.ResetToLoginview();
                        }, GameDocument.Instance.StrLib[91]);
                    }
                }
                else
                {
                    SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[89], SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            ReconnectGameServer();
                        }
                        else if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                        {
                            GameDocument.Instance.ResetToLoginview();
                        }
                    }, GameDocument.Instance.StrLib[90], GameDocument.Instance.StrLib[91]);
                }
            }
            ReportLogManager.Instance.ClearRecord(FeaturesEnum.ConnectGameServer);
        }

        public void ConnectGameServer(string servindex, string ipAdress)
        {
            ServerIndex = servindex;
            StoreListener.serverIndex = servindex;
            var ip = GameDocument.Instance.LaunchConfig.GameServer;
            if (GameDocument.Instance.LaunchConfig.GameServer.Equals(string.Empty) && !ipAdress.Equals(string.Empty))
            {
                ip = ipAdress;
            }
            ConnectGameServer(ip);
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.ConnectGameServer);
        }

        private void ConnectGameServer(string ipAdress)
        {
            _lastIpAdress = ipAdress;
            GameDocument.Instance.ConnectManager.Connect(ipAdress, SessionType.GameServer);
        }

        private void ReconnectGameServer()
        {
            ConnectGameServer(_lastIpAdress);
        }

        public void DisconnectGameServer()
        {
            GameDocument.Instance.ConnectManager.Disconnect(SessionType.GameServer);
            GameDocument.Instance.ChatManager.CloseConnection();
            GameDocument.Instance.KillPing();
            LoginConnectSucc = false;
        }

        public async void TestHotLogin()
        {
            var request = HttpPlatform.HttpPlatformInterface.Login("cxf114@qq.com", "111111", null, null, null);
        }
    }

}

