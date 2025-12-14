using ETHotfix.Proto;
using Excel;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public class CrossArenaTaskManager : GameDocManagerBase, IRevertableManager
    {
        public Action action_UpdateUI;
        public Action<bool> action_TaskRedPoint;

        const int winid = 5506;
        bool isinit = false;
        public Dictionary<int, TargetMission> TaskDic { get; private set; }

        /// <summary>
        /// 连胜任务特殊显示
        /// </summary>
        public TargetMission WinTask
        {
            get
            {
                if (TaskDic.ContainsKey(winid))
                {
                    return TaskDic[winid];
                }
                return null;
            }
        }
        private List<int> WinTaskProgress = new List<int>();
        public List<int> winTaskProgress
        {
            get
            {
                List<int> _list = new List<int>(WinTaskProgress);
                WinTaskProgress.Clear();
                return _list;
            }
        }

        /// <summary>
        /// 任务列表，排除掉连胜任务（修改之后不用排除连胜任务，需要一起处理）
        /// </summary>
        public List<TargetMission> TaskList
        {
            get
            {
                List<TargetMission> list = new List<TargetMission>(TaskDic.Values);
                //if (WinTask != null)
                //{
                //    list.Remove(WinTask);
                //}
                //排序
                list.Sort((a, b) =>
                {
                    int statusA = 0;
                    switch (a.Status)
                    {
                        case MissionStatusEnum.MseUnFinished:
                            statusA = 2;
                            break;
                        case MissionStatusEnum.MseFinished:
                            statusA = 3;
                            break;
                        case MissionStatusEnum.MseFinishedAndClaim:
                            statusA = 1;
                            break;
                    }
                    int statusB = 0;
                    switch (b.Status)
                    {
                        case MissionStatusEnum.MseUnFinished:
                            statusB = 2;
                            break;
                        case MissionStatusEnum.MseFinished:
                            statusB = 3;
                            break;
                        case MissionStatusEnum.MseFinishedAndClaim:
                            statusB = 1;
                            break;
                    }
                    return statusB.CompareTo(statusA);
                });

                return list;
            }
        }

        public CrossArenaTaskManager()
        {
            TaskDic = new Dictionary<int, TargetMission>();
        }

        public async Task<bool> InitCrossArenaTask()
        {
            if (isinit)
            {
                UpdateRedPoint();
                return true;
            }
            InitClientData();
            var b = await Send_CS_CrossArenaTaskMission();
            if (b)
            {
                isinit = true;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 任务客户端初始化，服务器返有数据的再更新
        /// </summary>
        private void InitClientData()
        {
            TaskDic.Clear();
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaCfg>()["id"][1];
            foreach (var id in cfg.mission)
            {
                var taskcfg = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][id];
                if(taskcfg != null)
                {
                    var tm = new TargetMission();
                    tm.CfgId = id;
                    tm.Progress = 0;
                    tm.Status = MissionStatusEnum.MseUnFinished;
                    TaskDic[id] = tm;
                }
                else
                {
                    Debug.LogError("找不到Mission配置id：" + id);
                }
            }
        }

        public async Task<bool> Send_CS_CrossArenaTaskMission()
        {
            CS_CrossArenaTaskMission send = new CS_CrossArenaTaskMission();
            var request = await MessageSendHelper.CsCrossarenataskmission(send);
            if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                UpdateData(request.Mission);
                return true;
            }
            return false;
        }

        public async Task<bool> Send_CS_CrossArenaMissionReward(int index)
        {
            CS_CrossArenaMissionReward send = new CS_CrossArenaMissionReward();
            send.Index = index;
            var request = await MessageSendHelper.CsCrossarenamissionreward(send);
            if (request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }

        [MessageHandler(MessageId.SC_RefCrossArenaTaskMission)]
        private void OnSC_RefCrossArenaTaskMission(SC_RefCrossArenaTaskMission request)
        {
            //没有初始化就不用管，等玩家点击界面会重新获取
            if (isinit)
            {
                UpdateData(request.Mission);
            }
        }

        #region 数据处理
        private void UpdateData(RepeatedField<TargetMission> missions)
        {
            foreach (var item in missions)
            {
                if (!TaskDic.ContainsKey(item.CfgId))
                {
                    Debug.LogError("当前连胜任务重不存在这个id:" + item.CfgId);
                    continue;
                }
                if(item.CfgId == winid && item.Progress > TaskDic[item.CfgId].Progress)
                {
                    //判断连胜任务进度是否改变
                    for (int i = TaskDic[item.CfgId].Progress; i < item.Progress; i++)
                    {
                        WinTaskProgress.Add(i);
                    }
                }
                TaskDic[item.CfgId] = item;
            }
            UpdateRedPoint();
            action_UpdateUI?.Invoke();
        }
        #endregion

        public CrossArenaTaskAward GetAwardConfig(int missionid, int sceneid, int plan = 0)
        {
            List<CrossArenaTaskAward> list = GameDoc.ExcelLoader.GetExcelData<CrossArenaTaskAward>().ToList();
            CrossArenaTaskAward cfg = null;
            if (plan == 0)
            {
                cfg = list.Find(s => { return s.missionid == missionid && s.sceneid == sceneid; });
            }
            else
            {
                cfg = list.Find(s => { return s.missionid == missionid && s.sceneid == sceneid && s.plan == plan; });
            }
            return cfg;
        }

        public List<RewardView> GetAwards(int missionid, int sceneid, int plan = 0)
        {
            List<RewardView> rvlist = new List<RewardView>();
            CrossArenaTaskAward cfg = GetAwardConfig(missionid, sceneid, plan);
            if(cfg != null)
            {
                for (int i = 0; i < cfg.award.Count; i++)
                {
                    rvlist.Add(new RewardView(cfg.award[i]));
                }
            }
            return rvlist;
        }

        private void UpdateRedPoint()
        {
            bool canget = false;
            foreach (var item in TaskDic)
            {
                if(item.Value.Status == MissionStatusEnum.MseFinished)
                {
                    canget = true;
                    break;
                }
            }
            action_TaskRedPoint?.Invoke(canget);
        }

        public override void Reset()
        {
            isinit = false;
            TaskDic.Clear();
            WinTaskProgress.Clear();
        }

        public async void RevertManager()
        {
            if (isinit)
            {
                var b = await Send_CS_CrossArenaTaskMission();
                if (b)
                {
                    action_UpdateUI?.Invoke();
                }
            }
        }
    }
}
