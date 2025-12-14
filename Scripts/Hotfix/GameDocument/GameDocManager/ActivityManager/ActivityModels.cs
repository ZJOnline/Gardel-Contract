using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ActivityExchange : IActivityItem
    {
        public Activity HostActivity { get; private set; }
        /// <summary> 兑换ID </summary>
        public int ExchangeId { get; private set; }
        /// <summary> 已兑换次数 </summary>
        public int ExchangeCount { get; set; }
        /// <summary> 总兑换次数(-1为无限制) </summary>
        public int ExchangeLimit { get; private set; }
        /// <summary> 兑换位</summary>
        public List<ExchangeSlot> ExchangeSlotList { get; private set; }
        /// <summary> 兑换奖励列表 </summary>
        public List<RewardView> ExchangeTarget { get; private set; }
        /// <summary> 兑换状态 </summary>
        public MissionStatusEnum State { get; private set; }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        public bool IsTimelimitExchange => m_endTimestamp != -1;
        /// <summary> 过期时间(服务器时区) </summary>
        public DateTime EndTime => CommonTools.TimestampToServerZoneDateTime(m_endTimestamp);
        /// <summary> 指示兑换任务是否满足兑换条件 </summary>
        public bool CanExchange => CanExchangeTime > 0;

        /// <summary> 指示兑换任务可兑换次数 </summary>
        public long CanExchangeTime
        {
            get
            {
                if (IsTimelimitExchange)
                {
                    if (EndTimeRemain <= TimeSpan.Zero) return 0;
                }
                if (ExchangeLimit >= 0 && ExchangeCount >= ExchangeLimit) return 0;

                long res = long.MaxValue; //找到满足兑换次数最少的一项
                foreach (var slot in ExchangeSlotList)
                {
                    if (!slot.IsSlotReady) return 0;

                    var temp = slot.Selection.ItemCount / slot.CurrentNeedCount;
                    res = res < temp ? res : temp;
                }

                var remainExchangeCount = ExchangeLimit - ExchangeCount;
                if (res > remainExchangeCount) res = remainExchangeCount;

                return res;
            }
        }
        /// <summary> 过期倒计时 </summary>
        public TimeSpan EndTimeRemain
        {
            get
            {
                TimeSpan res = TimeSpan.Zero;
                res = EndTime - CommonTools.ServerTimeByTimeZone;
                return res < TimeSpan.Zero ? TimeSpan.Zero : res;
            }
        }

        public int ItemIndex => ExchangeId;

        private long m_endTimestamp;

        /// <summary> 当兑换数据发生变化时触发 </summary>
        public event Action OnExchangeDataUpdated;

        public int SpeicalType { get; private set; }
        /// <summary> 获取指定Item在指定slot中的填充数量 </summary>
        /// <param name="slot"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public long GetSlotReadyCount(ExchangeSlot slot, bool showTotalRemain = false)
        {
            if (slot.Selection == null) return 0;

            var item = slot.Selection;
            long totalCount = slot.Selection.ItemCount;
            foreach (var slotItem in ExchangeSlotList)
            {
                if (slotItem == slot)
                {
                    if (totalCount >= slotItem.CurrentNeedCount)
                    {
                        if (showTotalRemain)
                            return totalCount;
                        else
                            return slotItem.CurrentNeedCount;
                    }
                    else
                    {
                        return (long)Mathf.Clamp(totalCount, 0, totalCount);
                    }
                }

                if (item == slotItem.Selection)
                {
                    totalCount -= slotItem.CurrentNeedCount;
                }
            }

            return 0;
        }

        public ActivityExchange(ClientSubExchange protoExchangeData, Activity hostActivity)
        {
            HostActivity = hostActivity;
            ExchangeId = protoExchangeData.Index;
            ExchangeCount = protoExchangeData.ExchangeLimitPlayerPro;
            ExchangeLimit = protoExchangeData.ExchangeLimit;
            ExchangeSlotList = new List<ExchangeSlot>();
            foreach (var slot in protoExchangeData.Slots)
                ExchangeSlotList.Add(new ExchangeSlot(slot.ApposeAddition.ToList(), this));
            ExchangeTarget = new List<RewardView>();
            foreach (var reward in protoExchangeData.ExchangeTarget)
                ExchangeTarget.Add(new RewardView(reward));

            State = protoExchangeData.Status;
            m_endTimestamp = protoExchangeData.EndTimestamp;
            SpeicalType = protoExchangeData.SpeicalType;
            //兑换红点在初始化的时候
            if (hostActivity.ActivityType == ActivityTypeEnum.AteExchange)
            {
                foreach (var item in ExchangeSlotList)
                {
                    item.AutoSelectIfOneMatch();
                }
            }
        }


        public void DoUpdate(int newExchangeCount, MissionStatusEnum newState)
        {
            ExchangeCount = newExchangeCount;
            State = newState;
            OnExchangeDataUpdated?.Invoke();
            if (HostActivity!=null)
            {
                EventManager.Dispatch(HotfixEventId.ActivityExchangeUpdate, HostActivity);
            }
         
        }

        /// <summary>
        /// 领取任务奖励
        /// </summary>
        /// <returns></returns>
        public async ETTask<RetCode> DoExchangeAsync(int exchangeTime)
        {
            var request = new CS_ClaimActivityReward
            {
                ActivityId = HostActivity.ID,
                Index = ExchangeId,
                BuyCount = exchangeTime
            };
            request.Condition = new Google.Protobuf.Collections.RepeatedField<ExSlotCondition>();
            foreach (var slot in ExchangeSlotList)
            {
                if (slot.Selection != null)
                {
                    var msgItem = new ExSlotCondition();
                    msgItem.AdditionIndex = slot.SelectionOfFilter.AdditionIndex;

                    if (slot.Selection is ExchangeItem_Item IItem)
                        msgItem.ItemId = IItem.ID;
                    else if (slot.Selection is ExchangeItem_PetFragment pfItem)
                        msgItem.PetFragmentId = pfItem.ID;
                    else if (slot.Selection is ExchangeItem_Pet ptItem)
                        msgItem.PetIdx = ptItem.PetIdx;
                    else if (slot.Selection is ExchangeItem_PetRune prItem)
                        msgItem.RuneIdx = prItem.PetRune.rune.Id;

                    request.Condition.Add(msgItem);
                }
            }
            var response = await MessageSendHelper.CsClaimactivityreward(request);


            return response.RetCode;
        }

        /// <summary>
        /// 兑换槽位
        /// </summary>
        public class ExchangeSlot
        {
            public ActivityExchange Host { get; }

            /// <summary> 可选兑换列表 </summary>
            public List<FilterSetting> ExchangeFilters { get; private set; }

            /// <summary> 指示当前兑换槽位是否满足兑换条件 </summary>
            public bool IsSlotReady
            {
                get
                {
                    if (Selection == null) return false;

                    long leftCount = Host.GetSlotReadyCount(this);
                    int rightCount = CurrentNeedCount;
                    if (leftCount >= rightCount)
                        return true;
                    else
                        return false;
                }
            }
            /// <summary> 指示当前兑换槽位所选择的兑换所需道具 </summary>
            public ExchangeItem Selection { get; private set; }
            /// <summary> 指示当前兑换槽位所选道具所属的过滤器对象 </summary>
            public FilterSetting SelectionOfFilter { get; private set; }
            /// <summary> 当前选择项目所需目标数量 </summary>
            public int CurrentNeedCount => SelectionOfFilter != null ? SelectionOfFilter.NeedCount : 0;

            public event Action OnSlotSelectionChanged;

            public ExchangeSlot(List<ApposeAddition> additions, ActivityExchange host)
            {
                Host = host;
                ExchangeFilters = new List<FilterSetting>();
                foreach (var addition in additions)
                {
                    ExchangeFilters.Add(new FilterSetting(addition));
                }
            }

            public bool HasAnySlotSelected(ExchangeItem target)
            {
                foreach (var slot in Host.ExchangeSlotList)
                {
                    if (slot.Selection == target)
                        return true;
                }

                return false;
            }

            /// <summary>
            /// 如果只有一个选项,则选中
            /// </summary>
            public bool AutoSelectIfOneMatch()
            {
                if (ExchangeFilters.Count == 1)
                {
                    var selections = ExchangeFilters[0].optionContentList;
                    if (selections.Count >= 1)
                    {
                        foreach (var temp in selections)
                        {
                            if (!HasAnySlotSelected(temp))
                            {
                                if (!selections.Contains(Selection))
                                {
                                    SetSelection(temp);
                                }
                                return true;
                            }
                        }

                    }
                }

                return false;
            }

            public void SetSelection(ExchangeItem sel)
            {
                var targetOpt = GetHostFilter(sel);
                if (targetOpt != null)
                {
                    Selection = sel;
                    SelectionOfFilter = targetOpt;

                    OnSlotSelectionChanged?.Invoke();
                }
            }

            /// <summary>
            /// 获取符合筛选条件的过滤器对象
            /// </summary>
            /// <param name="item"></param>
            /// <returns></returns>
            public FilterSetting GetHostFilter(ExchangeItem item)
            {
                if (item.IsVirtualItem) return item.VirtualFllterSettings;

                foreach (var opt in ExchangeFilters)
                {
                    if (opt.optionContentList.Contains(item))
                    {
                        return opt;
                    }
                }

                return null;
            }
        }

        public class FilterSetting
        {
            /// <summary> 可选内容实体 </summary>
            public List<ExchangeItem> optionContentList => GetOptions(Addition);
            /// <summary> 所需数量 </summary>
            public int NeedCount => Addition.Count;
            /// <summary> 选项产生条件Index </summary>
            public int AdditionIndex => Addition.Index;
            /// <summary> 条件实体 </summary>
            public ApposeAddition Addition { get; private set; }

            public FilterSetting(ApposeAddition addition)
            {
                Addition = addition;
            }

            List<ExchangeItem> GetOptions(ApposeAddition addition)
            {
                List<ExchangeItem> result = GameDocument.Instance.ExchangeManager.ExchangeableItemDict[addition.Type];
                //先筛选出类型
                result = result.Where(r => r.IsMatch(null)).ToList();

                foreach (var subAddition in addition.Addition)//内部条件以'与'逻辑筛选
                {
                    result = result.Where(r => r.IsMatch(subAddition)).ToList();
                }
                //给出一个虚假的匹配选项,以便作为兑换槽选项
                if (result.Count == 0)
                {
                    var fakeMatchOption = ExchangeItem.CreateFakeMatchItem(addition, this);
                    if (fakeMatchOption != null)
                        result.Add(fakeMatchOption);
                }

                return result;
            }

            public override string ToString()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"检索类别:{Addition.Type}");
                foreach (var subAddition in Addition.Addition)
                {
                    sb.AppendLine($"    检索数据:{subAddition.AdditionType},范围:[{subAddition.LowerLimit},{subAddition.UpLimit}]");
                }

                return sb.ToString();
            }
        }
    }

    public class ActivityMission : IActivityItem, IActivityMission
    {
        public Activity HostActivity { get; private set; }
        /// <summary> 任务ID </summary>
        public int MissionId { get; private set; }
        /// <summary> 任务ID </summary>
        public string MissionName { get; private set; }
        /// <summary> 任务类型 </summary>
        public int MissionType { get; private set; }
        /// <summary> 任务描述 </summary>
        public string MissionDescrib { get; private set; }
        /// <summary> 任务进度步数 </summary>
        public int Step { get; private set; }
        /// <summary> 任务进度总步数 </summary>
        public int MaxStep { get; private set; }
        /// <summary> 任务奖励列表 </summary>
        public List<RewardView> RewardList { get; private set; }

        private MissionStatusEnum m_state;
        /// <summary> 任务状态 </summary>
        public MissionStatusEnum State
        {
            get
            {
                if (m_state == MissionStatusEnum.MseUnFinished && IsTimelimitMission && EndTimeRemain.Ticks <= 0)
                {
                    return MissionStatusEnum.MseExpired;
                }
                else
                {
                    return m_state;
                }
            }
            set { m_state = value; }
        }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        public bool IsTimelimitMission => m_endTimestamp != -1;
        /// <summary> 任务过期时间 </summary>
        public DateTime EndTime => CommonTools.BaseTime.AddMilliseconds(m_endTimestamp);
        /// <summary> 任务过期倒计时 </summary>
        public TimeSpan EndTimeRemain
        {
            get
            {
                TimeSpan res = TimeSpan.Zero;
                res = EndTime - CommonTools.ServerTime;
                res = res < TimeSpan.Zero ? TimeSpan.Zero : res;
                if (IsTimelimitMission && res.Ticks <= 0)
                {
                    if (m_state == MissionStatusEnum.MseUnFinished)
                    {
                        m_state = MissionStatusEnum.MseExpired;
                        OnMissionDataUpdated?.Invoke();
                    }
                }

                return res;
            }
        }

        public int ItemIndex => MissionId;

        public bool IsStart => true;

        public bool NotShowPro { get; set; }

        private long m_endTimestamp;

        /// <summary> 当任务数据发生变化时触发 </summary>
        public event Action OnMissionDataUpdated;

        public ActivityMission(ClientSubMission protoMissionData, Activity hostActivity)
        {
            HostActivity = hostActivity;
            MissionId = protoMissionData.Index;
            MissionDescrib = protoMissionData.Desc;
            MissionType = (int)protoMissionData.TargetType;
            Step = protoMissionData.PlayerPro;
            MaxStep = protoMissionData.Target;
            RewardList = new List<RewardView>();
            foreach (var reward in protoMissionData.Reward)
            {
                RewardList.Add(new RewardView(reward));
            }
            State = protoMissionData.Status;
            m_endTimestamp = protoMissionData.EndTimestamp;
            NotShowPro = protoMissionData.NotShowPro;
        }
        public void DoUpdate(int newStep, MissionStatusEnum newState)
        {
            Step = newStep;
            State = newState;

            OnMissionDataUpdated?.Invoke();
        }
        public void DoUpdateTime(int newStep, MissionStatusEnum newState)
        {
            bool isChange = newState != State;
            Step = newStep;
            State = newState;

            if (isChange)
            {
                OnMissionDataUpdated?.Invoke();
            }
        }
        /// <summary>
        /// 领取任务奖励
        /// </summary>
        /// <returns></returns>
        public virtual async ETTask<RetCode> ClaimRewardAsync()
        {
            var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = HostActivity.ID, Index = MissionId });

            return response.RetCode;
        }


    }

    public class ActivityBuyItem : IActivityBuyItem, IActivityItem
    {
        public Activity HostActivity { get; private set; }
        public int Id { get; private set; }

        public int AlreadBuyTimes { get; private set; }

        public int LimitBuyCount { get; private set; }

        public int discount { get; private set; }

        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        public bool IsTimelimitMission => m_endTimestamp != -1;
        /// <summary> 任务过期时间 </summary>
        public DateTime EndTime => CommonTools.BaseTime.AddMilliseconds(m_endTimestamp);
        /// <summary> 任务过期倒计时 </summary>
        public TimeSpan EndTimeRemain
        {
            get
            {
                TimeSpan res = TimeSpan.Zero;
                res = EndTime - CommonTools.ServerTime;
                res = res < TimeSpan.Zero ? TimeSpan.Zero : res;
                if (IsTimelimitMission && res.Ticks <= 0)
                {
                    if (AlreadBuyTimes < 0)
                    {
                        OnDataUpdated?.Invoke();
                    }
                }

                return res;
            }
        }

        public int ItemIndex => Id;

        public bool IsStart => true;

        private long m_endTimestamp;

        public RewardView Price { get; private set; }

        public List<RewardView> RewardList { get; private set; }
        bool isExpired;
        public bool IsExpired
        {
            get
            {
                return IsTimelimitMission && EndTimeRemain.Ticks <= 0;
            }
        }

        public string Title { get; private set; }

        public int SpeicalType { get; private set; }

        public event Action OnDataUpdated;


        public void DoUpdate(int newPro, MissionStatusEnum newState)
        {
            AlreadBuyTimes = newPro;
            OnDataUpdated?.Invoke();
        }

        public ActivityBuyItem(ClientSubBuyItem protoMissionData, Activity hostActivity)
        {
            HostActivity = hostActivity;
            Id = protoMissionData.Index;
            RewardList = new List<RewardView>();
            foreach (var reward in protoMissionData.Rewards)
            {
                RewardList.Add(new RewardView(reward));
            }
            m_endTimestamp = protoMissionData.EndTimestamp;
            Price = new RewardView(protoMissionData.Price.RewardType, protoMissionData.Price.Id, protoMissionData.Price.Count);
            discount = protoMissionData.Discount;
            AlreadBuyTimes = protoMissionData.AlreadyBuyTimes;
            LimitBuyCount = protoMissionData.LimitBuy;
            Title = protoMissionData.Title;
            SpeicalType = protoMissionData.SpeicalType;
        }

        /// <summary>
        /// 购买
        /// </summary>
        /// <returns></returns>
        public virtual async ETTask<RetCode> ClaimBuyAsync(int buyCount = 1)
        {
            var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = HostActivity.ID, Index = Id, BuyCount = buyCount });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnDataUpdated?.Invoke();
            }
            return response.RetCode;
        }

    }

    public interface IActivityItem
    {
        int ItemIndex { get; }
        void DoUpdate(int newPro, MissionStatusEnum newState);
    }
    public interface IActivityMission
    {
        /// <summary> 任务ID </summary>
        int MissionId { get; }
        /// <summary> 任务名称 </summary>
        string MissionName { get; }
        /// <summary> 任务类型 </summary>
        int MissionType { get; }
        /// <summary> 任务描述 </summary>
        string MissionDescrib { get; }
        /// <summary> 任务进度步数 </summary>
        int Step { get; }
        /// <summary> 任务进度总步数 </summary>
        int MaxStep { get; }
        /// <summary> 任务奖励列表 </summary>
        List<RewardView> RewardList { get; }
        /// <summary> 任务状态 </summary>
        MissionStatusEnum State { get; }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        bool IsTimelimitMission { get; }
        /// <summary> 任务过期时间 </summary>
        DateTime EndTime { get; }
        /// <summary> 任务过期倒计时 </summary>
        TimeSpan EndTimeRemain { get; }

        /// <summary> 当任务数据发生变化时触发 </summary>
        event Action OnMissionDataUpdated;

        /// <summary>
        /// 任务是否已经开始
        /// </summary>
        bool IsStart { get; }
        bool NotShowPro { get; }
        void DoUpdate(int newStep, MissionStatusEnum newState);

    }
    /// <summary>
    /// 购买类活动模板
    /// </summary>
    public interface IActivityBuyItem
    {
        /// <summary> ID </summary>
        int Id { get; }
        /// <summary>
        /// 已经购买物品的次数
        /// </summary>
        int AlreadBuyTimes { get; }
        /// <summary>
        /// 限制购买次数
        /// </summary>
        int LimitBuyCount { get; }
        /// <summary>
        /// 折扣
        /// </summary>
        int discount { get; }
        /// <summary> 过期时间 </summary>
        DateTime EndTime { get; }
        /// <summary> 过期倒计时 </summary>
        TimeSpan EndTimeRemain { get; }
        /// <summary> 物品价格 </summary>
        RewardView Price { get; }
        /// <summary> 任务奖励列表 </summary>
        List<RewardView> RewardList { get; }
        /// <summary> 指示任务是否是一个有时限的任务 </summary>
        bool IsTimelimitMission { get; }

        /// <summary> 当数据发生变化时触发 </summary>
        event Action OnDataUpdated;
        /// <summary>
        /// 任务是否已经开始
        /// </summary>
        bool IsStart { get; }
        ETTask<RetCode> ClaimBuyAsync(int count = 1);
        /// <summary>
        /// 是否过期
        /// </summary>
        bool IsExpired { get; }
        string Title { get; }
        int SpeicalType { get; }
    }
}

