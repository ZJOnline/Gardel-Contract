using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 排行榜分项奖励信息 </summary>
    public class RankTargetReward
    {
        RankingTargetRewardItem m_protoData;

        public RankInstance RankHost { get; }

        /// <summary> 配置表ID </summary>
        public int ConfigId { get; }
        /// <summary> 配置表 </summary>
        public RankRewardTargetConfig Config
            => GameDocument.Instance.ExcelLoader.GetExcelData<RankRewardTargetConfig>()["id"][ConfigId];
        /// <summary> 目标描述 </summary>
        public string TargetDescirb => GameDocument.Instance.StrLib[Config.targetdes];
        public int TargetValue => Config.targetvalue;
        /// <summary> 奖励列表 </summary>
        public List<RewardView> RewardList { get; } = new List<RewardView>();
        /// <summary> 奖励状态 </summary>
        public BonusStateEnum State
        {
            get => m_protoData != null ? m_protoData.BonusState : default;
            set { if (m_protoData != null) m_protoData.BonusState = value; }
        }
        /// <summary> 达成目标玩家名 </summary>
        public string TargetPlayerName => m_protoData != null ? m_protoData.PlayerName : string.Empty;
        /// <summary> 达成目标玩家头像框 </summary>
        public int TargetPlayerBorder => m_protoData != null ? m_protoData.AvatarBorder : default;
        /// <summary> 达成目标玩家头像 </summary>
        public int TargetPlayerAvatar => m_protoData != null ? m_protoData.PlayerAvatar : default;
        /// <summary> 达成目标玩家头像框排名 </summary>
        public int TargetPlayerRankIndex => m_protoData != null ? m_protoData.AvatarBorderRank : default;

        public RankTargetReward(int configId, RankInstance rankHost)
        {
            RankHost = rankHost;
            ConfigId = configId;
            foreach (var reward in Config.reward)
                RewardList.Add(new RewardView(reward));
        }

        public void UpdateInfo(RankingTargetRewardItem rankingTargetRewardItem)
        {
            m_protoData = rankingTargetRewardItem;
        }

        public async ETTask ClaimReward()
        {
            if (State == BonusStateEnum.BseWaitSignOn)
            {
                var response =
                    await MessageSendHelper.CsClaimrankingtargetreward(
                        new CS_ClaimRankingTargetReward { TargetRewardId = ConfigId });
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    State = BonusStateEnum.BseAlreadySignOn;
                    RankHost.UpdateRewardClaimedState();
                    GameDocument.Instance.HonorWallManager.OnClaimRewardSuccussfully?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode);
                }
            }
        }
    }
}
