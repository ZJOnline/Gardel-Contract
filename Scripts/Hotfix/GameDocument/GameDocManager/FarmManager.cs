using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class FarmManager : GameDocManagerBase, IUpdatableManager, IRevertableManager
    {
        /// <summary>
        /// 所有矿区数据字典
        /// </summary>
        public Dictionary<int, FarmMineOneInfo> MineDic { get; private set; }
        /// <summary>
        /// 所有矿区数据列表，使用是先缓存下来
        /// </summary>
        public List<FarmMineOneInfo> MineList { get; private set; }
        /// <summary>
        /// key:idx  value:UI中矿石位置索引
        /// </summary>
        public Dictionary<int, int> MineIdxPosDic { get; private set; }
        /// <summary>
        /// key:UI中矿石位置索引idx  value:idx
        /// </summary>
        public Dictionary<int, int> MinePosIdxDic { get; private set; }
        /// <summary>
        /// 我的农场信息
        /// </summary>
        public FarmMineMyInfo MyMineInfo { get; private set; }
        /// <summary>
        /// 可以被偷取的列表
        /// </summary>
        public List<int> Steals { get; private set; }
        /// <summary>
        /// 拍卖信息
        /// </summary>
        public FarmMineAuction Auction { get; private set; }
        /// <summary>
        /// 我的拍卖信息
        /// </summary>
        public FarmMineMyAuction MyAuction { get; private set; }
        /// <summary>
        /// 活动状态1竞拍2收获
        /// </summary>
        public int State { get; private set; }
        /// <summary>
        /// 我的矿区未领取的累计获得基础奖励
        /// </summary>
        public Reward MyGetReward { get; private set; }

        /// <summary>
        /// 农场一些常量配置
        /// </summary>
        public FarmMineConfig MineConfig { get; private set; }

        /// <summary>
        /// 矿hot标识处理，竞拍人数大于等于当前数量就显示
        /// </summary>
        public int HotPeopleNum
        {
            get
            {
                if (MineConfig != null)
                {
                    MineConfig = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineConfig>()["id"][1];
                }
                return MineConfig.hot;
            }
        }
        /// <summary>
        /// UI需要展示的可偷取最大数量
        /// </summary>
        public readonly int ShowStealMaxNum = 5;

        private bool IsInit = false;

        /// <summary>
        /// 上一次请求可偷取列表时间
        /// </summary>
        private float lastTime = 0;

        public FarmManager()
        {
            MineDic = new Dictionary<int, FarmMineOneInfo>();
            MineIdxPosDic = new Dictionary<int, int>();
            MinePosIdxDic = new Dictionary<int, int>();
            Steals = new List<int>();
        }

        #region Actions
        public Action action_StateChange;
        public Action<int> action_OneMine;
        public Action action_MyMine;
        public Action action_Auction;
        public Action action_Steals;
        public Action action_MyAuction;
        public Action<List<FarmUIStealInfo>> action_UISteal;
        /// <summary>
        /// 自己的矿收获成功
        /// </summary>
        public Action action_MineHarvest;
        #endregion

        /// <summary>
        /// 进入农场
        /// </summary>
        public async void EnterFarmMine()
        {
            await Send_CS_FarmMineMainPanel();
            await SceneSwitcher.BeginSwitchUIOnly<FarmView>(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
            async (setProgress) =>
            {
                setProgress(1f);
                await Awaiters.NextFrame;
            });
        }

        public async void QuitFarmMine()
        {
            IsInit = false;
        }

        #region 发送
        public async Task<bool> Send_CS_FarmMineMainPanel(bool refresh = false)
        {
            if (!refresh && IsInit)
            {
                return true;
            }
            CS_FarmMineMainPanel send = new CS_FarmMineMainPanel();
            var request = await MessageSendHelper.CsFarmminemainpanel(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                InitServerData(request);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 刷新单个矿地信息
        /// </summary>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineRefOneInfo(int idx)
        {
            CS_FarmMineRefOneInfo send = new CS_FarmMineRefOneInfo();
            send.Idx = idx;
            var request = await MessageSendHelper.CsFarmminerefoneinfo(send);
            if (request.Info != null)
            {
                Update_OneMine(request.Info);
                if (MyMineInfo.Idx != 0 && idx == MyMineInfo.Idx)
                {
                    //这个只处理自己的矿，别人的矿不知道产量
                    MyGetReward = request.Reward;
                }
                return true;
            }
            return false;
        }

        private void RequestFarmMineSteals()
        {
            Send_CS_FarmMineSteals().Coroutine();
        }

        /// <summary>
        /// 获取偷取列表
        /// </summary>
        /// <returns></returns>
        public async ETTask<bool> Send_CS_FarmMineSteals()
        {
            CS_FarmMineSteals send = new CS_FarmMineSteals();
            var request = await MessageSendHelper.CsFarmminesteals(send);
            if (request.Result?.RetCode_ == RetCodeEnum.RceSuccess)
            {
                Update_Steals(request.Steals);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 提高产量
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineUseItem(List<Consume> consume)
        {
            CS_FarmMineUseItem send = new CS_FarmMineUseItem();
            send.Consume = new Google.Protobuf.Collections.RepeatedField<Consume>();
            send.Consume.AddRange(consume);
            var request = await MessageSendHelper.CsFarmmineuseitem(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 收获  我的农场数据里处理更新
        /// </summary>
        /// <param name="idx"></param>
        /// <returns>获得的奖励，如果为空则是消息处理失败</returns>
        public async Task<List<Reward>> Send_CS_FarmMineHarvest(int idx)
        {
            CS_FarmMineHarvest send = new CS_FarmMineHarvest();
            send.Idx = idx;
            var request = await MessageSendHelper.CsFarmmineharvest(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action_MineHarvest?.Invoke();
                return request.Reward.ToList();
            }
            return null;
        }

        /// <summary>
        /// 出价
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineOfferPrice(int idx, Consume consume)
        {
            CS_FarmMineOfferPrice send = new CS_FarmMineOfferPrice();
            send.Idx = idx;
            send.Consume = consume;
            var request = await MessageSendHelper.CsFarmmineofferprice(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 加价
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineOfferPriceAdd(int idx)
        {
            CS_FarmMineOfferPriceAdd send = new CS_FarmMineOfferPriceAdd();
            send.Idx = idx;
            var request = await MessageSendHelper.CsFarmmineofferpriceadd(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 领取第几个奖励
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineInsAward(int insTime)
        {
            CS_FarmMineInsAward send = new CS_FarmMineInsAward();
            send.InsTime = insTime;
            var request = await MessageSendHelper.CsFarmmineinsaward(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action_MineHarvest?.Invoke();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 偷取
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineSteal(int idx)
        {
            CS_FarmMineSteal send = new CS_FarmMineSteal();
            send.Idx = idx;
            var request = await MessageSendHelper.CsFarmminesteal(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //已偷取成功之后这个矿就不能偷取了  手动处理
                Steals.Remove(idx);
                action_Steals?.Invoke();
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Result.RetCode_, request.Result.Params);
            }
            return false;
        }

        /// <summary>
        /// 标记优先
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public async Task<bool> Send_CS_FarmMineMark(int idx)
        {
            CS_FarmMineMark send = new CS_FarmMineMark();
            send.Idx = idx;
            var request = await MessageSendHelper.CsFarmminemark(send);
            if (request.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region 接收
        /// <summary>
        /// 状态改变
        /// </summary>
        [MessageHandler(MessageId.SC_FarmMineMyInfo)]
        public void OnSC_FarmMineMyInfo(SC_FarmMineMyInfo request)
        {
            if (!IsInit) return;
            Update_MyMine(request.MyMineInfo);
        }

        /// <summary>
        /// 状态改变
        /// </summary>
        [MessageHandler(MessageId.SC_FarmMineRefState)]
        public async void OnSC_FarmMineRefState(SC_FarmMineRefState request)
        {
            if (!IsInit) return;
            State = request.State;
            await Send_CS_FarmMineMainPanel(true);
            action_StateChange?.Invoke();
        }

        /// <summary>
        /// 刷新拍卖信息
        /// </summary>
        [MessageHandler(MessageId.SC_FarmMineAuction)]
        public void OnSC_FarmMineAuction(SC_FarmMineAuction request)
        {
            if (!IsInit) return;
            Update_Auction(request.Info);
        }

        /// <summary>
        /// 刷新我的拍卖信息
        /// </summary>
        [MessageHandler(MessageId.SC_FarmMineMyAuction)]
        public void OnSC_FarmMineMyAuction(SC_FarmMineMyAuction request)
        {
            if (!IsInit) return;
            Update_MyAuction(request.Info);
        }
        #endregion

        #region 数据处理
        private void InitServerData(SC_FarmMineMainPanel request)
        {
            if (MineConfig == null)
            {
                MineConfig = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineConfig>()["id"][1];
            }
            MineDic.Clear();
            foreach (var info in request.MineInfo.Infos)
            {
                MineDic.Add(info.Idx, info);
            }
            MineList = new List<FarmMineOneInfo>(MineDic.Values);
            MineIdxPosDic.Clear();
            MinePosIdxDic.Clear();
            for (int i = 0; i < MineList.Count; i++)
            {
                MineIdxPosDic.Add(MineList[i].Idx, i);
                MinePosIdxDic.Add(i, MineList[i].Idx);
            }
            MyMineInfo = request.MyMineInfo;
            Update_Steals(request.Steals);
            Auction = request.Auction;
            MyAuction = request.MyAuction;
            State = request.State;
            IsInit = true;
            lastTime = Time.time;
        }

        //刷新单个矿数据
        private void Update_OneMine(FarmMineOneInfo info)
        {
            if (MineDic.ContainsKey(info.Idx))
            {
                MineDic[info.Idx] = info;
                action_OneMine?.Invoke(info.Idx);
            }
            else
            {
                Debug.LogError("刷新单个矿数据出错，找不到对应idx:" + info.Idx);
            }
        }

        //刷新我的农场信息
        private void Update_MyMine(FarmMineMyInfo info)
        {
            MyMineInfo = info;
            action_MyMine?.Invoke();
        }

        //刷新拍卖信息(这里重新刷一次面板信息)
        private async void Update_Auction(FarmMineAuction info)
        {
            Auction = info;
            await Send_CS_FarmMineMainPanel(true);
            action_Auction?.Invoke();
        }

        //刷新可以被偷取的列表
        private void Update_Steals(Google.Protobuf.Collections.RepeatedField<int> steals)
        {
            Steals.Clear();
            foreach (var steal in steals)
            {
                Steals.Add(steal);
            }
            action_Steals?.Invoke();
        }

        //刷新我的拍卖信息
        private void Update_MyAuction(FarmMineMyAuction info)
        {
            MyAuction = info;
            action_MyAuction?.Invoke();
        }
        #endregion

        #region 客户端需要的数据接口
        /// <summary>
        /// 获取矿区自己的竞拍价格(还没获得)
        /// -1代表没有参与竞价
        /// </summary>
        public int MineSelfPrice(int idx)
        {
            int _in = MyAuction.Idx.IndexOf(idx);
            if (_in != -1)
            {
                return MyAuction.Price[_in];
            }
            else
            {
                return -1;
            }
        }

        public bool Hot(int num)
        {
            return num >= HotPeopleNum;
        }

        //获取背包中的宠物
        public PetInfo PetinfoInBag(int petid)
        {
            PetInfo pet = null;
            foreach (var item in GameDocument.Instance.PetViewManager.PetDataInfoDic)
            {
                if (item.Value.Id == petid)
                {
                    pet = item.Value;
                    break;
                }
            }
            return pet;
        }

        //默认宠物数据
        public PetInfo PetinfoDefault(int petid)
        {
            PetInfo pet = null;
            var petdata = GameDocument.Instance.PetMapManager.PetMaps[(int)PetType.All];
            for (int i = 0; i < petdata.Count; i++)
            {
                if (petdata[i].GetPetInfo().Id == petid)
                {
                    pet = petdata[i].GetPetInfo();
                    break;
                }
            }
            return pet;
        }

        //矿区奖励列表
        public List<FarmMineAwardInfo> FarmMineAwards(FarmMineOneInfo info)
        {
            List<FarmMineAwardInfo> list = new List<FarmMineAwardInfo>();
            list.Add(new FarmMineAwardInfo(info.BaseProduceId, true, MyMineInfo.Idx == info.Idx, info.AddPet));
            for (int i = 0; i < info.ExtProduceId.Count; i++)
            {
                list.Add(new FarmMineAwardInfo(info.ExtProduceId[i], false));
            }
            return list;
        }

        //我的矿当前的奖励列表
        public List<FarmMineAwardInfo> MyCurrentAwards()
        {
            List<FarmMineAwardInfo> list = new List<FarmMineAwardInfo>();
            //-------------当前服务器只给了固定产出数据-------------//
            if (MyGetReward != null)
            {
                list.Add(new FarmMineAwardInfo(MyGetReward, true, MyMineInfo.IsAddPet == 1 || ItemAddSpeed()));
            }
            FarmMineOneInfo info = MineDic[MyMineInfo.Idx];
            for (int i = 0; i < info.ExtProduceId.Count; i++)
            {
                list.Add(new FarmMineAwardInfo(info.ExtProduceId[i], false));
            }
            //-------------end-------------//
            //for (int i = 0; i < MyMineInfo.Reward.Count; i++)
            //{
            //    list.Add(new FarmMineAwardInfo(MyMineInfo.Reward[i], i == 0, MyMineInfo.IsAddPet == 1 || ItemAddSpeed()));
            //}
            return list;
        }

        /// <summary>
        /// 我的矿区是否正在道具加速中
        /// </summary>
        public bool ItemAddSpeed()
        {
            var starDate = CommonTools.TimestampToDateTime(MyMineInfo.AddspeedStartTime);
            var endDate = CommonTools.TimestampToDateTime(MyMineInfo.AddspeedEndTime);
            return starDate <= CommonTools.ServerTime && CommonTools.ServerTime <= endDate;
        }

        /// <summary>
        /// 获取我拥有的加速道具列表
        /// </summary>
        public List<FarmSpeedAddInfo> SpeedAddList()
        {
            List<FarmSpeedAddInfo> list = new List<FarmSpeedAddInfo>();
            if (MineConfig != null)
            {
                for (int i = 0; i < MineConfig.speedadd.Count; i++)
                {
                    List<int> _addlist = new List<int>(MineConfig.speedadd[i]);
                    if (_addlist.Count >= 3)
                    {
                        _addlist[2] = (int)ResUtil.GetCurResNumber(_addlist[0], _addlist[1]);
                    }
                    list.Add(new FarmSpeedAddInfo(_addlist));
                }
            }
            return list;
        }

        /// <summary>
        /// 获取额外时间节点奖励列表
        /// </summary>
        public List<FarmSpeedAddInfo> AwardTimeList()
        {
            List<FarmSpeedAddInfo> list = new List<FarmSpeedAddInfo>();
            if (MineConfig != null)
            {
                for (int i = 0; i < MineConfig.extawardtime.Count; i++)
                {
                    list.Add(new FarmSpeedAddInfo(MineConfig.extawardtime[i]));
                }
            }
            return list;
        }

        /// <summary>
        /// 该矿是否正在拍卖
        /// </summary>
        public bool IsAuction(int idx)
        {
            return Auction != null && Auction.Idxs.Contains(idx);
        }

        /// <summary>
        /// 该矿是否可以被偷取
        /// </summary>
        public bool CanSteal(int idx)
        {
            return idx != MyMineInfo.Idx && Steals.Contains(idx);
        }

        /// <summary>
        /// 获取当前阶段时间区间
        /// </summary>
        public string AuctionTimeInterval()
        {
            string str = $"({CommonTools.TimestampToDateTime(Auction.StateStartTime).ToString("HH:mm")} - " +
                $"{CommonTools.TimestampToDateTime(Auction.StateEndTime).ToString("HH:mm")})";
            return str;
        }

        /// <summary>
        /// 获取矿区名字
        /// </summary>
        public string MineName(FarmMineOneInfo info)
        {
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][info.BaseProduceId];
            return CommonTools.Farm_MineName(config.quality, config.minetype, info.Idx, true);
        }
        #endregion
        public override void Reset()
        {
            MineDic.Clear();
            MyMineInfo = null;
            Steals.Clear();
            Auction = null;
            MyAuction = null;
            IsInit = false;
        }

        public void OnUpdate()
        {
            if (IsInit && State == 2)
            {
                //目前每十分钟刷一次偷取列表
                if (Time.time - lastTime >= 600)
                {
                    RequestFarmMineSteals();
                    lastTime = Time.time;
                }
            }
        }

        public async void RevertManager()
        {
            await Send_CS_FarmMineMainPanel(true);
            action_StateChange?.Invoke();
        }
    }

    /// <summary>
    /// 矿区产出展示信息
    /// </summary>
    public class FarmMineAwardInfo
    {
        public RewardView Reward;
        /// <summary>
        /// 产量提高标识：自己的才能看，宠物或者道具其一有提高就展示
        /// </summary>
        public bool IsUp;
        /// <summary>
        /// 只要不是固定产出就显示概率
        /// </summary>
        public bool IsRatio;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id">对应FarmMineAward表ID</param>
        /// <param name="basal">是否是基础产出</param>
        public FarmMineAwardInfo(int id, bool basal, bool self = false, int petid = 0)
        {
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][id];
            Reward = new RewardView(config.reward);
            if (basal)
            {
                if (self)
                {
                    FarmMineAward _petCfg = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][petid];
                    bool havepet = GameDocument.Instance.FarmManager.PetinfoInBag(_petCfg.petid) != null;
                    bool useitem = GameDocument.Instance.FarmManager.ItemAddSpeed();
                    IsUp = havepet || useitem;
                }
                else
                {
                    IsUp = false;
                }
                IsRatio = false;
            }
            else
            {
                IsUp = false;
                IsRatio = true;
            }
        }

        public FarmMineAwardInfo(Reward reward, bool first, bool up)
        {
            Reward = new RewardView(reward);
            IsUp = up;
            IsRatio = !first;
        }
    }

    /// <summary>
    /// 农场加速道具信息
    /// </summary>
    public class FarmSpeedAddInfo
    {
        public RewardView Reward;
        public int Time;

        public FarmSpeedAddInfo(List<int> list)
        {
            List<int> rlist = new List<int>() { list[0], list[1], list[2] };
            Reward = new RewardView(rlist);
            Time = list[3];
        }
    }

    /// <summary>
    /// 界面上快速偷取图标数据
    /// </summary>
    public class FarmUIStealInfo
    {
        public int Idx;
        public Vector3 Pos;
        public FarmUIStealInfo(int idx, Vector3 pos)
        {
            Idx = idx;
            Pos = pos;
        }
    }
}