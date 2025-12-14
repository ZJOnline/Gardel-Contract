using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ETHotfix.UIControllerBase;

namespace ETHotfix.GameManager
{
    interface IActivityWithItem
    {
        List<IActivityMission> MissionList { get; }
        /// <summary> 兑换列表 </summary>
        List<ActivityExchange> ExchangeList { get; }
        /// <summary>
        /// 购买列表
        /// </summary>
        List<ActivityBuyItem> BuyItemList { get; }
    }
    /// <summary> 通常活动包含：任务，兑换，购买的活动 </summary>
    public abstract class NormalActivity : Activity, IActivityWithItem
    {
        /// <summary>
        /// 活动任务，兑换，购买道具字典
        /// </summary>
        protected Dictionary<int, IActivityItem> activityItemDict = new Dictionary<int, IActivityItem>();
        public List<IActivityMission> MissionList { get; private set; } = new List<IActivityMission>();
        /// <summary> 兑换列表 </summary>
        public List<ActivityExchange> ExchangeList { get; private set; } = new List<ActivityExchange>();
        /// <summary> 购买列表 </summary>
        public List<ActivityBuyItem> BuyItemList { get; private set; } = new List<ActivityBuyItem>();

        public NormalActivity(ClientActivity activityData)
            : base(activityData)
        {
        }

        /// <summary>
        /// 复用时请清理数据
        /// </summary>
        /// <param name="activityData"></param>
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            MissionList.Clear();
            ExchangeList.Clear();
            BuyItemList.Clear();
            if (activityData.MissionLists != null)
            {
                foreach (var clientMission in activityData.MissionLists)
                {
                    var item = new ActivityMission(clientMission, this);
                    MissionList.Add(item);
                    activityItemDict[item.ItemIndex] = item;
                }
            }
            if (activityData.ExchangeLists != null)
            {
                foreach (var clientexchange in activityData.ExchangeLists)
                {
                    var item = new ActivityExchange(clientexchange, this);
                    ExchangeList.Add(item);
                    activityItemDict[item.ItemIndex] = item;
                }
            }
            if (activityData.BuyItemLists != null)
            {
                foreach (var clientBuyItem in activityData.BuyItemLists)
                {
                    var item = new ActivityBuyItem(clientBuyItem, this);
                    BuyItemList.Add(item);
                    activityItemDict[item.ItemIndex] = item;
                }
            }
        }
        public virtual IActivityItem GetActivityItemByIndex(int index)
        {
            activityItemDict.TryGetValue(index, out IActivityItem res);
            return res;
        }
        /// <summary>
        /// 清理活动道具列表
        /// </summary>
        public virtual void ClearActivityItem()
        {
            activityItemDict.Clear();
        }
    }
}
