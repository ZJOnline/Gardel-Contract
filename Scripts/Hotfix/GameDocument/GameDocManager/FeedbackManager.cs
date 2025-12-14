using GPCommon;
using GPPlatform;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GPPlatform.CustomServiceGetWoDetail;
using static GPPlatform.CustomServiceGetWoinfos;

namespace ETHotfix.GameManager
{
    public class WoInfoDetail
    {
        public WoInfo woInfo;
        public bool followUp;
        public string qutitle;
        public List<Detail> details;
    }

    public class FeedbackManager : GameDocManagerBase
    {
        public delegate void OnHistoryUpdateHandle();
        public event OnHistoryUpdateHandle OnHistoryUpdate;
        public Action TimesAction;
        public List<WoInfo> HistoryInfo;

        public DateTime SubmitTime;
        private GPCommon.Timer _timer;
        private const float Interval = 30f;

        public bool redpointflag;
        public int count;
        public bool SendGetRed;
        protected override void OnInit()
        {
            HistoryInfo = new List<WoInfo>();
        }

        public async void GetRed()
        {
            Debug.Log("getRed");
            if (SendGetRed == false)
            {
                if (GameDoc.LoginManager.accountInfo != null)
                {
                    SendGetRed = true;
                    var req = await PlatformInterface.CustomServiceRedPoint(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, LoginManager.ServerIndex);
                    if (PlatformInterface.IsSuccess(req))
                    {
                        TimesAction?.Invoke();
                        redpointflag = req.flag;
                        count = req.count;
                    }
                    SendGetRed = false;
                }
            }

        }
        public void GetRedStart()
        {
            if (_timer != null)
            {
                _timer.Restart();
            }
            else
            {
                _timer = GPCommon.Timer.EndlessRepeat(Interval, GetRed, null);
            }

        }


        public async void GetHistory()
        {
            var req = await PlatformInterface.CustomServiceGetWoinfos(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, LoginManager.ServerIndex);
            if (PlatformInterface.IsSuccess(req))
            {
                HistoryInfo = req.woInfos.ToList();
                OnHistoryUpdate?.Invoke();

            }
        }

        public async void GetWoDetail(string woId, Action<WoInfoDetail> action)
        {
            var req = await PlatformInterface.CustomServiceGetWoDetail(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, woId);
            if (PlatformInterface.IsSuccess(req))
            {
                WoInfoDetail detail = new WoInfoDetail();
                detail.woInfo = HistoryInfo.FirstOrDefault(s => s.woId == woId);
                detail.followUp = req.followUp;
                detail.qutitle = req.qutitle;
                detail.details = JsonConvert.DeserializeObject<Detail[]>(req.details).ToList();
                action.Invoke(detail);
            }
            TipsView.ShowTipsView(req.retDes);
        }

        public async void Submit(string title, string question, Action action)
        {
            var req = await PlatformInterface.CustomServiceSubmitQuestion(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, GameDoc.PlayerManager.PlayerName, LoginManager.ServerIndex, title, question, string.Empty);
            if (PlatformInterface.IsSuccess(req))
            {
                action?.Invoke();
                SubmitTime = CommonTools.ServerTime;
            }
            TipsView.ShowTipsView(req.retDes);
        }
        public async void ContinueSubmit(string woId, string question, Action action)
        {
            var req = await PlatformInterface.CustomServiceContinueQuestion(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, question, woId);
            if (PlatformInterface.IsSuccess(req))
            {
                action?.Invoke();
            }
            TipsView.ShowTipsView(req.retDes);
        }

        public async void DeleteWoInfo(List<string> woinfoIdx, Action action)
        {
            if (woinfoIdx.Count > 0)
            {
                var req = await PlatformInterface.CustomServiceDelWoinfos(GameDoc.LoginManager.accountInfo.UserId, GameDoc.LoginManager.accountInfo.Token, woinfoIdx);
                if (PlatformInterface.IsSuccess(req))
                {
                    foreach (var item in woinfoIdx)
                    {
                        var itemObj = HistoryInfo.FirstOrDefault(s => s.woId == item);
                        HistoryInfo.Remove(itemObj);
                    }
                    action?.Invoke();
                }
                TipsView.ShowTipsView(req.retDes);
            }
        }
        public override void Reset()
        {
            _timer.TryKill();
            HistoryInfo.Clear();
            redpointflag = false;
            count = 0;
            SendGetRed = false;
            SubmitTime = default;
        }

    }


}

