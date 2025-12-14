using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 荣誉之路竞猜接口 </summary>
    public interface IGloryBettingInfo
    {
        /// <summary> 获取比赛双方玩家信息 </summary>
        /// <param name="matchNodeId">二叉树节点ID</param>
        List<NodePlayerInfo> GetPlayersOnMatchNode(int matchNodeId);
        /// <summary> 根据玩家ID获取玩家信息 </summary>
        NodePlayerInfo GetPlayerInfoByPlayerId(string playerId);
        /// <summary> 获取荣誉之路常量表 </summary>
        Excel.GloryRoadConfig GetConstConfig { get; }
        /// <summary> 获取指定比赛赛程 </summary>
        EnumGloryRoadSchedule GetMatchSchedule(int matchNodeId);
    }
}
