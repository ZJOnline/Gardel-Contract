using ETHotfix.GameManager;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public class DailyProducLimit
    {
        public readonly int Id;
        /// <summary> 目标奖励 </summary>
        public readonly RewardView TargetReward;
        /// <summary> 产出上限基础值 </summary>
        public readonly int LimitValueBase;
        /// <summary> 当前已产出 </summary>
        public int CurrentValue { get; private set; }
        /// <summary> 产出上限最终值 </summary>
        public int FinalLimitValue
        {
            get
            {
                var vipConf = GameDocument.Instance.PlayerManager.VipAddition;
                var factor = 1000 + vipConf.minedailyrewardexrate;
                factor += GameDocument.Instance.MinecraftManager.MineGrade.GetPlusFactorByType(MineGrade.PlusTypeEnum.Type4);
                return (int)(LimitValueBase * factor / 1000f); //避免浮点数误差
            }
        }

        public DailyProducLimit(int id, RewardView targetReward, int limitValueBase)
        {
            TargetReward = targetReward;
            LimitValueBase = limitValueBase;
            Id = id;
        }

        public DailyProducLimit(MineRewardConfig conf)
            : this(
                  conf.minerewardtype,
                  new RewardView(conf.rewartype, conf.rewardid, 0),
                  conf.dailyrrewarlimit)
        {
        }

        public void UpdateCurrentValue(int value)
        {
            CurrentValue = value;
        }

        public void Reset()
        {
            CurrentValue = default;
        }
    }
}
