using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ScratchFunActivity : Activity, IShowActivity, IRequestableActivity
    {
        private string m_activityName;
        public override string Name => m_activityName;
        public string PageNodeName => "ScratchFunPage";

        private string m_activityDescrib;
        public override string ActivityDescrib => m_activityDescrib;

        /// <summary> 刮奖区显示 </summary>
        public List<RewardView> RewardGrids { get; private set; }
        /// <summary> 累计刮奖次数 </summary>
        public int CumuScratchTime { get; private set; }

        private Stack<BingoRecord> m_bingRecord = new Stack<BingoRecord>();
        private List<ScratchCumuBonus> m_cumuBonusOption = new List<ScratchCumuBonus>();
        /// <summary> 当中奖广播信息更新时触发 </summary>
        public event Action OnBingoMessageUpdated;

        public ScratchFunActivity(ClientActivity activityData) : base(activityData)
        {
            RewardGrids = new List<RewardView>();

            m_cumuBonusOption = new List<ScratchCumuBonus>();
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ScratchLotteryParams>()["id"][1];
            for (int i = 0; i < config.progressreward.Count; i++)
            {
                var proConf = config.progressreward[i];
                m_cumuBonusOption.Add(new ScratchCumuBonus(proConf[0], proConf[1], i));
            }

            MessageDispatcher.AddListener(MessageId.SC_LotteryMarquee, OnNewMessageArrived);
        }

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            m_activityName = activityData.Title;
            m_activityDescrib = activityData.Desc;
        }

        public async ETTask RequestServerData()
        {
            var response = await MessageSendHelper.CsScratchlottery(new CS_ScratchLottery());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                return;
            }

            RewardGrids.Clear();
            foreach (var lr in response.Result.OrderBy(lr => lr.X * 10 + lr.Y))
            {
                RewardGrids.Add(new RewardView(RewardTypeEnum.RtePet, lr.PetBookId, 1));
            }
            CumuScratchTime = response.ScratchTimes;

            foreach (var bonus in m_cumuBonusOption)
            {
                bonus.IsClaim = response.ClaimedIndex.Contains(bonus.Index);
            }
        }

        private void OnNewMessageArrived(object msgObj)
        {
            if (msgObj is SC_LotteryMarquee msg)
            {
                m_bingRecord.Push(new BingoRecord(msg));
                OnBingoMessageUpdated?.Invoke();
            }
        }

        public async ETTask ClaimCumuReward(ScratchCumuBonus bonus)
        {
            var response = await MessageSendHelper.CsClaimlotteryprogressreward(new CS_ClaimLotteryProgressReward { Index = bonus.Index });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                await RequestServerData();
            }
        }

        /// <summary>
        /// 领取奖励,如果领取失败，返回null
        /// </summary>
        /// <returns></returns>
        public async ETTask<bool> ClaimReward()
        {
            var response = await MessageSendHelper.CsSettlelottery(new CS_SettleLottery());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }
            else
            {
                await RequestServerData();
                return true;
            }

        }

        /// <summary> 获得刮奖累计次数进度的最大值(配置的累计奖励中所需累计次数最大的一个) </summary>
        public int GetCumuScratchTimeMaxRecord()
        {
            int maxTargetTime = 0;
            foreach (var cumuBonus in m_cumuBonusOption)
            {
                maxTargetTime = maxTargetTime > cumuBonus.TargetTime ? maxTargetTime : cumuBonus.TargetTime;
            }

            return maxTargetTime;
        }

        /// <summary> 获得刮奖累计奖励选项 </summary>
        public List<ScratchCumuBonus> GetCumuScratchBonus()
        {
            return m_cumuBonusOption;
        }

        /// <summary> 最先获得的在最上面 </summary>
        public List<BingoRecord> GetBingoRecord()
        {
            return m_bingRecord.ToList();
        }

        public class ScratchCumuBonus
        {
            public int Index { get; private set; }

            public ScratchCumuBonus(int targetTime, int rewardId, int index)
            {
                TargetTime = targetTime;
                var reward = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardId];
                Bonus = new RewardView(reward.showreward[0]);
                Index = index;
            }

            /// <summary> 累计奖励次数 </summary>
            public int TargetTime { get; private set; }
            /// <summary> 累计奖励 </summary>
            public RewardView Bonus { get; private set; }
            /// <summary> 表示是否已经领取 </summary>
            public bool IsClaim { get; set; }
        }

        public class BingoRecord
        {
            public BingoRecord(SC_LotteryMarquee msg)
            {
                SelfRecord = msg.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId;
                LuckyManName = msg.PlayerName;
                Bonus = new List<RewardView>();
                foreach (var reward in msg.Reward)
                    Bonus.Add(new RewardView(reward));
            }

            public bool SelfRecord { get; private set; }
            public string LuckyManName { get; private set; }
            public List<RewardView> Bonus { get; private set; }
        }
    }
}
