using Coffee.UIExtensions;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GameClass.UI;
using GPCommon;
using GPPlatform;
using Spine;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    //[Event(EventIdType.InitSceneStart)]
    //public class InitSceneStart : AEvent
    //{
    //    public override void Run()
    //    {
    //        GameDocument.InitGame();
    //    }
    //}

    //[Event(EventIdType.GameUpdate)]
    //public class GameUpdateEvent : AEvent
    //{
    //    public override void Run()
    //    {
    //        if (GameDocument.Instance != null)
    //            GameDocument.Instance.Update();
    //    }
    //}


    //[Event(EventIdType.GamePause)]
    //public class GamePauseEvent : AEvent<bool>
    //{
    //    public override void Run(bool isPause)
    //    {
    //        GameDocument.Instance?.GamePause(isPause);
    //    }
    //}

    //[Event(EventIdType.GameExit)]
    //public class GameExitEvent : AEvent
    //{
    //    public override void Run()
    //    {
    //        if (GameDocument.Instance != null)
    //            GameDocument.Instance.GameExit();
    //    }
    //}

    public partial class GameDocument
    {
        public static GameDocument Instance { get; private set; }
        public static int ping { get; private set; }
        public static void InitGame()
        {
            try
            {
                Instance = new GameDocument();
                Instance.initGameDoc().Coroutine();
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }

        /// <summary> 当前生效的游戏语言 </summary>
        public EnumGameLanguage GameLanguage { get; private set; }

        public ExcelLoader ExcelLoader { get; private set; }
        public HotfixExcelLoader HotfixExcelLoader { get; private set; }
        public JsonLoader JsonLoader { get; private set; }
        public UIManager UIManager { get; private set; }
        public StrLib StrLib { get; private set; }
        public StrImgeLib StrImgeLib { get; private set; }
        public GameConfig GameConfig { get; private set; }
        public ResourcesComponent ResourcesManager { get => ETModel.Game.Scene.GetComponent<ResourcesComponent>(); }
        public GameLaunchConfig LaunchConfig => ETModel.Game.Config;
        public HashSet<EnumFunction> FunctionUnLockHashs { get; private set; } = new HashSet<EnumFunction>();

        public bool IsLoginFlowOver { get; set; }

        private Dictionary<Type, GameDocManagerBase> m_managerInstanceDict = new Dictionary<Type, GameDocManagerBase>();
        private List<IUpdatableManager> m_updatableManagerInstanceList = new List<IUpdatableManager>();
        private List<IRevertableManager> m_revertableManagerList = new List<IRevertableManager>();
        private Dictionary<Proto.BattleSubTypeEnum, IEnemyFightPowerManger> m_enemyPowerManagers = new Dictionary<Proto.BattleSubTypeEnum, IEnemyFightPowerManger>();
        private Dictionary<Proto.BattleSubTypeEnum, ISelfFightPowerManger> m_selfPowerManagers = new Dictionary<Proto.BattleSubTypeEnum, ISelfFightPowerManger>();
        private Dictionary<EnumFunction, IFunctionUnLock> m_functionUnLocks = new Dictionary<EnumFunction, IFunctionUnLock>();
        public event Action<bool> OnApplicationPause;
        public event Action OnGameExit;
        bool m_isinited;

        private GameDocument()
        {
        }

        public async void ExecuteActionWhenLoginFlowOver(Action action)
        {
            if (action == null) return;

            await Awaiters.Until(() => IsLoginFlowOver);

            action.Invoke();
        }

        private async ETTask initGameDoc()
        {
            try
            {
                CustomStopWatch.PairStart("initGameDoc");
                Application.targetFrameRate = 60;
                var initView = GameDocInitView.Instance;
                initView.SetText(string.Empty);
                await Awaiters.NextFrame;

                DateTime dt_start = DateTime.Now;
                _initLanguage(LaunchConfig.Language);
                _initExcelLoader();
                ExcelLoader.LoadConfigBundle();
                //初始化多语言表
                _initStrLib();
                _initStrImageLib();
                initView.SetText(StrLib[1200]); //正在初始化
                await Awaiters.NextFrame;
                _InitAntiAddict();
                //_setPlatformApi();
                var shaderManager = ShaderManager.Instance;

                initView.SetText(StrLib[1201]); //初始化游戏配置
                await Awaiters.NextFrame;
                _initGameConfig();
                //加载场景Bundle
                SceneSwitcher.LoadSceneBundle();

                initView.SetText(StrLib[1202]); //初始化模块
                await Awaiters.NextFrame;
                _createManager();
                _initUIManager();

                _initPreloadManagerInstance();
                var result = await SDKManager.Init();
                if (result.Item1 == false)
                {
                    Debug.Log(result.Item2);
                }
                GameObject.Destroy(initView.gameObject);
                m_isinited = true;
                await _switchLogin();
                PlatformInterface.NewUserReport(VersionManager.FinalVersion, $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}", "3", Convert.ToInt64((DateTime.Now - dt_start).TotalMilliseconds));
                ExcelLoader.UnloadConfigBundle();
                CustomStopWatch.PairStop("initGameDoc");
                CustomStopWatch.PairStop("Loading1");
            }
            catch (Exception e)
            {
                Debug.LogError(e.StackTrace);
            }
        }
        private async ETTask _switchLogin()
        {
            await SceneSwitcher.BeginSwitch<LoginView>("LoginScene", LoadingView.ViewStyle.Normal, LoadingView.ViewSubStyle.None, async (setProgress) =>
            {
                try
                {
                    await _initExcelLoader(0, 0.2f, setProgress);
                    await _initJsonLoader(0.2f, 0.4f, setProgress);
                    await _initManagers(0.4f, 0.9f, setProgress);
                    _registMonoAction();
                    setProgress(1f);
                    await Awaiters.NextFrame;
                }
                catch (Exception e)
                {
                    Log.Error(e.ToString());
                }
            });
        }

        //防沉迷回调
        private void _InitAntiAddict()
        {
            AntiAddictController.AntiAddictHandler = new AntiAddictHandler();
        }

        //加载登录界面时所必须的
        private void _initPreloadManagerInstance()
        {
            LoginManager.Init(this);
            AudioManager.Init(this);
        }

        private void _registMonoAction()
        {
            if (DebugConsole.HasSetup)
            {
                ConsoleSetup.OnShowUICommandExecute = UIManager.ShowUI;
                ConsoleSetup.OnDisposeAllUI = UIManager.DisposeAllUI;
                ConsoleSetup.OnTestEnterFight = FightTestManager.OnTestEnterFight;
                ConsoleSetup.OnTestEnterEditVirtualFight = FightTestManager.OnTestEnterEditVirtualFight;
                ConsoleSetup.OnTestEnterVirtualFight = FightTestManager.OnTestEnterVirtualFight;
                ConsoleSetup.OnOpenImmediatelyFightCheck = FightCheckManager.OnOpenImmediatelyFightCheck;
                ConsoleSetup.NewbeeConsoleInvoke = GameManager.NewbeeGuideManager.SwitchConsole;
                ConsoleSetup.OnTestOfflineMist = (mapId) => MistBattleManager.BegionJoinMistForestOffline(mapId);
                ConsoleSetup.GetServerTime = () => CommonTools.ServerTimeByTimeZone;
                ConsoleSetup.PrepareAccountAction = PrepareAccount;
                ConsoleSetup.ShowComicsAction = (id) =>
                {
                    GameDocument.Instance.UIManager.ShowUI<MainLineBarrageView>().SetData(id, 1);
                };
                ConsoleSetup.OnShowForeignInvasionEffect = () =>
                {
                    GameDocument.Instance.ForeignInvasionManager.AddTestData();
                    var view = UIManager.GetUIViewModel<MainView>();
                    if (view != null && view.UIState == UIObject.EnumViewState.Shown)
                    {
                        view.TestEfffect();
                    }
                };
                ConsoleSetup.OnFightNumberLogAction = () =>
                {
                    CommonTools.FightNumberLogChange();
                };
                ConsoleSetup.GetPageQueue = () =>
                {
                    return UIManager.GetPageNavigateQueue().Select
                    (
                        (t) =>
                        {
                            var isDisNavigatePage = UIManager.GetUIViewInfo(t).IsDisNavigatePage;
                            var model = UIManager.GetUIViewModel(t.Name);
                            return $"{(isDisNavigatePage ? "*" : string.Empty)}{t.Name}";
                        }
                    )
                    .ToList();
                };
                ConsoleSetup.OnRechargeClose = () =>
                {
                    Log.Debug($"改变前状态：{RechargeManager.isQuery}");
                    RechargeManager.isQuery = !RechargeManager.isQuery;
                    Log.Debug($"改变后状态：{RechargeManager.isQuery}");
                };

                ConsoleSetup.OnHighService = () =>
                {
                    Log.Debug($"改变前状态：{PlayerManager.isHighService}");
                    PlayerManager.isHighService = !PlayerManager.isHighService;
                    Log.Debug($"改变后状态：{PlayerManager.isHighService}");
                };

                ConsoleSetup.OnClaimWishReward = (paramStr) =>
                {
                    string[] paramArr = paramStr.Split('|');
                    MessageSendHelper.CsClaimwishreward(new CS_ClaimWishReward()
                    {
                        WishIndex = int.Parse(paramArr[0]),
                        RewardIndex = int.Parse(paramArr[1]),
                        ClaimType = int.Parse(paramArr[2]),
                    });
                };
                ConsoleSetup.OnClaimZeroReward = (paramStr) =>
                {
                    MessageSendHelper.CsClaimzerocostpurchasereward(new CS_ClaimZeroCostPurchaseReward()
                    {
                        CfgId = int.Parse(paramStr)
                    });
                };
                ConsoleSetup.UpdateRedPoint = (id, value) =>
                {
                    GameDocument.Instance.ServerRedManger.UpdateNodeState(id, value);
                };

            }
            LinkImageText.funLoadSprite = UISpriteLoader.SetSprite;
            FloatTipInvoker.FloatTipUIShow = FloatTipView.PopText;
            FloatTipInvoker.TreasureChestPopAction = TreasureChestFloatTipView.PopTreasureChest;
            FloatTipInvoker.CommonPopAction += FloatTipInvoker_CommonPopAction;
            ClientRedPointComp.GetNodeState = RedNoticeManager.GetNodeState;
            ServerRedPointComp.GetRedNodeValue = ServerRedManger.GetRedNodeValue;
            UIEffectBase.ShaderGetter = ShaderManager.Instance.Find;
            SpineShaderGetter.Find = ShaderManager.Instance.Find;
            AudioPlayer.PlaySFX = (audioId, loop) => AudioManager.PlaySound(audioId, loop);
            AudioBGPlayer.PlaySFX = (proId, bgId) => AudioManager.PlayProAudio(proId, bgId);
            ToggleAudioPlayer.PlayAction = (id) => AudioManager.PlaySound(id);
            AudioAssetLoader.GetAssetType = AudioManager.GetAudioAssetType;
            AudioAssetLoader.GetGroupSFXBundleName = AudioManager.GetGroupSFXBundleName;
            LocalEffectLoader.LocalizieEffect = (effectLoader) =>
            {
                var config = effectLoader.GetConfigByLanguage(GameLanguage);
                var go = UIManager.UIEffect.GetUIEffect(config.EffectName, effectLoader.transform);
                go.transform.localPosition = config.LocalPosition;
                go.transform.localScale = config.LocalScale;

                return go;
            };
            LocalEffectLoader.ReleaseEffect = (effectGo) =>
            {
                UIManager.UIEffect.ReleaseUIEffect(effectGo);
            };

            RoleSpineLoader.LocalizieRoleSpine = (spineLoader) =>
            {
                var config = spineLoader.GetByRoleSex((RoleSex)GameDocument.Instance.PlayerManager.Sex);
                var go = UIManager.UIEffect.GetUIEffect(config.PrefabName, spineLoader.transform);
                go.transform.localPosition = config.LocalPosition;
                go.transform.localScale = config.LocalScale;
                return go;
            };

            RoleSpineLoader.ReleaseSpine = (spineGo) =>
            {
                UIManager.UIEffect.ReleaseUIEffect(spineGo);
            };

            MistBattleEnvironment.UICamera = UIManager.UICamera;
            MistBattleEnvironment.GetLevelString = CommonTools.GetLvlString;
            MistBattleEnvironment.GetQualityColor = CommonTools.GetQualityColor;
            MistBattleEnvironment.GetQualityColorStr = CommonTools.GetQualityColorStr;
        }
        /// <summary>
        /// 通用可扩展浮动提示
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        /// <param name="arg3"></param>
        /// <param name="floatType"></param>
        /// <param name="parameters"></param>
        private void FloatTipInvoker_CommonPopAction(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int floatType, List<object> parameters)
        {
            switch ((CommonTipEnum)floatType)
            {
                case CommonTipEnum.Title:
                    TitleFloatTipView.PopView(screenPos, aligment, offset, (int)parameters[0]);
                    break;
                case CommonTipEnum.Inscription:
                    InscriptionFloatTipView.PopView(screenPos, aligment, offset, (int)parameters[0]);
                    break;
                case CommonTipEnum.MistRuleUIFocusEvent:
                    MistRuleUIFocusEventFloatTipView.PopView(screenPos, aligment, offset);
                    break;
                case CommonTipEnum.TrainingCard:
                    TrainingCardFloatTipView.PopView(screenPos, aligment, offset, (int)parameters[0]);
                    break;
                case CommonTipEnum.CrossArenaVip:
                    ContestArenaModuleTipView.PopView(screenPos, aligment, offset, (int)parameters[0], (int)parameters[1], (int)parameters[2]);
                    break;
                case CommonTipEnum.MistMoveEffect:
                    MistMoveEffectFloatTipView.PopView(screenPos, aligment, offset, (int)parameters[0]);
                    break;
                default:
                    Debug.LogError("未实现逻辑");
                    break;
            }

        }

        //private void _setPlatformApi()
        //{
        //    PlatformAPISetting.AccountServerInfo = new PlatformServerInfo(LaunchConfig.AccountServerUrl, PlatformAPISetting.AccountSvrVersion);
        //    PlatformAPISetting.LoginServerInfo = new PlatformServerInfo(LaunchConfig.LoginServerUrl, PlatformAPISetting.LoginSvrVersion);
        //    PlatformAPISetting.ClientId = LaunchConfig.ClientId;
        //    PlatformAPISetting.ClientSecret = LaunchConfig.ClientSecret;
        //    PlatformAPISetting.ZoneName = LaunchConfig.ZoneName;
        //    PlatformAPISetting.ServiceCenterServerIp = new PlatformServerInfo(LaunchConfig.ServiceCenterServerIp, PlatformAPISetting.AccountSvrVersion);
        //    PlatformAPISetting.ServiceCenterServerH5Ip = LaunchConfig.ServiceCenterServerH5Ip;
        //    PlatformAPISetting.AppsFlyerReportServerIp = new PlatformServerInfo(LaunchConfig.AppsFlyerReportServerIp, string.Empty);
        //    PlatformAPISetting.ServiceCenterServerH5HighServiceIp = LaunchConfig.ServiceHighServiceIp;
        //    PlatformAPISetting.PayServerInfo = new PlatformServerInfo(LaunchConfig.PayCenterServerIp, PlatformAPISetting.PaySvrVersion);
        //    PlatformAPISetting.PushServerUrl = LaunchConfig.PushServerUrl;
        //}

        private void _createManager()
        {
            var managerBaseType = typeof(GameDocManagerBase);

            var types = ETModel.Game.Hotfix.GetHotfixTypes();
            for (int i = 0, count = types.Count; i < count; i++)
            {
                var type = types[i];
                try
                {
                    if (type.IsSubclassOf(managerBaseType))
                    {
                        var managerObj = Activator.CreateInstance(type) as GameDocManagerBase;
                        m_managerInstanceDict.Add(type, managerObj);
                        if (managerObj is IRevertableManager revertableMgr)
                        {
                            m_revertableManagerList.Add(revertableMgr);
                        }
                        if (managerObj is IUpdatableManager updatableMgr)
                        {
                            m_updatableManagerInstanceList.Add(updatableMgr);
                        }
                        if (managerObj is IEnemyFightPowerManger enemyPowerManger)
                        {
                            m_enemyPowerManagers.Add(enemyPowerManger.BattleType, enemyPowerManger);
                        }
                        if (managerObj is ISelfFightPowerManger selfPowerManger)
                        {
                            m_selfPowerManagers.Add(selfPowerManger.BattleType, selfPowerManger);
                        }
                        if (managerObj is IFunctionUnLock functionUnLock)
                        {
                            if (FunctionUnLockHashs.Contains(functionUnLock.Type))
                            {
                                Debug.LogError($"重复实现了{functionUnLock.Type}的接口");
                                continue;
                            }
                            m_functionUnLocks.Add(functionUnLock.Type, functionUnLock);
                            FunctionUnLockHashs.Add(functionUnLock.Type);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }

        async ETTask _initManagers(float startProgress, float endProgress, Action<float> setProgress)
        {
            CustomStopWatch.PairStart("_initManagers");
            GameDocManagerBase currentIniting = null;
            Queue<GameDocManagerBase> managers = new Queue<GameDocManagerBase>(m_managerInstanceDict.Values.OrderBy(s => s is IDelayInitManager ? 1 : 0));
            float totalProgress = endProgress - startProgress;
            int totalCount = managers.Count;
            int i = 0;
        resumeInit:
            try
            {
                while (managers.Count > 0)
                {
                    i++;
                    setProgress(startProgress + totalProgress * i / totalCount);
                    currentIniting = managers.Dequeue();
                    CustomStopWatch.PairStart("初始化Manager:" + currentIniting);
                    currentIniting.Init(this);
                    CustomStopWatch.PairStop("初始化Manager:" + currentIniting);
                    //Debug.LogFormat("<Color=#00ff00>[{0}] Inited!</color>\n", currentIniting.ClassName);
                    if (i % 3 == 0)
                        await Awaiters.NextFrame;
                }
            }
            catch (Exception ex)
            {
                Debug.LogErrorFormat("[{0}] Init failed!\n{1}", currentIniting.ClassName, ex);
                goto resumeInit;
            }
            CustomStopWatch.PairStop("_initManagers");
        }

        /// <summary>
        /// 获得Manager对象实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private T GetManager<T>() where T : GameDocManagerBase
        {
            if (m_managerInstanceDict.TryGetValue(typeof(T), out GameDocManagerBase value))
            {
                return value as T;
            }
            else
            {
                return default;
            }
        }

        /// <summary> 设置游戏语言,此方法有一定的硬盘读写开销 </summary>
        public EnumGameLanguage GameLaunguageSetting
        {
            get
            {
                int value = PlayerPrefsTool.OVERRIDE_LANGUAGE.GetValue();
                if (value == -1)
                {
                    return GameLanguage;
                }
                else
                {
                    return (EnumGameLanguage)value;
                }
            }
            set
            {
                PlayerPrefsTool.OVERRIDE_LANGUAGE.SetValue((int)value);
            }
        }


        /// <summary> 清除游戏语言设置,将使用GameLaunchConfig中的语言,此方法有一定的硬盘读写开销 </summary>
        public void ClearLanguageSetting()
        {
            PlayerPrefsTool.OVERRIDE_LANGUAGE.Clear();
        }

        /// <summary>
        /// 返回登陆时调用
        /// </summary>
        void resetManager()
        {
            IsLoginFlowOver = false;
            ReportLogManager.Instance.ClearAllRecord();
            foreach (var manager in m_managerInstanceDict.Values)
                manager.Reset();
        }

        /// <summary>
        /// 断线重连时调用
        /// </summary>
        public void RevertManager()
        {
            foreach (var manager in m_revertableManagerList)
            {
                manager.RevertManager();
            }
        }

        private void _initLanguage(EnumGameLanguage language)
        {
            int value = PlayerPrefsTool.OVERRIDE_LANGUAGE.GetValue();
            if (value >= 0)
            {
                language = (EnumGameLanguage)value;
            }


            if (language == EnumGameLanguage.Auto)
                GameLanguage = StrLib.ConvertSystemLanguageToSupported();
            else
                GameLanguage = language;

            LocalizationUtil.GameLanguage = GameLanguage;

            PlatformInterface.GetLanguageType = () =>
            {
                return StrLib.ConvertLanguageToPlatformLanguage(GameLanguage);
            };
        }

        /// <summary>
        /// 重置所有UI,重置多语言设置,重置Manager,然后打开登录界面
        /// </summary>
        public async void ResetToLoginview(bool isSwitchToLogin = true)
        {
            try
            {
                EventManager.Dispatch(HotfixEventId.OnExitLogin);
                //结束所有await后的代码执行
                UnityAsyncAwaitUtil.AsyncCoroutineRunner.Instance.StopAllCoroutines();
                UIManager.DisposeAllUI();
                UIManager.ClearNavagateQueue();
                UIManager.CleanUIQueue();
                resetManager();
                SceneSwitcher.IsLoading = false;
                if (isSwitchToLogin)
                {
                    _initLanguage(LaunchConfig.Language);
                    _initStrLib();
                    await SceneSwitcher.BeginSwitch<LoginView>("LoginScene");
                    UIManager.EnableUI = true;
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        public async ETTask PrepareAccount(string account, string pwd)
        {
            //var result = await PlatformInterface.Login(account, pwd, null, null, null);
            //var sResult = await PlatformInterface.Serverlist(LaunchConfig.ClientId, LaunchConfig.ZoneName, result.userId, result.token, "test", "test", 0);
            //var serverIndex = sResult.serverlist[0].serverIndex;
            //var serverIp = sResult.serverlist[0].serverIpPort;
            //LoginManager.ConnectGameServer(serverIndex, serverIp);
            //await Awaiters.Until(() => LoginManager.LoginConnectSucc);
            //var response = await MessageSendHelper.CsLogin(new CS_Login()
            //{
            //    Token = result.token,
            //    UserId = result.userId,
            //    ClientData = new ClientData()
            //    {
            //        Device = SystemInfo.deviceModel,
            //        Platform = PlatformAPISetting.Platform,
            //        MacAddr = SystemInfo.deviceUniqueIdentifier,
            //        Channel = PlatformAPISetting.Channel.ToString(),
            //        IsWify = Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork,
            //        Language = (LanguageEnum)StrLib.ConvertLanguageToPlatformLanguage(EnumGameLanguage.Auto),
            //        ClientVersion = VersionManager.FinalVersion,
            //        SourceId = BuildConfig.LoadCurrentBuildConfig().PlatformSource,
            //        ClientVersionType = "android:external"
            //    },
            //    IsResume = false
            //});
            //GameDocument.Instance.MailManager.AllAttachmentMail();
            //MessageSendHelper.CsApplyjointhewar(new CS_ApplyJoinTheWar());

            //await 4f;
        }

        public async void PrepareAccount()
        {
            //Dictionary<string, string> accounts = new Dictionary<string, string>();
            //accounts.Add("TEST_481114", "481114");
            //accounts.Add("TEST_326274", "326274");
            //accounts.Add("TEST_170617", "170617");
            //accounts.Add("TEST_017520", "017520");
            //accounts.Add("TEST_653580", "653580");
            //accounts.Add("TEST_307340", "307340");
            //accounts.Add("TEST_061548", "061548");
            //accounts.Add("TEST_587383", "587383");
            //accounts.Add("TEST_510111", "510111");
            //accounts.Add("TEST_574373", "574373");
            //accounts.Add("TEST_102021", "102021");
            //accounts.Add("TEST_176234", "176234");
            //accounts.Add("TEST_052784", "052784");
            //accounts.Add("TEST_258706", "258706");
            //accounts.Add("TEST_448231", "448231");
            //accounts.Add("TEST_174323", "174323");
            //accounts.Add("TEST_230124", "230124");
            //accounts.Add("TEST_833314", "833314");
            //accounts.Add("TEST_008614", "008614");
            //accounts.Add("TEST_640646", "640646");
            //accounts.Add("TEST_102411", "102411");
            //accounts.Add("TEST_417266", "417266");
            //accounts.Add("TEST_743426", "743426");
            //accounts.Add("TEST_618131", "618131");
            //accounts.Add("TEST_841846", "841846");
            //accounts.Add("TEST_743440", "743440");
            //accounts.Add("TEST_325351", "325351");
            //accounts.Add("TEST_164572", "164572");
            //accounts.Add("TEST_007636", "007636");
            //accounts.Add("TEST_506363", "506363");
            //accounts.Add("TEST_681242", "681242");
            //accounts.Add("TEST_665856", "665856");
            //accounts.Add("TEST_288657", "288657");
            //accounts.Add("TEST_662826", "662826");
            //accounts.Add("TEST_665866", "665866");
            //accounts.Add("TEST_530008", "530008");
            //accounts.Add("TEST_215528", "215528");
            //accounts.Add("TEST_562031", "562031");
            //accounts.Add("TEST_867346", "867346");
            //accounts.Add("TEST_860126", "860126");
            //accounts.Add("TEST_474303", "474303");

            //foreach (var item in accounts)
            //{
            //    Debug.Log($"DO {item.Key}----{item.Value}");
            //    await PrepareAccount(item.Key, item.Value);
            //    Debug.Log($"End {item.Key}----{item.Value}");
            //}
            //Debug.Log("------------------End---------------------");
        }

        private void _initExcelLoader()
        {
            ExcelLoader = LogicConfigManager.Instance.ExcelLoader;
            HotfixExcelLoader = new HotfixExcelLoader();
        }

        private void _initStrLib()
        {
            if (StrLib == null)
                StrLib = new StrLib();

            StrLib.LoadStringResource(new List<StringRes>(ExcelLoader.GetExcelData<StringRes>()), GameLanguage);
        }

        private void _initStrImageLib()
        {
            if (StrImgeLib == null)
            {
                StrImgeLib = new StrImgeLib();
            }
        }

        private void _initGameConfig()
        {
            if (GameConfig == null)
            {
                GameConfig = ExcelLoader.GetExcelData<GameConfig>()["id"][1];
            }
        }

        private async ETTask _initExcelLoader(float startProgress, float endProgress, Action<float> setProgress)
        {
            ExcelLoader = LogicConfigManager.Instance.ExcelLoader;
            await ExcelLoader.LoadAllExcelData(startProgress, endProgress, setProgress);
        }
        private async ETTask _initJsonLoader(float startProgress, float endProgress, Action<float> setProgress)
        {
            JsonLoader = LogicConfigManager.Instance.JsonLoader;
            await JsonLoader.LoadAllJsonData(startProgress, endProgress, setProgress);
        }
        private void _initUIManager()
        {
            UIManager = new UIManager();
            UIManager.Init(GameObject.Find("UIRoot"));
        }

        private void _showUIHomePage()
        {
            UIManager.ShowUI<LoginView>();
        }

        private IUpdatableManager updatableMgr;
        public void Update()
        {
            if (!m_isinited) return;

            UIManager.Update();
            int count = m_updatableManagerInstanceList.Count;
            for (var i = 0; i < count; i++)
            {
                updatableMgr = m_updatableManagerInstanceList[i];
                updatableMgr.OnUpdate();
            }
        }

        public void GamePause(bool isPause)
        {
            OnApplicationPause?.Invoke(isPause);
            if (isPause)
            {
                ConnectManager?.OnAbortSession(0);
            }
            else
            {
                ConnectManager?.OnResumeSession(0);
            }
        }

        public void GameExit()
        {
            OnGameExit?.Invoke();
        }

        private const float PingInterval = 8f;
        private GPCommon.Timer _timer;
        public void SendPing()
        {
            if (_timer != null)
            {
                _timer.Restart();
            }
            else
            {
                _timer = GPCommon.Timer.EndlessRepeat(PingInterval, Send, null);
            }
        }
        public void KillPing()
        {
            GPCommon.TimerExtension.TryKill(_timer);
            _timer = null;
        }


        private async void Send()
        {
            try
            {
                var send = CommonTools.ServerTime;
                var response = await MessageSendHelper.CsPing(new CS_Ping());
                if (response != null)
                {
                    ping = (int)(CommonTools.ServerTime - send).TotalMilliseconds;
                }
            }
            catch (Exception)
            {
                GPCommon.TimerExtension.TryKill(_timer);
                _timer = null;
            }
        }
        public IEnemyFightPowerManger GetEnemyPowerManager(Proto.BattleSubTypeEnum type)
        {
            if (m_enemyPowerManagers.ContainsKey(type))
            {
                return m_enemyPowerManagers[type];
            }
            return null;
        }
        public ISelfFightPowerManger GetSelfPowerManager(Proto.BattleSubTypeEnum type)
        {
            if (m_selfPowerManagers.ContainsKey(type))
            {
                return m_selfPowerManagers[type];
            }
            return null;
        }
        public IFunctionUnLock GetFunctionUnLock(EnumFunction type)
        {
            if (m_functionUnLocks.ContainsKey(type))
            {
                return m_functionUnLocks[type];
            }
            Debug.LogError(type + "没有实现");
            return null;

        }
    }
}
