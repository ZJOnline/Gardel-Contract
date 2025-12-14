using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.GameManager
{
    public partial class RuneTreasureManager : GameDocManagerBase, IStageAgent
    {
        long activityId => Activity.ID;
        public int DrawTimes;
        public RuneTreasureActivity Activity { get; private set; }
        public List<RuneTreasurePool> RuneTreasurePools { get => Activity.RuneTreasurePools; }
        public List<StageRewards> StageRewards { get => Activity.StageRewards; }
        public List<TargetMission> DailyMissionPro { get; private set; }
        public List<ShopigInfo> ShopInfos { get; private set; }
        public List<string> Records { get; private set; } = new List<string>();
        public event Action RefreshShop;

        //事件
        public event System.Action DrawRuneTreasureAction;
        public event System.Action RecordUpdate;
        public event System.Action DrawTimeChangeAction;
        public event Action DailyMissionUpdate;
        public RuneTreasure RuneTreasureCfg;
        IStageAgent stageAgent;
        protected override void OnInit()
        {
            RuneTreasureCfg = GameDoc.ExcelLoader.GetExcelData<RuneTreasure>()["id"][1];
            stageAgent = this;
        }
        public override void Reset()
        {
            Activity = null;
            DrawTimes = 0;
            DailyMissionPro = null;
            claimedProgress = null;
            ShopInfos = null;
            Records.Clear();
        }
        public async ETTask ReqInit(RuneTreasureActivity activity)
        {
            Records.Clear();
            this.Activity = activity;
            ShopInfos = new List<ShopigInfo>();
            foreach (var item in activity.BuyItemList)
            {
                var reward = item.RewardList[0];
                var shopInfo = new ShopigInfo()
                {
                    cfgPrice = new List<int> { (int)item.Price.Type, item.Price.Id, (int)item.Price.Num },
                    name = reward.Name,
                    residueCount = item.LimitBuyCount - item.AlreadBuyTimes,
                    goodsType = reward.Type,
                    itemId = reward.Id,
                    itemCount = (int)reward.Num,
                    Id = item.ItemIndex,
                    rarity = reward.Quality,
                    buyLimit = item.LimitBuyCount
                };
                ShopInfos.Add(shopInfo);
            }
            await ReqClaimRuneTreasureInfo();
        }


        /// <summary>
        /// 每日给领取奖励数量
        /// </summary>
        public int StageRewardsCount
        {
            get
            {
                int stageRewardsCount = StageRewards.Where((s) => s.NeedDrawTimes <= DrawTimes && !claimedProgress.Contains(s.Index)).Count();
                return stageRewardsCount;
            }
        }
        /// <summary>
        /// 每日可领奖励的数量
        /// </summary>
        public int DailyCanGetAwardCount
        {
            get
            {
                int dailyCount = Activity.RuneTreasureMissions.Where((s) => s.State == MissionStatusEnum.MseFinished).Count();
                return dailyCount;
            }
        }
        /// <summary>
        /// 钥匙数量
        /// </summary>
        public int KeyCount
        {
            get
            {
                long keyCount = (long)GameDocument.Instance.BagManager.GetItemNumber(GameDocument.Instance.RuneTreasureManager.RuneTreasureCfg.drawprice[1]);

                return (int)Mathf.Min(keyCount, int.MaxValue);
            }
        }



        /// <summary>
        /// 初始化符文密藏
        /// </summary>
        public async ETTask ReqClaimRuneTreasureInfo()
        {
            var response = await MessageSendHelper.CsClaimrunetreasureinfo(new CS_ClaimRuneTreasureInfo() { ActivityId = activityId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                DrawTimes = response.DrawTimes;
                claimedProgress = response.ClaimedProgress.ToList();
                DailyMissionPro = response.DailyMissionPro.ToList();
                Activity.InitMissions(DailyMissionPro, RuneTreasureCfg.dailymission);
                EventManager.Dispatch(HotfixEventId.RuneTreasureInitRedPoint);//红点初始化
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public void TryDrawRuneTreasure(int drawCard)
        {
            int itemId = RuneTreasureCfg.drawprice[1];
            int dimaondPrice = RuneTreasureCfg.keyprice[2];
            var res = ResUtil.GetNeedReplaceDaimondRes(drawCard, itemId, dimaondPrice, false, false);

            if (!res.IsEnoughRes)
            {//钻石不足
                ResUtil.DiamondLack();
            }
            else
            {
                ReqDrawRuneTreasure((int)drawCard);
            }
        }
        /// <summary>
        /// 抽符文密藏
        /// </summary>
        /// <param name="times"></param>
        public async void ReqDrawRuneTreasure(int times)
        {
            var response = await MessageSendHelper.CsDrawrunetreasure(new CS_DrawRuneTreasure() { ActivityId = activityId, DrawTimes = times, UseDiamond = true });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                DrawTimes = response.NewDrawTimes;
                List<RewardView> rewardViews = new List<RewardView>();
                List<RewardView> limitedRewardView = new List<RewardView>();
                foreach (var it in response.Limit)
                {
                    RewardView rewardView = new RewardView(it);
                    limitedRewardView.Add(rewardView);
                    rewardViews.Add(rewardView);
                }
                foreach (var it in response.Common)
                {
                    RewardView rewardView = new RewardView(it);
                    rewardViews.Add(rewardView);
                }
                CommGetView.Invoke(rewardViews).SetDecorator(limitedRewardView);
                stageAgent.UpdateViewAction?.Invoke();
                DrawRuneTreasureAction?.Invoke();
                EventManager.Dispatch(HotfixEventId.RuneTreasureStateRewardRedPoint);//阶段性奖励变化
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        /// <summary>
        /// 购买符文商品
        /// </summary>
        /// <param name="goodsIndex"></param>
        /// <param name="times"></param>
        public async void ReqBuyRuneTreasure(int goodsIndex, int times)
        {
            var response = await MessageSendHelper.CsBuyrunetreasure(new CS_BuyRuneTreasure() { ActivityId = activityId, GoodsIndex = goodsIndex, BuyTimes = times });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ShopigInfo item = ShopInfos.FirstOrDefault((s) => s.Id == response.NewBuyProgress.CfgId);
                item.residueCount = item.buyLimit - response.NewBuyProgress.Progress;
                RefreshShop?.Invoke();
                DrawRuneTreasureAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        [MessageHandler(MessageId.SC_RuneTreasureRecord)]
        public void OnRuneTreasureRecord(SC_RuneTreasureRecord notify)
        {
            string rewardStr = string.Empty;
            for (int i = 0; i < notify.Rewards.count; i++)
            {
                RewardView rewardView = new RewardView(notify.Rewards[i]);
                rewardStr += (i > 0 ? "," : string.Empty) + rewardView.Name.SetNameByQuality(rewardView.Quality);
            }
            string recordStr = string.Format(GameDocument.Instance.StrLib[1833], notify.PlayerName, rewardStr);
            var broadcastTemp = new Broadcast(1, recordStr);
            broadcastTemp.broadcastType = CommonTools.BroadcastType.EMS_RuneTrueTreasure;
            GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcastTemp);
            Records.Insert(0, recordStr);
            RecordUpdate?.Invoke();
        }
        [MessageHandler(MessageId.SC_UpdateRuneTreasureDailyMissionPro)]
        public void OnUpdateRuneTreasureDailyMissionPro(SC_UpdateRuneTreasureDailyMissionPro notify)
        {
            DailyMissionPro = notify.NewPro.ToList();
            Activity.UpdateMissions(DailyMissionPro);
            EventManager.Dispatch(HotfixEventId.RuneTreasureMissionRedPoint);//每日任务进度变化
            DailyMissionUpdate?.Invoke();
        }
        /// <summary>
        /// 领取符文阶段宝箱
        /// </summary>
        /// <param name="times"></param>
        public async ETTask<bool> ReqClaimRuneTreasureStageReward(int index)
        {
            var response = await MessageSendHelper.CsClaimrunetreasurestagereward(new CS_ClaimRuneTreasureStageReward() { ActivityId = activityId, Index = index });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                claimedProgress.Add(index);
                EventManager.Dispatch(HotfixEventId.RuneTreasureStateRewardRedPoint);//阶段性奖励变化
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            return false;
        }
        #region  领取进度相关
        public class RuneStateRewardsPoint : IStagePoint
        {
            public int Point => StageRewards.NeedDrawTimes;

            public int Index => StageRewards.Index;

            public IList<Reward> Rewards => StageRewards.Rewards;

            public StageRewards StageRewards;
            public RuneStateRewardsPoint(StageRewards data)
            {
                StageRewards = data;
            }

            public async ETTask<bool> ReqClaimStageReward(int index)
            {
                return await GameDocument.Instance.RuneTreasureManager.ReqClaimRuneTreasureStageReward(index);
            }
        }



        IList<int> claimedProgress;
        int IStageAgent.CurrentProgress => DrawTimes;
        /// <summary>
        /// 已经领取的进度宝箱
        /// </summary>
        IList<int> IStageAgent.ClaimedProgress => claimedProgress;
        List<IStagePoint> points = new List<IStagePoint>();
        List<IStagePoint> IStageAgent.Points
        {
            get
            {
                if (points.Count == 0)
                {
                    var list = StageRewards.OrderBy(s => s.NeedDrawTimes);
                    foreach (var it in list)
                    {
                        var point = new RuneStateRewardsPoint(it);
                        points.Add(point);
                    }
                }
                return points;
            }
        }

        Action IStageAgent.UpdateViewAction { get; set; }

        async ETTask<bool> IStageAgent.ReqClaimStageReward(int index)
        {
            return await ReqClaimRuneTreasureStageReward(index);
        }

        void IStageAgent.ShowAwardsAndUpdate(IStagePoint point)
        {
            //CommGetView.Invoke(point.Rewards.ToList()).HideAction = () =>
            //{
            //    stageAgent.UpdateViewAction?.Invoke();
            //};
            CommGetView.Invoke(point.Rewards.ToList());
        }
        #endregion
    }
}