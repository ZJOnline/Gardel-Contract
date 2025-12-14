using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class OfferRewardManager : GameDocManagerBase
    {
        #region Actions
        public Action<ORRBossItem> action_ReleaseBossSelect;
        public Action<ORRRewardItem> action_ReleaseRewardSelect;
        /// <summary>
        /// true 表示自己发布的
        /// </summary>
        public Action<bool> action_UpdateTask;
        #endregion
        //四种悬赏令id
        //public readonly List<int> tokenlist = new List<int>() { 1312, 1314, 1316, 1320 };
        public bool isGetAll { get; private set; }
        public List<string> otherIds { get; private set; }
        public Dictionary<string, OfferRewardData> otherTaskDic { get; private set; }
        public List<OfferRewardData> otherTasks
        {
            get
            {
                isGetAll = otherTaskDic.Count >= otherIds.Count;
                return otherTaskDic.Values.ToList();
            }
        }
        public List<string> selfIds { get; private set; }
        public Dictionary<string, OfferRewardData> selfTaskDic { get; private set; }
        public List<OfferRewardData> selfTasks
        {
            get
            {
                isGetAll = selfTaskDic.Count >= selfTaskDic.Count;
                return selfTaskDic.Values.ToList();
            }
        }


        readonly int[] selectArray = new int[] { 0, 5, 4, 3, 2, 1 };
        public int SelectStarIn { private set; get; }

        public bool NeedCall = false;

        public int DayFight { get; private set; }

        public OfferRewardManager()
        {
            otherIds = new List<string>();
            otherTaskDic = new Dictionary<string, OfferRewardData>();
            selfIds = new List<string>();
            selfTaskDic = new Dictionary<string, OfferRewardData>();
            SelectStarIn = 0;
        }

        public async ETTask<bool> InitOfferReward()
        {
            bool b = await Send_CS_OfferRewardPanel(0, SelectStarIn);
            if (!b)
            {
                TipsView.ShowTipsView("获取数据失败1");
                return b;
            }
            b = await Send_CS_OfferRewardPanel(1);
            if (!b)
            {
                TipsView.ShowTipsView("获取数据失败2");
                return b;
            }
            NeedCall = true;
            return true;
        }

        /// <summary>
        /// 悬赏界面星级筛选切换
        /// </summary>
        /// <returns></returns>
        public async ETTask ChangeStar(int star)
        {
            if(SelectStarIn != star)
            {
                var b = await Send_CS_OfferRewardPanel(0, star);
                if (b)
                {
                    SelectStarIn = star;
                    action_UpdateTask?.Invoke(false);
                }
            }
        }

        #region 发送
        /// <summary>
        /// 页数1开始   self:0别人发布的,1我发布的
        /// </summary>
        public async ETTask<bool> Send_CS_OfferRewardPanel(int self, int starIn = 0)
        {
            CS_OfferRewardPanel send = new CS_OfferRewardPanel();
            send.Self = self;
            send.Star = selectArray[starIn];
            var request = await MessageSendHelper.CsOfferrewardpanel(send);
            if (request != null)
            {
                InitData(request);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 刷新部分数据 id:当前数据的最后一个id  self:0别人发布的,1我发布的
        /// </summary>
        /// <param name="id"></param>
        /// <param name="self"></param>
        /// <returns></returns>
        public async ETTask<bool> Send_CS_OfferRewardRefresh(string id, int self)
        {
            CS_OfferRewardRefresh send = new CS_OfferRewardRefresh();
            send.Id = id;
            send.Self = self;
            send.Star = selectArray[SelectStarIn];
            var request = await MessageSendHelper.CsOfferrewardrefresh(send);
            if (request != null)
            {
                RefreshListData(request);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 发布悬赏
        /// </summary>
        public async ETTask<bool> Send_CS_OfferRewardRelease(int grade, int bossIn, List<Reward> reward)
        {
            CS_OfferRewardRelease send = new CS_OfferRewardRelease();
            send.Grade = grade;
            send.BossIn = bossIn;
            send.Reward = new Google.Protobuf.Collections.RepeatedField<Reward>();
            send.Reward.AddRange(reward);
            var request = await MessageSendHelper.CsOfferrewardrelease(send);
            if (request == null || request.Retcode == null)
            {
                Debug.LogError("返回的数据是null");
                return false;
            }
            else if (request.Retcode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Retcode.RetCode_, request.Retcode.Params);
                return false;
            }
        }

        /// <summary>
        /// 领奖
        /// </summary>
        public async ETTask<bool> Send_CS_OfferRewardGet(string id)
        {
            CS_OfferRewardGet send = new CS_OfferRewardGet();
            send.Id = id;
            var request = await MessageSendHelper.CsOfferrewardget(send);
            if (request == null || request.Retcode == null)
            {
                Debug.LogError("返回的数据是null");
                return false;
            }
            else if (request?.Retcode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                DeleteSelfTask(id);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Retcode.RetCode_, request.Retcode.Params);
                return false;
            }

        }

        public async ETTask<OfferRewardPrePare> Send_CS_OfferRewardPrepare(int grade)
        {
            CS_OfferRewardPrepare send = new CS_OfferRewardPrepare();
            send.Grade = grade;
            var request = await MessageSendHelper.CsOfferrewardprepare(send);
            if(request.Prepare != null)
            {
                return request.Prepare;
            }
            return null;
        }
        #endregion

        #region 接收
        [MessageHandler(MessageId.SC_OfferRewardOne)]
        public void OnSC_OfferRewardOne(SC_OfferRewardOne request)
        {
            UpdateOneData(request.Task);
            if (NeedCall)
            {
                MessageSendHelper.Send(new CS_OfferRewardOneCall());
            }
        }

        [MessageHandler(MessageId.SC_OfferRewardFight)]
        public void OnSC_OfferRewardFight(SC_OfferRewardFight request)
        {
            DayFight = request.DayFight;
        }
        #endregion

        #region 数据处理
        private void InitData(SC_OfferRewardPanel request)
        {
            DayFight = request.DayFight;
            if (request.Self == 1)
            {
                selfIds.Clear();
                selfIds.AddRange(request.Ids.ToList());
                selfTaskDic.Clear();
                foreach (var item in request.ShowTask)
                {
                    selfTaskDic[item.Id] = item;
                }
            }
            else
            {
                otherIds.Clear();
                otherIds.AddRange(request.Ids.ToList());
                otherTaskDic.Clear();
                foreach (var item in request.ShowTask)
                {
                    //检测是否过期，过期了排除掉
                    if(item.EndTime <= CommonTools.CurrentTimestamp)
                    {
                        otherIds.Remove(item.Id);
                    }
                    else
                    {
                        otherTaskDic[item.Id] = item;
                    }
                }
            }
        }

        private void RefreshListData(SC_OfferRewardRefresh request)
        {
            if (request.Self == 1)
            {
                foreach (var item in request.ShowTask)
                {
                    selfTaskDic[item.Id] = item;
                }
            }
            else
            {
                foreach (var item in request.ShowTask)
                {
                    //检测是否过期，过期了排除掉
                    if (item.EndTime <= CommonTools.CurrentTimestamp)
                    {
                        otherIds.Remove(item.Id);
                    }
                    else
                    {
                        otherTaskDic[item.Id] = item;
                    }
                }
            }
        }

        private void UpdateOneData(OfferRewardData data)
        {
            if(data.SendPlayerId == GameDocument.Instance.PlayerManager.PlayerId)
            {
                //自己发布的
                if (!selfIds.Contains(data.Id))
                {
                    selfIds.Add(data.Id);
                }
                //自己的数据不删除，领取之后删
                //没超过一页直接往后加，超过一页手动刷，怕数据断层之后顺序不对
                if (selfTaskDic.ContainsKey(data.Id) || selfTaskDic.Count < GameDocument.Instance.GameConfig.offerreward_eachpage)
                {   
                    //已经刷新到这条数据之后才处理，不然等滑动刷新
                    selfTaskDic[data.Id] = data;
                }
                action_UpdateTask?.Invoke(true);
            }
            else
            {
                //更新的数据和当前选择星级不同不用处理
                if (SelectStarIn != 0 && data.Star != SelectStarIn)
                {
                    return;
                }
                if (!otherIds.Contains(data.Id))
                {
                    otherIds.Add(data.Id);
                }
                if (otherTaskDic.ContainsKey(data.Id) || otherTaskDic.Count < GameDocument.Instance.GameConfig.offerreward_eachpage)
                {
                    if (data.Endtype != 0)
                    {
                        //移除
                        otherIds.Remove(data.Id);
                        otherTaskDic.Remove(data.Id);
                    }
                    else
                    {
                        //更新数据
                        otherTaskDic[data.Id] = data;
                    }
                    action_UpdateTask?.Invoke(false);
                }
                else
                {
                    //这里还没有刷到这条数据，不用处理
                }
            }
        }

        //领取之后删除自己发布的对应数据
        private async void DeleteSelfTask(string id)
        {
            if (selfIds.Contains(id))
            {
                selfIds.Remove(id);
            }
            if (selfTaskDic.ContainsKey(id))
            {
                selfTaskDic.Remove(id);
            }
            //如果当已获取的任务数量少于一页，自动判断是否获取下一页的数据
            var list = selfTasks;
            if (list.Count < GameDocument.Instance.GameConfig.offerreward_eachpage && selfIds.Count > list.Count)
            {
                _= await Send_CS_OfferRewardRefresh(list[list.Count - 1].Id, 1);
            }
            action_UpdateTask?.Invoke(true);
        }
        #endregion

        public List<RewardView> GetReleaseConsume()
        {
            List<RewardView> list = new List<RewardView>();
            List<OfferReward> configlist = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>().ToList();
            foreach (var item in configlist)
            {
                RewardView rv = new RewardView(item.consume);
                rv.Num = GameDocument.Instance.BagManager.GetItemNumber(rv.Id);
                list.Add(rv);
            }
            list.Reverse();
            return list;
        }

        /// <summary>
        /// 获取接受悬赏任务消耗
        /// </summary>
        //public RewardView GetAcceptConsume()
        //{
        //    RewardView rv = null;
        //    List<OfferReward> configlist = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>().ToList();
        //    foreach (var item in configlist)
        //    {
        //        rv = new RewardView(item.acceptconsume);
        //        rv.Num = GameDocument.Instance.BagManager.GetItemNumber(rv.Id);
        //        break;
        //    }
        //    return rv;
        //}

        public void OtherTaskTimeOut(string id)
        {
            if (otherTaskDic.ContainsKey(id))
            {
                otherTaskDic.Remove(id);
                otherIds.Remove(id);
                action_UpdateTask?.Invoke(false);
            }
        }

        public override void Reset()
        {
            SelectStarIn = 0;
        }
    }

    //public class OfferRewardBossInfo
    //{
    //    public int Index;
    //    public int FightMakeId;
    //    public FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData PetData;
    //    public Excel.FightMake Config { get; private set; }
    //    public OfferRewardBossInfo(int index, int fightmakeid, FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData petData)
    //    {
    //        Index = index;
    //        FightMakeId = fightmakeid;
    //        PetData = petData;
    //        Config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.FightMake>()["id"][FightMakeId];
    //    }
    //}
}
