using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    public class MineTeam
    {
        /// <summary> 矿区队伍索引(0,1,2) </summary>
        public readonly int TeamIdx;
        /// <summary> 矿区队伍信息 </summary>
        public TeamInfo TeamInfo => GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[TeamIdx];
        /// <summary> 矿区队伍名称 </summary>
        public string TeamName => TeamInfo.GetTeamName();

        public bool HasRewardToClaim => OutputReward != null && OutputReward.Count > 0;

        public Mine StandMine => GameDocument.Instance.MinecraftManager.GetMineById(MineId);
        /// <summary> 矿区队伍状态 </summary>
        public TeamState State
        {
            get
            {
                if (HasRewardToClaim)
                    return TeamState.Harvest;
                else if (StandMine != null)
                {
                    if (StandMine.State == EnumMineState.EmsProducting)
                        return TeamState.Minning;
                    else if (StandMine.State == EnumMineState.EmsChallenging)
                        return TeamState.SelectFight;
                    else if (StandMine.State == EnumMineState.EmsUnderAttack)
                        return TeamState.UnderAttack;
                    else //状态已经出现了问题
                        return TeamState.Minning;
                }
                else if (GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[TeamIdx].PetMap.Count > 0)
                {
                    return TeamState.Idle;
                }

                return TeamState.NoneConfig;
            }
        }
        /// <summary> 矿区队伍枚举(服务器队伍阵容枚举) </summary>
        public TeamNumEnum TeamNum => TeamInfo.TeamNum;
        /// <summary> 矿区队伍正在占领中的矿区ID </summary>
        public int MineId = -1;
        /// <summary> 矿区队伍待领取奖励 </summary>
        public IList<Reward> OutputReward;
        /// <summary> 队伍待领取奖励图标资源 </summary>
        public string RewardMineIcon;
        public string RewardMineQualityBordIcon;

        public enum TeamState
        {
            Idle, Minning, Harvest, UnderAttack, SelectFight, NoneConfig
        }

        public MineTeam(int teamIdx)
        {
            TeamIdx = teamIdx;
        }

        public void Reset()
        {
            MineId = -1;
            OutputReward = default;
            RewardMineIcon = default;
            RewardMineQualityBordIcon = default;
        }
    }
}
