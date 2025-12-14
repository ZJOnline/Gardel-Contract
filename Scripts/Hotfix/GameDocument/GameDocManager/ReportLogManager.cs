using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.HttpPlatform;
using ETHotfix;
using ETHotfix.GameManager;
using System;

namespace ETHotfix.GameManager
{
    public enum FeaturesEnum
    {
        ConnectGameServer = 0,
        Login = 1,
        EnterFight = 2,
        BattleResult = 3,
        EnterTheWar = 4,
        JoinMistForest = 5,
        ClaimPointCopyInfo = 6,
        ClaimActivityRanking = 7,
        ClaimArenaInfo = 8,
        ClaimActivity = 9,
    }
    public sealed class ReportLogManager
    {
        static ReportLogManager instance = null;
        GPCommon.Timer _timer = null;
        private const float Interval = 5f;
        private const float TimeOut = 10;
        Dictionary<FeaturesEnum, long> keyValuePairs = new Dictionary<FeaturesEnum, long>();
        List<FeaturesEnum> tempRemove = new List<FeaturesEnum>();
        public static ReportLogManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ReportLogManager();

                }
                return instance;
            }
        }
        private ReportLogManager()
        {
            _timer = GPCommon.Timer.EndlessRepeat(Interval, TimeUpdate, null);
        }

        private void TimeUpdate()
        {
            if (keyValuePairs.Count>0)
            {
                tempRemove.Clear();
                foreach (var item in keyValuePairs)
                {
                   var beforTime= new DateTime(item.Value);
                    var duration = (DateTime.Now - beforTime).TotalMilliseconds;
                    if ((duration / 1000) >= TimeOut)
                    {
                        SendHttp(item.Key,-1);
                        tempRemove.Add(item.Key);
                    }
                }
                foreach (var item in tempRemove)
                {
                    keyValuePairs.Remove(item);
                }

            }
        }

        public void ReportRecording(FeaturesEnum featuresEnum)
        {
            if (!keyValuePairs.ContainsKey(featuresEnum))
            {
                keyValuePairs.Add(featuresEnum, DateTime.Now.Ticks);
            }
        }


        public void ReportRecordEnd(FeaturesEnum featuresEnum)
        {
            if (keyValuePairs.ContainsKey(featuresEnum))
            {
                var beforTime = new DateTime(keyValuePairs[featuresEnum]);
                var duration = (DateTime.Now - beforTime).TotalMilliseconds;
                SendHttp(featuresEnum, (long)duration);
                keyValuePairs.Remove(featuresEnum);
            }
        }

        public void ClearRecord(FeaturesEnum featuresEnum)
        {
            keyValuePairs.Remove(featuresEnum);
        }
        public void ClearAllRecord()
        {
            keyValuePairs.Clear();
        }
        private void SendHttp(FeaturesEnum featuresEnum, long duration)
        {
            int.TryParse(LoginManager.ServerIndex, out int ServerIndex);
            if (GameDocument.Instance.LoginManager.accountInfo!=null)
            {
                HttpPlatformInterface.ReportServer(GameDocument.Instance.LoginManager.accountInfo.UserId, featuresEnum.ToString(), ServerIndex, duration);
            }
        }

    }

}
