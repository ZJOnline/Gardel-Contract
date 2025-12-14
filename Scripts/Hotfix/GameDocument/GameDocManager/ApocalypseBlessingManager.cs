using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ApocalypseBlessingManager : GameDocManagerBase
    {
        public event Action OnMissionDataUpdated;
        public event Action OnMissionDataInited;
        private int mApocalypseBlessingPoint;

        public int ApocalypseBlessingPoint { get => mApocalypseBlessingPoint; }

        protected override void OnInit()
        {

        }

        public override void Reset()
        {
            mApocalypseBlessingPoint = 0;
        }
        public async ETTask ClaimApocalypseBlessingInfo()
        {
            var response = await MessageSendHelper.CsClaimapocalypseblessinginfo(new CS_ClaimApocalypseBlessingInfo());
            mApocalypseBlessingPoint = response.CurPro;
            foreach (var item in response.MissionPro)
            {
                var findIt = GameDocument.Instance.ActivityManager.ApocalypseBlessingActivity.MissionList.FirstOrDefault(s => s.MissionId == item.CfgId);
                if (findIt!=null)
                {
                    findIt.DoUpdate(item.Progress,item.Status);
                }
            }
            OnMissionDataInited?.Invoke();
        }

        public async void ClaimActivityReward(int missionCfgId)
        {
            if (GameDoc.ActivityManager.ApocalypseBlessingActivity != null)
            {
                var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = GameDoc.ActivityManager.ApocalypseBlessingActivity.ID, Index = missionCfgId });
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {

                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        [MessageHandler(MessageId.SC_ApocalypseBlessingUpdate)]
        private void scApocalypseBlessingUpdate(SC_ApocalypseBlessingUpdate sC_ApocalypseBlessing)
        {
            mApocalypseBlessingPoint = sC_ApocalypseBlessing.CurPro;
            OnMissionDataUpdated?.Invoke();
        }
    }


}
