using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using UnityEngine;
using Random = UnityEngine.Random;
using Timer = GPCommon.Timer;

namespace ETHotfix.GameManager
{
    public class ContestArenaPlayerHandle
    {
        enum ActType
        {
            Enter,
            Leave
        }
        
        private class RobotParam
        {
            public int LeaveNum { set; get; }
            public int LeaveToEnterTime { set; get; }
            public int EnterNum { set; get; }
            public int EnterToLeaveTime { set; get; }
            
            public static RobotParam RandomParam(int gIdx)
            {
                gIdx += 1;
                
                var cfg = LogicConfigManager.Instance.CrossArenaClientRobot_id[gIdx];
                RobotParam para = new RobotParam();
                para.LeaveNum = ContestArenaUtil.WeightRandom(cfg.leave_num);
                para.LeaveToEnterTime = ContestArenaUtil.WeightRandom(cfg.leave_num);
                para.EnterNum = ContestArenaUtil.WeightRandom(cfg.enter_num);
                para.EnterToLeaveTime = ContestArenaUtil.WeightRandom(cfg.enter_to_leave_time);                
                return para;
            }
        }
        
        private class RobotChatParam
        {
            public int RandomStrId { set; get; }
            public int Interval { set; get; }
            public int Duration { set; get; }

            public static RobotChatParam RandomParam(int gIdx)
            {
                gIdx += 1;
            
                var cfg = LogicConfigManager.Instance.CrossArenaClientRobot_id[gIdx];
                RobotChatParam para = new RobotChatParam();
                para.RandomStrId = ContestArenaUtil.WeightRandom(cfg.chat_random_id);
                para.Interval = ContestArenaUtil.WeightRandom(cfg.chat_interval);
                para.Duration = ContestArenaUtil.WeightRandom(cfg.chat_duration);
                return para;
            }
        }
        
        private class PlayerAct
        {
            public ActType Type { set; get; }
            public float EndTime { set; get; }
            public bool IsActive { set; get; }
            // public int AtPos { set; get; }

            public List<int> PosList { set; get; }
            public RobotParam Robot { set; get; }
        }
        
        private class PlayerChatAct
        {
            public float EndTime { set; get; }
            public bool IsActive { set; get; }
            public RobotChatParam Robot { set; get; }
        }
        
        private class ScreenAct
        {
            public List<PlayerAct> NextGroupActs = new List<PlayerAct>();
            public List<PlayerChatAct> NextChatGroupActs = new List<PlayerChatAct>();
            public bool IsActive { set; get; }
            public int ScreenId { set; get; }

            private ContestArenaPlayerHandle handle { set; get; }
            private ContestArenaManager mgr { set; get; }
            public ScreenAct(int screenId)
            {
                IsActive = true;
                ScreenId = screenId;
                mgr = GameDocument.Instance.ContestArenaManager;
                handle = mgr.PlayerHandle;
                
                for (int i = 0; i < ContestArenaConst.PLAYER_GROUP.Length; i++)
                {
                    NextGroupActs.Add(NextAct(i));
                    NextChatGroupActs.Add(NextChatAct(i));
                }
            }
            
            // private PlayerAct RandomPlayerAct(int pos, int groupIndex)
            // {
            //     return Random.Range(0, 2) == 0 ? LeavePlayer(pos, groupIndex) : EnterPlayer(pos, groupIndex);
            // }
            
            private List<int> RandomPosList(List<int> posList, int num)
            {
                if (posList == null || posList.Count == 0)
                {
                    return null;
                }
                List<int> list = new List<int>();

                for (int i = 0; i < num && i < posList.Count; i++)
                {
                    var rIdx = Random.Range(0, posList.Count);
                    list.Add(posList[rIdx]);
                    posList.RemoveAt(rIdx);
                }
                
                return list.Count != 0 ? list : null;
            }
            
            private PlayerAct LeavePlayer(List<int> hasPosList, int groupIdx)
            {
                var robot = RobotParam.RandomParam(groupIdx);
                var act = new PlayerAct()
                {
                    Type = ActType.Leave,
                    IsActive = true,
                    PosList = RandomPosList(hasPosList,robot.LeaveNum),
                    Robot = robot,
                };

                act.EndTime = Time.time + act.Robot.EnterToLeaveTime;
                return act;
            }
            
            private PlayerAct EnterPlayer(List<int> emptyPosList,int groupIdx)
            {
                var robot = RobotParam.RandomParam(groupIdx);
                var act = new PlayerAct()
                {
                    Type = ActType.Enter,
                    IsActive = true,
                    PosList = RandomPosList(emptyPosList,robot.EnterNum),
                    Robot = robot
                };

                act.EndTime = Time.time + act.Robot.LeaveToEnterTime;
                return act;
            }
            
            private PlayerChatAct NextChatAct(int groupIdx)
            {
                var screenData = mgr.GetScreenDataById(ScreenId);
                PlayerChatAct chatAct = new PlayerChatAct();
                chatAct.IsActive = true;
                chatAct.Robot = RobotChatParam.RandomParam(groupIdx);
                chatAct.EndTime = Time.time + chatAct.Robot.Interval;
                return chatAct;
            }
            
            private PlayerAct NextAct(int groupIdx)
            {
                var screenData = mgr.GetScreenDataById(ScreenId);
                
                if (NextGroupActs.Count < 3)
                {
                    var posList = screenData.GetGroupPosEmptyList(groupIdx);
                    if (posList == null)
                    {
                        return LeavePlayer(posList, groupIdx);
                    }
                    posList = screenData.GetGroupPosEmptyList(groupIdx);
                    return EnterPlayer(posList, groupIdx);
                }

                if (NextGroupActs[groupIdx].Type == ActType.Enter)
                {
                    var posList = screenData.GetGroupPosHasList(groupIdx);
                    return LeavePlayer(posList, groupIdx);
                }
                
                if (NextGroupActs[groupIdx].Type == ActType.Leave)
                {
                    var posList = screenData.GetGroupPosEmptyList(groupIdx);
                    return EnterPlayer(posList, groupIdx);
                }

                return null;
            }

            private bool RandomRemovePlayerByGroupIdx(ContestArenaScreenData screenData, int gIdx)
            {
                var listPos =
                    screenData.PlayerInfos.Values
                        .Where(data => ContestArenaConst.PLAYER_GROUP[gIdx].Contains(data.AtPos)).ToList();
                
                // for (int i = ContestArenaConst.PLAYER_GROUP[gIdx].Length - 1; i >= 0; i--)
                // {
                //     var pos = ContestArenaConst.PLAYER_GROUP[gIdx][i];
                //     var playerId = screenData.PlayerIds[pos];
                //     if (!string.IsNullOrEmpty(playerId))
                //     {
                //         listPos.Add(pos);
                //         // RemovePlayerByPos(pos);
                //     }
                // }

                if (listPos.Count == 0)
                {
                    return false;
                }

                int idx = Random.Range(0, listPos.Count);
                var playerData = listPos[idx];
                
                mgr.PlayerHandle.AddFreePlayer(playerData.info);
                return screenData.RemovePlayerByPos(playerData.AtPos);
            }
            
            private void OnPlayerAct(PlayerAct act,int groupIdx)
            {
                var screenData = mgr.GetScreenDataById(ScreenId);
                if (screenData == null || act.PosList == null)
                {
                    return;
                }

                if (act.Type == ActType.Enter)
                {
                    if (!screenData.IsPlayerFull())
                    {
                        for (int i = 0; i < act.PosList.Count; i++)
                        {
                            var player = handle.RandomPlayer();
                            if (player == null)
                            {
                                break;
                            }
                            screenData.AddOrUpdatePlayerInfo(player, act.PosList[i]);
                        }
                    }
                }else if (act.Type == ActType.Leave)
                {
                    for (int i = 0; i < act.PosList.Count; i++)
                    {
                        RandomRemovePlayerByGroupIdx(screenData, groupIdx);
                    }
                }
            }

            private void OnPlayerChatAct(PlayerChatAct act,int groupIdx)
            {
                var screenData = mgr.GetScreenDataById(ScreenId);
                if (screenData == null)
                {
                    return;
                }
                var posList = screenData.GetGroupPosHasList(groupIdx);
                if (posList == null)
                {
                    return;
                }

                ContestArenaRobotChat robotChat = new ContestArenaRobotChat()
                {
                    ScreenId = ScreenId,
                    Duration = act.Robot.Duration,
                    PlayerPos = posList[0],
                    PlayerId = screenData.PlayerIds[posList[0]],
                    StrId = LogicConfigManager.Instance.StringResRandom_groupid[act.Robot.RandomStrId].randomstring.RandomItem(),
                };
                
                EventManager.Dispatch(HotfixEventId.ContestArenaPlayerChat,robotChat);
            }
            
            public void Execute()
            {
                for (int i = 0; i < NextGroupActs.Count; i++)
                {
                    var act = NextGroupActs[i];
                    if (act.IsActive && act.EndTime - Time.time < 0)
                    {
                        OnPlayerAct(NextGroupActs[i],i);
                        NextGroupActs[i] = NextAct(i);
                    }
                }
                
                for (int i = 0; i < NextChatGroupActs.Count; i++)
                {
                    var act = NextChatGroupActs[i];
                    if (act.IsActive && act.EndTime - Time.time < 0)
                    {
                        OnPlayerChatAct(NextChatGroupActs[i],i);
                        NextChatGroupActs[i] = NextChatAct(i);
                    }
                }                
            }
        }
        
        private ContestArenaManager mgr;
        
        private List<CrossArenaPlyInfoBase> freePlayerDatas = new List<CrossArenaPlyInfoBase>();
        /// <summary>
        /// {playerid,index废弃}
        /// </summary>
        private Dictionary<string, int> freePlayerIndexDict = new Dictionary<string, int>();

        private Timer tickTimer;
        private bool isInit;

        private List<ScreenAct> screenActs = new List<ScreenAct>();
        public ContestArenaPlayerHandle(ContestArenaManager mgr)
        {
            this.mgr = mgr;
        }
        
        public void Start()
        {
            if (!ContestArenaConst.IS_ROBOT_PLAYERS)
            {
                return;
            }
            mgr.OnCrossArenaTableInfo += OnCrossArenaTableInfo;
            
            tickTimer?.TryKill();
            tickTimer = Timer.EndlessRepeat(1,OnTick);
        }
        
        public void Stop()
        {
            if (!ContestArenaConst.IS_ROBOT_PLAYERS)
            {
                return;
            }            
            mgr.OnCrossArenaTableInfo -= OnCrossArenaTableInfo;
            
            freePlayerDatas.Clear();
            freePlayerIndexDict.Clear();            
            screenActs.Clear();
            tickTimer?.TryKill();
            tickTimer = null;            
        }
        
        
        public CrossArenaPlyInfoBase RandomPlayer()
        {
            if (freePlayerDatas.Count == 0)
            {
                return null;
            }

            var randomIdx = Random.Range(0, freePlayerDatas.Count);
            var playerData = freePlayerDatas[randomIdx];
            if (freePlayerIndexDict.TryGetValue(playerData.PlayerIdx,out int idx))
            {
                freePlayerIndexDict.Remove(playerData.PlayerIdx);
                freePlayerDatas.RemoveAt(randomIdx);
            }
            return playerData;
        }

        private void OnTick()
        {
            // Debug.Log("freePlayerData.Count=" + freePlayerDatas.Count);

            for (int i = 0; i < screenActs.Count; i++)
                if (screenActs[i].IsActive)
                    screenActs[i].Execute();
        }

        public void AddFreePlayer(CrossArenaPlyInfoBase playerData)
        {
            if (freePlayerIndexDict.TryGetValue(playerData.PlayerIdx,out int idx))
            {
                for (int i = 0; i < freePlayerDatas.Count; i++)
                {
                    var data = freePlayerDatas[i];
                    if (data.PlayerIdx == playerData.PlayerIdx)
                    {
                        freePlayerDatas[i] = playerData;
                        break;
                    }
                }
                return;
            }
            freePlayerIndexDict.Add(playerData.PlayerIdx, freePlayerDatas.Count);
            freePlayerDatas.Add(playerData);
        }

        private void UpdateScreenList()
        {
            if (screenActs.Count == mgr.ScreenDataList.Count)
            {
                return;
            }
            screenActs.Clear();
            
            for (int i = 0; i < mgr.ScreenDataList.Count; i++)
            {
                var screenData = mgr.ScreenDataList[i];
                screenActs.Add(new ScreenAct(screenData.ScreenId));
            }
        }
        private void OnCrossArenaTableInfo(IList<CrossArenaOneInfo> tables)
        {
            UpdateScreenList();
        }
        
        public void Reset()
        {
            Stop();
        }
    }
}