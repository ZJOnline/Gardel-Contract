using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static GameClass.UI.LinkImageText;
using Jing.ULiteWebView;

namespace ETHotfix
{
    [UIViewModel("PrivacyView", EnumUIType.Window)]
    public partial class PrivacyView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                Application.Quit();
            });
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                PlayerPrefsUtils.SetPrivacy(1);
                Hide();
            });

            protocolContext.OnClickHref = ClickHref;
        }
        private async void ClickHref(HrefInfo info)
        {
            if (info.id.Equals("1"))
            {
                //TipsView.ShowTipsView("111111");
                ShowUniWebView("https://www.huanyz.com/company/privacy_hano");
            }
            else if (info.id.Equals("2"))
            {
                //TipsView.ShowTipsView("222222");
                ShowUniWebView("https://www.huanyz.com/company/privacy_hano");

            }
        }
        //WebViewObject webViewObject;
        UniWebView uniWebView;
        GameObject buttonGo; 
        //private async void LoadUrl(string url)
        //{
        //    if (webViewObject == null)
        //    {
        //        webViewObject = (new GameObject("WebViewObject")).AddComponent<WebViewObject>();
        //        webViewObject.Init(
        //        cb: async (msg) =>
        //        {
        //            Debug.Log(string.Format("CallFromJS[{0}]", msg));
        //            if (webViewObject != null && msg.Contains("close"))
        //            {
        //                GameObject.Destroy(webViewObject.gameObject);
        //                webViewObject = null;
        //            }
        //        },
        //        err: (msg) =>
        //        {
        //            Debug.Log(string.Format("CallOnError[{0}]", msg));
        //        },
        //        httpErr: (msg) =>
        //        {
        //            Debug.Log(string.Format("CallOnHttpError[{0}]", msg));
        //        },
        //        started: (msg) =>
        //        {
        //            Debug.Log(string.Format("CallOnStarted[{0}]", msg));
        //        },
        //        hooked: (msg) =>
        //        {
        //            Debug.Log(string.Format("CallOnHooked[{0}]", msg));
        //        },
        //        ld: (msg) =>
        //        {
        //            Debug.Log(string.Format("CallOnLoaded[{0}]", msg));
        //            webViewObject.EvaluateJS(@"Unity.call('ua=' + navigator.userAgent)");

                   
        //        });
        //    }
        //    if (buttonGo==null)
        //    {
        //        buttonGo = new GameObject("Button", typeof(Button), typeof(RectTransform), typeof(Image));
        //        buttonGo.transform.SetParent(gameObject.transform);
        //        buttonGo.transform.localPosition = new Vector2(0, 0);
        //        buttonGo.SetSprite(UISpriteLoader.Common._common_button_guanbi, true);
        //        buttonGo.transform.localScale = buttonGo.transform.localScale = Vector2.one;
        //        RectTransform rectTransform = buttonGo.GetComponent<RectTransform>();
        //        rectTransform.anchorMin = new Vector2(1, 1);
        //        rectTransform.anchoredPosition = Vector2.zero;
        //        rectTransform.anchorMax = new Vector2(1, 1);
        //        rectTransform.pivot = new Vector2(1, 1);
        //        buttonGo.GetComponent<Button>().onClick.Add(() =>
        //        {
        //            GameObject.Destroy(webViewObject.gameObject);
        //            GameObject.Destroy(buttonGo);
        //        });

        //    }
        //    webViewObject.SetMargins(0,(int)((buttonGo.transform) as RectTransform).rect.height, 0, 0);
        //    webViewObject.SetVisibility(true);
        //    webViewObject.LoadURL(url); 
        //}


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
            if (buttonGo == null)
            {
                buttonGo = new GameObject("Button", typeof(Button), typeof(RectTransform), typeof(Image));
                buttonGo.transform.SetParent(gameObject.transform);
                buttonGo.transform.localPosition = new Vector2(0, 0);
                buttonGo.SetSprite(UISpriteLoader.Common._common_button_guanbi, true);
                buttonGo.transform.localScale = buttonGo.transform.localScale = Vector2.one;
                RectTransform rectTransform = buttonGo.GetComponent<RectTransform>();
                rectTransform.anchorMin = new Vector2(1, 1);
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.anchorMax = new Vector2(1, 1);
                rectTransform.pivot = new Vector2(1, 1);
                buttonGo.GetComponent<Button>().onClick.Add(() =>
                {
                    CloseUniWebView();
                    GameObject.Destroy(buttonGo);
                });

            }

            uniWebView.Frame = new Rect(0, 0, Screen.width, Screen.height);
            uniWebView.Load(url);
            uniWebView.Show();
        }
        protected override void OnClickMask()
        {

        }

        private async void CloseUniWebView()
        {
            if (uniWebView != null)
            {
                GameObject.Destroy(uniWebView.gameObject);
                uniWebView = null;
            }
        }
        protected override void OnShow()
        {
            protocolContext.text = GameDocument.Instance.StrLib[9521];
        }
    }
}
