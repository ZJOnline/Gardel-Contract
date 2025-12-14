using ETModel.Proto;
using System;
using System.Collections.Generic;

namespace GameClass
{
    public class BattlePlayerInfo
    {
        /// <summary> 头像ID </summary>
        public int AvatorId;
        /// <summary> 头像框ID </summary>
        public int AvatorBorderId;
        /// <summary> 头像框排名数据 </summary>
        public int AvatarRankIndex;
        /// <summary> 等级 </summary>
        public int Level;
        /// <summary> 迷雾森林积分 </summary>
        public int Score;
        /// <summary> 玩家名称 </summary>
        public string PlayerName;
        /// <summary> 数据是否有效 </summary>
        public bool IsValid;
        /// <summary> 每日福袋获得数量累计(按福袋类型分组) </summary>
        public List<int> DailyBagTypeCount = new List<int>();
        /// <summary> 玩家ID </summary>
        public long PlayerId;
        /// <summary> 战斗力 </summary>
        public long BattleValue;
        /// <summary> 所在队伍ID </summary>
        public int TeamId;
        /// <summary> 新称号Id </summary>
        public int NewTitleId;

        public event Action OnDataChanged;

        public BattlePlayerInfo Parse(MistPlayerInfo playerInfo)
        {
            AvatorId = playerInfo.Avatar;
            AvatorBorderId = playerInfo.AvatarBorder;
            AvatarRankIndex = playerInfo.AvatarBorderRank;
            PlayerName = playerInfo.Name;
            Level = playerInfo.Level;
            long.TryParse(playerInfo.Id, out PlayerId);
            BattleValue = playerInfo.FightPower / PropertyUtil.REAL_ABILITY_RATE; ;
            IsValid = true;
            TeamId = playerInfo.TeamId;
            NewTitleId = playerInfo.NewTitleId;

            OnDataChanged?.Invoke();

            return this;
        }
    }
}