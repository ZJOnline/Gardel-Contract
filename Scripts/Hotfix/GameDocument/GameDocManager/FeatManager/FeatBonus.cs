using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public class FeatBonus
    {
        /// <summary> 高级勋章奖励 </summary>
        public List<Bonus> ExtraBonus { get; private set; }
        /// <summary> 基本勋章奖励 </summary>
        public List<Bonus> NormalBonus { get; private set; }
        /// <summary> 功勋值条件 </summary>
        public int FeatTargetValue { get; private set; }

        /// <summary> 表示基本勋章奖励是否已领取 </summary>
        public bool IsClaimedNormal { get; private set; }
        /// <summary> 表示额外勋章奖励是否已领取 </summary>
        public bool IsClaimedExtra { get; private set; }

        /// <summary> 指示是否已经达成功勋值条件 </summary>
        public bool IsArrivableToClaim => FeatTargetValue <= m_featbonusHost.CurrentFeatValue;

        public EnumState State
        {
            get
            {
                if (!IsArrivableToClaim) return EnumState.NotEnoughFeatValue;

                if (!IsClaimedNormal) return EnumState.CanClaim;

                if (IsClaimedNormal && !IsClaimedExtra)
                {
                    if (m_featbonusHost.State == FeatManager.EnumFeatServiceState.Normal)
                        return EnumState.ClaimedBasicButExtraBonusLocked;
                    else
                        return EnumState.ClaimedBasicButExtraBonusUnClaimed;
                }

                return EnumState.ClaimedAll;
            }
        }

        public async void BeginClaim()
        {
            var response = await MessageSendHelper.CsClaimfeatsreward(new CS_ClaimFeatsReward { CfgId = Id });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        }

        public int Id { get; private set; }
        private FeatInfo m_featbonusHost;
        public FeatBonus(FeatsRewardConfig config, FeatInfo featBonusHost)
        {
            Id = config.id;
            m_featbonusHost = featBonusHost;
            ExtraBonus = new List<Bonus>();
            FeatTargetValue = config.featsneed;
            var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][config.advancedreward];
            if (rewardConf != null)
            {
                foreach (var rewardData in rewardConf.showreward)
                {
                    ExtraBonus.Add(new Bonus(rewardData, this, true));
                }
            }

            NormalBonus = new List<Bonus>();
            rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][config.basicreward];
            if (rewardConf != null)
            {
                foreach (var rewardData in rewardConf.showreward)
                {
                    NormalBonus.Add(new Bonus(rewardData, this, false));
                }
            }
        }

        public void UpdateState(
            IList<int> claimedExtraRewards,
            IList<int> claimedNormalRewards
            )
        {
            IsClaimedExtra = claimedExtraRewards.Contains(Id);
            IsClaimedNormal = claimedNormalRewards.Contains(Id);
        }

        public class Bonus
        {
            public RewardView Reward { get; private set; }

            private FeatBonus m_bonusHost;
            private bool m_isExtraBonus;

            public bool IsLocked
            {
                get
                {
                    if (!m_isExtraBonus) return false;

                    return m_bonusHost.m_featbonusHost.State == FeatManager.EnumFeatServiceState.Normal;
                }
            }
            public bool IsClaimed
            {
                get
                {
                    if (m_isExtraBonus)
                        return m_bonusHost.IsClaimedExtra;
                    else
                        return m_bonusHost.IsClaimedNormal;
                }
            }

            public Bonus(List<int> rewardData, FeatBonus bonusHost, bool isExtraBonus)
            {
                Reward = new RewardView(rewardData);
                m_bonusHost = bonusHost;
                m_isExtraBonus = isExtraBonus;
            }
        }

        public enum EnumState
        {
            /// <summary> 未满足功勋值 </summary>
            NotEnoughFeatValue,
            /// <summary> 可领取 </summary>
            CanClaim,
            /// <summary> 已领取普通奖励，但额外奖励因被锁定未领取 </summary>
            ClaimedBasicButExtraBonusLocked,
            /// <summary> 已领取普通奖励，但额外奖励未领取 </summary>
            ClaimedBasicButExtraBonusUnClaimed,
            /// <summary> 全部已领取 </summary>
            ClaimedAll
        }
    }
}
