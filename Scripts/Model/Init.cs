using GameClass;
using GPCommon;
using GPPlatform;
using System;
using System.Threading;
using UnityAsyncAwaitUtil;
using UnityEngine;

namespace ETModel
{
    public class Init : MonoBehaviour
    {
        public VersionCheckView VersionFlowView;
        public SplashView SplashView;
        public GameDocInitView InitView;
        [SerializeField]
        public GameLaunchConfig Config;
        [ContextMenu("删除本地数据")]
        public void DeleteAll()
        {
            PlayerPrefs.DeleteAll();
        }

#if AESGCMENCRYPT
        [ContextMenu("AesGcmTest")]
        public async void AesGcmTest()
        {
            var request = PlatformInterface.Login("cxf114@qq.com", "111111", null, null, null);
        }
#endif
        private async void Start()
        {
            CustomStopWatch.PairStart("Loading1");
            try
            {
                CodeStripCraker.DoCrake();
            }
            catch (Exception ex)
            {
                Debug.Log(ex);
            }

            try
            {
                SynchronizationContext.SetSynchronizationContext(OneThreadSynchronizationContext.Instance);
                SyncContextUtil.Install();

#if Firebase
                gameObject.AddComponent<AppsFlyerObjectScript>();
#endif

                ConsoleSetup.Init();
                VersionManager.UpdatePatchVersion();
                BuglyInit.Init(VersionManager.BuildConfig.ChannelTag, $"{VersionManager.BuildConfig.VersionFlowConfig}_{VersionManager.FinalVersion}", SystemInfo.deviceUniqueIdentifier);
                
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Game.Config = Config;
                _setPlatformApi();
                ReportActivate();
                SDKManager.PreCall();
                DontDestroyOnLoad(gameObject);

                Game.EventSystem.Add(DLLType.Model, typeof(Init).Assembly);
                Game.UIConfig = GetComponent<UIConfig>();
                Game.BattleConfig = GetComponent<BattleConfig>();

                Game.Scene.AddComponent<TimerComponent>();
                Game.Scene.AddComponent<NetOuterComponent>();
                Game.Scene.AddComponent<ResourcesComponent>();
                Game.Scene.AddComponent<OpcodeTypeComponent>();
                Game.Scene.AddComponent<SessionComponent>();

                InitView.gameObject.SetActive(false);

                await ShowSplash();
                await ShowVersionCheck();

                Destroy(VersionFlowView.gameObject);
                VersionFlowView = null;
                Destroy(SplashView.gameObject);
                SplashView = null;

                GameDocInitView.Instance = InitView;
                InitView.gameObject.SetActive(true);
                await Awaiters.NextFrame;
                // 初始化资源组件
                BundleHelper.InitResourceComponent();

                Game.Hotfix.LoadHotfixAssembly();

                Game.Hotfix.GotoHotfix();

                Game.EventSystem.Run(EventIdType.TestHotfixSubscribMonoEvent, "TestHotfixSubscribMonoEvent");
            }
            catch (Exception e)
            {
                Log.Error(e);
            }

        }
        private async void ReportActivate()
        {
            if (VersionManager.BuildConfig.AdType.IsNullOrEmpty())
            {
                return;
            }
            var ReportActivate = PlayerPrefs.GetInt("ReportActivate", 0);
            if (ReportActivate == 0)
            {
                var ret = await PlatformInterface.ReportActivate(VersionManager.BuildConfig.AdType, string.Empty);
                if (ret.IsSuccess())
                {
                    PlayerPrefs.SetInt("ReportActivate", 1);
                }
            }
        }

        private void NewUserReportCall(string step, long consumeTime)
        {
            string clientVersion = VersionManager.FinalVersion;
            string clientVersionType = $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}";
            PlatformInterface.NewUserReport(clientVersion, clientVersionType, step, consumeTime);
        }

        private void _setPlatformApi()
        {
            PlatformAPISetting.AccountServerInfo = new PlatformServerInfo(Game.Config.AccountServerUrl, PlatformAPISetting.AccountSvrVersion);
            PlatformAPISetting.LoginServerInfo = new PlatformServerInfo(Game.Config.LoginServerUrl, PlatformAPISetting.LoginSvrVersion);
            PlatformAPISetting.ClientId = Game.Config.ClientId;
            PlatformAPISetting.ClientSecret = Game.Config.ClientSecret;
            PlatformAPISetting.ZoneName = Game.Config.ZoneName;
            PlatformAPISetting.ServiceCenterServerIp = new PlatformServerInfo(Game.Config.ServiceCenterServerIp, PlatformAPISetting.AccountSvrVersion);
            PlatformAPISetting.ServiceCenterServerH5Ip = Game.Config.ServiceCenterServerH5Ip;
            PlatformAPISetting.AppsFlyerReportServerIp = new PlatformServerInfo(Game.Config.AppsFlyerReportServerIp, string.Empty);
            PlatformAPISetting.ChinaReportServerIp = new PlatformServerInfo(Game.Config.ChinaReportServerIp, string.Empty);
            PlatformAPISetting.ServiceCenterServerH5HighServiceIp = Game.Config.ServiceHighServiceIp;
            PlatformAPISetting.PayServerInfo = new PlatformServerInfo(Game.Config.PayCenterServerIp, PlatformAPISetting.PaySvrVersion);
            PlatformAPISetting.PushServerUrl = Game.Config.PushServerUrl;
        }
        private async ETTask ShowVersionCheck()
        {
#if SkipVersionFlow
            VersionFlowView.gameObject.SetActive(false);
#else
            VersionFlowView.gameObject.SetActive(true);
            bool result = await VersionManager.Start(VersionFlowView, NewUserReportCall);
            if (!result)
            {
                Application.Quit();
                return;
            }
#endif
        }

        private async ETTask ShowSplash()
        {
#if SkipSplashView
            SplashView.gameObject.SetActive(false);
#else
            SplashView.gameObject.SetActive(true);
            await SplashView.Play();
            SplashView.gameObject.SetActive(false);
#endif
        }

        private void Update()
        {
            OneThreadSynchronizationContext.Instance.Update();
            Game.Hotfix.Update?.Invoke();
            Game.EventSystem.Update();
            TimerManager.Instance.Update();
        }

        private void LateUpdate()
        {
            //Game.Hotfix.LateUpdate?.Invoke();
            Game.EventSystem.LateUpdate();
            TimerManager.Instance.LateUpdate();
        }

        private void OnApplicationQuit()
        {
            Game.Hotfix.OnApplicationQuit?.Invoke();
            Game.Close();
        }

        private void OnApplicationPause(bool pause)
        {
            Game.Hotfix.OnApplicationPause?.Invoke(pause);
        }

#if UNITY_EDITOR && RAYCASTCHECK
        static Vector3[] fourCorners = new Vector3[4];
        private void OnDrawGizmos()
        {
            foreach (UnityEngine.UI.Graphic g in GameObject.FindObjectsOfType<UnityEngine.UI.Graphic>())
            {
                if (g.raycastTarget)
                {
                    RectTransform rectTransform = g.transform as RectTransform;
                    rectTransform.GetWorldCorners(fourCorners);
                    Gizmos.color = Color.blue;
                    for (int i = 0; i < 4; i++)
                        Gizmos.DrawLine(fourCorners[i], fourCorners[(i + 1) % 4]);

                }
            }
        }
#endif
    }
}