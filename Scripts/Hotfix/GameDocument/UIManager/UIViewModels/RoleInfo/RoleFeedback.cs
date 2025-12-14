using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using System;
using Jing.ULiteWebView;
using GPPlatform;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class RoleFeedback : UIControllerBase
    {

        [UIFieldInit("HistoryNode")]
        public GameObject HistoryNode;
        [UIFieldInit("IssueDetailsNode")]
        public GameObject IssueDetailsNode;
        [UIFieldInit("FeedWriteNode")]
        public GameObject FeedWriteNode;
        [UIFieldInit("DeleteNode")]
        public GameObject DeleteNode;
        [UIFieldInit("ContinueWriteNode")]
        public GameObject ContinueWriteNode;

        [UIFieldInit("Historywrite")]
        public ButtonEx Historywrite;
        [UIFieldInit("Historydelet")]
        public ButtonEx Historydelet;

        protected override void OnAwake()
        {
            ULiteWebView.Ins.RegistJsInterfaceAction("callUnity", (param) =>
            {
                if (param == "close")
                {
                    ULiteWebView.Ins.Close();
                }
            });
            Historywrite.onClick.Add(() =>
            {
                ULiteWebView.Ins.Show(0, 0, 0, 0);
                var userId = GameDocument.Instance.LoginManager.accountInfo.UserId;
                var userName =  GameDocument.Instance.PlayerManager.PlayerName;
                var userToken = GameDocument.Instance.LoginManager.accountInfo.Token;
                var secret = PlatformAPISetting.ClientSecret;
                var serverIndex = LoginManager.CurServInfo != null ? LoginManager.CurServInfo.serverIndex : "0";
                var lang =StrLib.ConvertLanguageToPlatformLanguage(GameDocument.Instance.GameLanguage);
                var clientId = PlatformAPISetting.ClientId;
                var chanel = PlatformAPISetting.Channel.ToString();
                var httpParam = $"userId={userId}&userName={userName}&userToken={userToken}&serverIndex={serverIndex}&secret={secret}&lang={lang}&clientId={clientId}&channel={chanel}";
                ULiteWebView.Ins.LoadUrl($"http://{PlatformAPISetting.ServiceCenterServerIp}/index.html?{httpParam}");
               // HistoryNode.SetActive(false);
               // FeedWriteNode.SetActive(true);
            });
            Historydelet.onClick.Add(() =>
            {
                HistoryNode.SetActive(false);
                DeleteNode.SetActive(true);
            });
        }

        protected override void OnShow()
        {
            HistoryNode.SetActive(true);
            IssueDetailsNode.SetActive(false);
            FeedWriteNode.SetActive(false);
            DeleteNode.SetActive(false);
            ContinueWriteNode.SetActive(false);
        }

    }
}

