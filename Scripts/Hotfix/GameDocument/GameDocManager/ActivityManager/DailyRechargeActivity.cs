using UnityEngine;
using UnityEditor;
using ETHotfix.Proto;
using ETModel;
using System.Collections.Generic;
using static ETHotfix.UIControllerBase;

namespace ETHotfix.GameManager
{
    public class DailyRechargeData
    {
        public List<RewardView> RewardViews;
        public int index;
    }
    public class DailyRechargeManager : GameDocManagerBase
    {
        public DayDayRecharge DayDayRecharge { get; private set; }
        /// <summary>
        /// 充值更新
        /// </summary>
        public event System.Action RechargeUpdateAction;
        /// <summary>
        /// 奖励状态更新
        /// </summary>
        public event System.Action RewardStateUpdate;
        public List<DailyRechargeData> RechargeDatas { get; private set; } = new List<DailyRechargeData>();
        public List<List<RewardView>> RewardViews { get; private set; } = new List<List<RewardView>>();
        public override void Reset()
        {
            DayDayRecharge = null;
            RechargeDatas.Clear();
            RewardViews.Clear();
        }
        [MessageHandler(MessageId.SC_UpdateDayDayRechargeInfo)]
        public void SC_UpdateDayDayRechargeInfo(SC_UpdateDayDayRechargeInfo notify)
        {
            if (DayDayRecharge == null)
            {
                Debug.LogError("未初始化DailyRechargeActivity");
                return;
            }
            DayDayRecharge.ClaimTodayFree = notify.ClaimTodayFree;
            DayDayRecharge.CanClaimRechargeIndex = notify.CanClaimedRechargeIndex;
            DayDayRecharge.ClaimedRechargeIndex = notify.ClaimedRechargeIndex;
            DayDayRecharge.ShowRewardIndex = notify.ShowRewardIndex;
            RewardStateUpdate?.Invoke();
        }
        public async ETTask<bool> CS_ClaimDayDayRechargeReward(int type, int index)
        {
            var response = await MessageSendHelper.CsClaimdaydayrechargereward(new Proto.CS_ClaimDayDayRechargeReward() { ClaimIndex = index, ClaimType = type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            return false;
        }
        [MessageHandler(MessageId.SC_PlayerCurRecharge)]
        public void PlayerCurRecharge(SC_PlayerCurRecharge notify)
        {
            if (DayDayRecharge == null)
                return;
            DayDayRecharge.TodayRecharge = notify.TodayRecharge;
            RechargeUpdateAction?.Invoke();
        }
        public void InitData(DayDayRecharge data)
        {
            DayDayRecharge = data;
            RechargeDatas.Clear();
            RewardViews.Clear();
            int listCount = DayDayRecharge.RechargeReward.count;
            for (int i = 0; i < listCount; i++)
            {
                var rewardViews = new List<RewardView>();
                List<RewardView> list = new List<RewardView>();
                foreach (var it in DayDayRecharge.RechargeReward[i].Reward)
                {
                    RewardView rewardView = new RewardView(it);
                    rewardViews.Add(rewardView);
                    list.Add(rewardView);
                }
                RechargeDatas.Add(new DailyRechargeData() { index = i, RewardViews = rewardViews });
                RewardViews.Add(list);
            }
            if (RewardViews.Count >= 2)//将最后的超值大奖放到倒数第二个奖励中显示
            {
                RewardViews[listCount - 2].InsertRange(0, RewardViews[listCount - 1]);
            }
        }
        public void RestToNewDayData()
        {
            if (DayDayRecharge != null)
            {
                DayDayRecharge.TodayRecharge = 0;
                RechargeUpdateAction?.Invoke();
            }
        }
    }

    public class DailyRechargeActivity : GeneralActivity, IShowActivity, IActivityRedGetAward
    {
        public override int HasGetAwardCount
        {
            get
            {
                int count = 0;
                var data = GameDocument.Instance.DailyRechargeManager.DayDayRecharge;
                //if (!GameDocument.Instance.DailyRechargeManager.DayDayRecharge.ClaimTodayFree)
                //{
                //    count++;
                //}
                foreach (var it in data.CanClaimRechargeIndex)
                {
                    if (!data.ClaimedRechargeIndex.Contains(it))
                    {
                        count++;
                        break;
                    }
                }
                return count;
            }
        }
        public DailyRechargeActivity(ClientActivity activityData) : base(activityData)
        {
        }
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            GameDocument.Instance.DailyRechargeManager.InitData(activityData.DayDayRecharge);
        }
        public override string PageNodeName => AssetList.DailyRechargeActivityPage;

        public async ETTask<bool> ClaimDayDayRechargeReward(int type, int index)
        {
            return await GameDocument.Instance.DailyRechargeManager.CS_ClaimDayDayRechargeReward(type, index);
        }

    }
}