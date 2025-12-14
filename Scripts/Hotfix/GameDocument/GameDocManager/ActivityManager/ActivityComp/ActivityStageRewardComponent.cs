using System;
using ETHotfix.Proto;
using ETModel;

namespace ETHotfix.GameManager
{
    public class ActivityStageRewardComponent : ActivityComp
    {
        /// <summary>
        /// 调用ActivityManager数据，活动数据有可能会比阶段奖励晚到
        /// </summary>
        public StageRewardInfo info
        {
            get
            {
                StageRewardInfo rewardInfo;
                GameDocument.Instance.ActivityManager.ActivityStageRewardInfos.TryGetValue(ActivityId, out rewardInfo);
                return rewardInfo;
            }
        }
        public Action OnInitInfo;
        public Action OnUpdateInfo;
        
        public ActivityStageRewardComponent()
        {
            EventManager.Regist(HotfixEventId.ActivityInitStageRewardInfo, OnActivityInitStageRewardInfo);
            EventManager.Regist(HotfixEventId.ActivityUpdateStageRewardInfo, OnActivityUpdateStageRewardInfo);
        }

        private void OnActivityInitStageRewardInfo(object obj)
        {
            var stageRewardInfo = obj as StageRewardInfo;
            if (stageRewardInfo == null || stageRewardInfo.ActivityId != ActivityId)
            {
                return;
            }
            OnInitInfo?.Invoke();
        }

        private void OnActivityUpdateStageRewardInfo(object obj)
        {
            var msg = obj as StageRewardInfo;
            if (msg == null || msg.ActivityId != ActivityId)
            {
                return;
            }
            OnUpdateInfo?.Invoke();
        }
        
        public async ETTask<bool> ReqClaimStageReward(int index)
        {
            CS_ClaimStageReward request = new CS_ClaimStageReward();
            request.ActivityId = ActivityId;
            request.RewardIndex = index;
            var response = await MessageSendHelper.CsClaimstagereward(request);
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess )
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }
            return true;
        }        
    }
}