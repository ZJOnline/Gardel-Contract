using System.Collections.Generic;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public static class ContestArenaConst
    {
        public const int ONE_SCREEN_CONTEST_COUNT = 3;
        public const string POOL_TABLE_NAME = "TableObjPool";
        public const int ONE_SCREEN_MAX_PLAYER_COUNT = 16;
        public const float PLAYER_SIZE_X = 76;
        public const float PLAYER_SIZE_Y = 85;
        public const int TABLE_WINNING_VS_VFX = 6;//连胜特效
        public const int TABLE_ID_CONST = 10000;
        /// <summary>
        /// 玩家站位组
        /// </summary>
        public static readonly int[][] PLAYER_GROUP =
            {new[] {0, 1, 2, 3, 4, 5, 6, 7}, new[] {8, 9, 10, 11}, new[] {12, 13, 14, 15}};

        /// <summary>
        /// 是否需要机器人（2022.2.19屏蔽机器人XXX）
        /// </summary>
        public static bool IS_ROBOT_PLAYERS = false;
    }

    public class ContestArenaPlayerData
    {
        public CrossArenaPlyInfoBase info;
        public int ScreenId { set; get; }
        public int AtPos { set; get; }
        
        // public ContestArenaPlayerData(CrossArenaPlyInfoBase info, int screenId, int atPos)
        // {
        //     ScreenId = screenId;
        //     this.info = info;
        //     AtPos = atPos;
        // }
    }
    /// <summary>
    /// 一屏数据
    /// </summary>
    public class ContestArenaScreenData
    {
        public int ScreenId { set; get; }
        public List<CrossArenaOneInfo> Tables { private set; get; }
        /// <summary>
        /// 默认16个玩家，空字符串属于没有玩家
        /// </summary>
        public List<string> PlayerIds { get; }
        /// <summary>
        /// {playerid,playerdata}
        /// </summary>
        public Dictionary<string, ContestArenaPlayerData> PlayerInfos { private set; get; }
        public ContestArenaScreenData(int screenId)
        {
            ScreenId = screenId;
            PlayerIds = new List<string>();
            PlayerInfos = new Dictionary<string, ContestArenaPlayerData>();
            Tables = new List<CrossArenaOneInfo>();
            
            for (int i = 0; i < ContestArenaConst.ONE_SCREEN_MAX_PLAYER_COUNT; i++)
            {
                PlayerIds.Add(string.Empty);
            }
        }

        public void ClearTableInfos()
        {
            Tables.Clear();
        }
        public void AddTableInfo(CrossArenaOneInfo info)
        {
            // if (Tables.Count == 0)
            // {
            //     Tables.Add(info);
            //     return;
            // }
            
            for (int i = 0; i < Tables.Count; i++)
            {
                var tableInfo = Tables[i];
                if (tableInfo.TableId == info.TableId)
                {
                    Tables[i] = info;
                    return;
                }
            }
            
            Tables.Add(info);
        }

        public bool IsPlayerFull()
        {
            if (PlayerInfos.Count >= ContestArenaConst.ONE_SCREEN_MAX_PLAYER_COUNT)
            {
                return true;
            }

            return false;
        }
        
        // public bool TryAddPlayer(CrossArenaPlyInfoBase info)
        // {
        //     if (PlayerInfos != null && PlayerInfos.Count >= ContestArenaConst.ONE_SCREEN_MAX_PLAYER_COUNT)
        //     {
        //         return false;
        //     }
        //
        //     AddOrUpdatePlayerInfo(info);
        //     return true;
        // }
        
        /// <summary>
        /// 没有就添加
        /// </summary>
        /// <param name="info"></param>
        /// <param name="pos">添加指定pos位置</param>
        public void AddOrUpdatePlayerInfo(CrossArenaPlyInfoBase info, int pos=-1)
        {
            ContestArenaPlayerData playerData;
            if (PlayerInfos.TryGetValue(info.PlayerIdx,out playerData))
            {
                playerData.info = info;
                return;
            }
            
            playerData = new ContestArenaPlayerData();
            playerData.info = info;
            playerData.AtPos = pos == -1 ? PlayerInfos.Count : pos;
            playerData.ScreenId = ScreenId;
            PlayerInfos.Add(info.PlayerIdx,playerData);
            PlayerIds[playerData.AtPos] = info.PlayerIdx;
            
            EventManager.Dispatch(HotfixEventId.ContestArenaAddOrUpdatePlayer,playerData);
            
            // Debug.Log($"{ScreenId} => PlayerInfos.count add {PlayerInfos.Count} pos:{playerData.AtPos}");
        }

        public bool RemoveTable(int tableId)
        {
            if (Tables.Count == 0)
            {
                return false;
            }
            
            for (int i = 0; i < Tables.Count; i++)
            {
                var tableInfo = Tables[i];
                if (tableInfo.TableId == tableId)
                {
                    Tables.RemoveAt(i);
                    EventManager.Dispatch(HotfixEventId.ContestArenaRemoveTable,tableId);
                    return true;
                }
            }

            return false;
        }
        public bool RemovePlayerByPos(int pos)
        {
            if (pos >= PlayerIds.Count || pos == -1)
            {
                return false;
            }

            foreach (var data in PlayerInfos)
            {
                if (data.Value.AtPos == pos)
                {
                    EventManager.Dispatch(HotfixEventId.ContestArenaRemovePlayer,data.Key);
                    PlayerIds[pos] = string.Empty;
                    // Debug.Log($"{ScreenId} => PlayerInfos.count remove {PlayerInfos.Count - 1} pos:{pos}");
                    return PlayerInfos.Remove(data.Key);
                }
            }

            
            return false;
        }
        
        // public bool RemovePlayer(string playerId)
        // {
        //     if (PlayerInfos == null || string.IsNullOrEmpty(playerId))
        //     {
        //         return false;
        //     }
        //     
        //     return PlayerInfos.Remove(playerId);
        // }

        public bool RandomRemovePlayerByGroupIdx(int gIdx)
        {
            if (gIdx > ContestArenaConst.PLAYER_GROUP.Length)
            {
                return false;
            }

            for (int i = ContestArenaConst.PLAYER_GROUP[gIdx].Length - 1; i >= 0; i--)
            {
                var pos = ContestArenaConst.PLAYER_GROUP[gIdx][i];
                var playerId = PlayerIds[pos];
                if (!string.IsNullOrEmpty(playerId))
                {
                    RemovePlayerByPos(pos);
                    return true;
                }
            }

            return false;            
        }
        
        // public bool RemoveGroupPos(int pos)
        // {
        //     if (pos >= PlayerIdsByPos.Count)
        //     {
        //         return false;
        //     }
        //
        //     PlayerIdsByPos[pos] = string.Empty;
        //     return true;
        // }

        public List<int> GetGroupPosHasList(int gIdx)
        {
            if (gIdx > ContestArenaConst.PLAYER_GROUP.Length)
            {
                return null;
            }
            List<int> ret = new List<int>();
            for (int i = 0; i < ContestArenaConst.PLAYER_GROUP[gIdx].Length; i++)
            {
                var idx = ContestArenaConst.PLAYER_GROUP[gIdx][i];
                if (!string.IsNullOrEmpty(PlayerIds[idx]))
                {
                    ret.Add(idx);
                }
            }

            return ret.Count != 0 ? ret : null;            
        }
        
        public List<int> GetGroupPosEmptyList(int gIdx)
        {
            if (gIdx > ContestArenaConst.PLAYER_GROUP.Length)
            {
                return null;
            }
            List<int> ret = new List<int>();
            for (int i = 0; i < ContestArenaConst.PLAYER_GROUP[gIdx].Length; i++)
            {
                var idx = ContestArenaConst.PLAYER_GROUP[gIdx][i];
                if (string.IsNullOrEmpty(PlayerIds[idx]))
                {
                    ret.Add(idx);
                }
            }

            return ret.Count != 0 ? ret : null;
        }
        
        public int GetGroupPosEmpty(int gIdx)
        {
            if (gIdx > ContestArenaConst.PLAYER_GROUP.Length)
            {
                return -1;
            }
            
            for (int i = 0; i < ContestArenaConst.PLAYER_GROUP[gIdx].Length; i++)
            {
                var idx = ContestArenaConst.PLAYER_GROUP[gIdx][i];
                if (string.IsNullOrEmpty(PlayerIds[idx]))
                {
                    return idx;
                }
            }

            return -1;
        }
    }
    
    public class ContestArenaTenWinningData
    {
        public int EventId;
        public ContestArenaTenEnum CurStatus;
        private List<int> _scoreList;
        public List<int> ScoreReward
        {
            get
            {
                if (_scoreList != null)
                    return _scoreList;

                _scoreList = ContestArenaUtil.GetScoreItem(EventId);
                
                return _scoreList;
            }
        }
    }

    public class ContestArenaRobotChat
    {
        public int ScreenId { set; get; }
        public int Duration { set; get; }
        public int StrId { set; get; }
        public int PlayerPos { set; get; }
        public string PlayerId { set; get; }
    }

    public enum ContestArenaTenRewardType
    {
        None,
        Everyday,
        Everyweek,
    }
    
    public enum ContestArenaTenEnum
    {
        None,
        Unlock,
        Curr,
        Finish
    }

    public enum ContestArenaEventType
    {
        None,
        Adventure,
        PassThrough,
        TenWinning,
    }

    public enum ContestArenaExeType
    {
        None,
        /// <summary>
        /// 挑战
        /// </summary>
        Pve,
        /// <summary>
        /// 直接领奖
        /// </summary>
        Reward,
        /// <summary>
        /// 二选一
        /// </summary>
        EitherOr,
    }
    // public class ContestArenaData
    // {
    //     
    // }
}