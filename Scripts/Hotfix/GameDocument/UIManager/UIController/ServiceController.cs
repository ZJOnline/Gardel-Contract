using ETHotfix.GameManager;
using ETModel;
using GPPlatform;
using Jing.ULiteWebView;
using UnityEngine;

namespace ETHotfix
{
    public class ServiceController : UIControllerBase
    {
        [UIFieldInit("BtnService")]
        public CImage BtnService_Image;
        [UIFieldInit("BtnService")]
        public ButtonEx BtnService_ButtonEx;
        [UIFieldInit("BtnService")]
        public UnityEngine.UI.HorizontalLayoutGroup BtnService_HorizontalLayoutGroup;

        //WebViewObject webViewObject;
        UniWebView uniWebView;

        protected override void OnAwake()
        {
            if (PlayerManager.isHighService)
            {
                UniWebViewLogger.Instance.LogLevel = UniWebViewLogger.Level.Verbose;
            }
            else
            {
                ULiteWebView.Ins.RegistJsInterfaceAction("callUnity", (param) =>
                {
                    if (param == "close")
                    {
                        ULiteWebView.Ins.Close();
                    }
                });
            }

            BtnService_ButtonEx.onClick.Add(() =>
            {
                var url = LoadUrl();
                Debug.Log(url);
                if (PlayerManager.isHighService)
                {
                    ShowUniWebView(url);
                }
                else
                {
                    ULiteWebView.Ins.Show(0, 0, 0, 0);
                    ULiteWebView.Ins.LoadUrl(url);
                }
            });
        }

        private string LoadUrl()
        {
            var userId = GameDocument.Instance.LoginManager.accountInfo.UserId;
            var userName = GameDocument.Instance.PlayerManager.PlayerName;
            var roleId = GameDocument.Instance.PlayerManager.PlayerId;
            var userToken = GameDocument.Instance.LoginManager.accountInfo.Token;
            var secret = PlatformAPISetting.ClientSecret;
            var serverIndex = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverIndex : "0";
            var lang = StrLib.ConvertLanguageToPlatformLanguage(GameDocument.Instance.GameLanguage);
            var clientId = PlatformAPISetting.ClientId;
            var chanel = PlatformAPISetting.Channel.ToString();
            var platform = PlatformAPISetting.Platform;
            var device = SystemInfo.deviceModel;
            var httpParam = $"userId={userId}&userName={userName}&userToken={userToken}&serverIndex={serverIndex}&secret={secret}&lang={lang}&clientId={clientId}&channel={chanel}";
            var url = $"{PlatformAPISetting.ServiceCenterServerH5Ip}?{httpParam}";
            if (PlayerManager.isHighService)
            {
                httpParam = $"userId={userId}&token={userToken}&serverIndex={serverIndex}&clientId={clientId}&channel={chanel}&platform={platform}&device={device}&roleId={roleId}&roleName={userName}&languageType={lang}";
                url = $"{PlatformAPISetting.ServiceCenterServerH5HighServiceIp}?{httpParam };";
            }
            url = System.Uri.EscapeUriString(url);
            return url;
        }

        /*
        private async void ShowWebViewObject(string url)
        {
            if (webViewObject == null)
            {
                webViewObject = (new GameObject("WebViewObject")).AddComponent<WebViewObject>();
                webViewObject.Init(
                cb: async (msg) =>
                {
                    Debug.Log(string.Format("CallFromJS[{0}]", msg));
                    if (webViewObject != null && msg.Contains("close"))
                    {
                        GameObject.Destroy(webViewObject.gameObject);
                        webViewObject = null;

                        await Awaiters.NextFrame;
                        await Awaiters.NextFrame;
                        Screen.orientation = ScreenOrientation.Landscape;
                        Screen.autorotateToPortrait = false;
                        Screen.autorotateToPortraitUpsideDown = false;
                        Screen.autorotateToLandscapeLeft = true;
                        Screen.autorotateToLandscapeRight = true;
                    }
                },
                err: (msg) =>
                {
                    Debug.Log(string.Format("CallOnError[{0}]", msg));
                },
                httpErr: (msg) =>
                {
                    Debug.Log(string.Format("CallOnHttpError[{0}]", msg));
                },
                started: (msg) =>
                {
                    Debug.Log(string.Format("CallOnStarted[{0}]", msg));
                },
                hooked: (msg) =>
                {
                    Debug.Log(string.Format("CallOnHooked[{0}]", msg));
                },
                ld: (msg) =>
                {
                    Debug.Log(string.Format("CallOnLoaded[{0}]", msg));
                    webViewObject.EvaluateJS(@"Unity.call('ua=' + navigator.userAgent)");
                });
            }
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            await Awaiters.NextFrame;
            await Awaiters.NextFrame;

            webViewObject.SetMargins(0, 0, 0, 0);
            webViewObject.SetVisibility(true);
            webViewObject.LoadURL(url);
        }
        */

        private async void ShowUniWebView(string url)
        {
            if (uniWebView == null)
            {
                uniWebView = (new GameObject("uniWebView")).AddComponent<UniWebView>();
                uniWebView.OnMessageReceived += async (webview, msg) =>
                {
                    Log.Msg(msg);
                    if (msg.Path.Contains("close"))
                    {
                        CloseUniWebView();
                    }
                };
                uniWebView.OnShouldClose += (webview) =>
                {
                    CloseUniWebView();
                    return true;
                };
            }
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
            await Awaiters.Seconds(0.8f);

            uniWebView.Frame = new Rect(0, 0, Screen.width, Screen.height);
            uniWebView.Load(url);
            uniWebView.Show();
        }

        private async void CloseUniWebView()
        {
            Log.Debug("CloseUniWebView1");
            if (uniWebView != null)
            {
                Log.Debug("CloseUniWebView2");
                GameObject.Destroy(uniWebView.gameObject);
                uniWebView = null;

                await Awaiters.NextFrame;
                await Awaiters.NextFrame;
                Screen.orientation = ScreenOrientation.Landscape;
                Screen.autorotateToPortrait = false;
                Screen.autorotateToPortraitUpsideDown = false;
                Screen.autorotateToLandscapeLeft = true;
                Screen.autorotateToLandscapeRight = true;
            }
        }
    }
}
