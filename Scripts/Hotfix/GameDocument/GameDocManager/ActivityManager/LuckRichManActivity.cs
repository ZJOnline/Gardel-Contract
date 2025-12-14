using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.Proto;
using ETModel;

namespace ETHotfix.GameManager
{
    public class RichManRewardsPoint : IStagePoint
    {
        public int Point => StageRewards.NeedDrawTimes;

        public int Index => StageRewards.Index;

        public IList<Reward> Rewards => StageRewards.Rewards;

        public StageRewards StageRewards;
        public RichManRewardsPoint(StageRewards data)
        {
            StageRewards = data;
        }
    }    
    public class LuckRichManActivity : NormalActivity, IRequestableActivity, IStageAgent,IActivityCompAgent
    {
        LuckRichManManager mgr;
        
        public List<StageRewards> StageRewards { get; private set; }
        private IList<int> _progressIndexs;

        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattIndependent;
        public ClientActivity ClientActivityData { get; set; }
        public override long ID { get => ClientActivityData.ActicityId; }

        public List<ActivityBuyItem> StoreBuyItems = new List<ActivityBuyItem>();
        public int CurrentStoreShowPoint { get; private set; }

        public event Action OnClaimStageRewardSuccess;
        public event Action OnUpdateBuyActivityGoods;
        //public event Action OnUpdateActivityGoodsInfoSuccess;
        public event Action OnUpdateStageRewardInfoSuccess;

        private IStageAgent _stageAgent;

        private ActivityStageRewardComponent _stageRewardComponent;
        public LuckRichManActivity(ClientActivity activityData) : base(activityData)
        {
            mgr = GameDocument.Instance.LuckRichManManager;
            ClientActivityData = activityData;
            StageRewards = activityData.StageRewards.ToList();
            _stageAgent = this;
            _stageRewardComponent = CompAgent.GetComp<ActivityStageRewardComponent>();
            _stageRewardComponent.ActivityId = ClientActivityData.ActicityId;
            _stageRewardComponent.OnInitInfo = OnStageRewardInitInfo;
            _stageRewardComponent.OnUpdateInfo = OnStageRewardUpdateInfo;
            EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
        }


        public override string Name => string.Empty;
        
        #region 进度宝箱
        private void OnStageRewardUpdateInfo()
        {
            EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
        }

        private void OnStageRewardInitInfo()
        {
            EventManager.Dispatch(HotfixEventId.RichManRefreshRedPoint);
        }
        IList<int> IStageAgent.ClaimedProgress => ClaimedProgressIndexs();
        int IStageAgent.CurrentProgress => GameDocument.Instance.LuckRichManManager.GetCycle();
        List<IStagePoint> _pointList = new List<IStagePoint>();

        List<IStagePoint> IStageAgent.Points
        {
            get
            {
                if (_pointList.Count == 0)
                {
                    var list = StageRewards.OrderBy(s => s.NeedDrawTimes);
                    foreach (var it in list)
                    {
                        var point = new RichManRewardsPoint(it);
                        _pointList.Add(point);
                    }
                }
                return _pointList;
            }
        }

        Action IStageAgent.UpdateViewAction { get; set; }

        private IList<int> ClaimedProgressIndexs()
        {
            if(_stageRewardComponent.info != null)
            {
                _progressIndexs = _stageRewardComponent.info.ClaimedIndex;
            }
            if (_progressIndexs == null)
            {
                _progressIndexs = new List<int>();
            }
            return _progressIndexs;
        }

        ETTask<bool> IStageAgent.ReqClaimStageReward(int index)
        {
            return _stageRewardComponent.ReqClaimStageReward(index);
        }

        void IStageAgent.ShowAwardsAndUpdate(IStagePoint point)
        {
            CommGetView.Invoke(point.Rewards.ToList());
        }
        #endregion

        public async ETTask RequestServerData()
        {
            GameDocument.Instance.LuckRichManManager.ReqBeforeRichManEnter();
            // await GameDocument.Instance.LuckRichManManager.CS_ClaimRichManInfo();
            await GameDocument.Instance.LuckRichManManager.GetRankDataList();
        }

        public string GetEndTimeStr()
        {
            return GetStateRelativeTimeSpan().GetACTEndCountDown();
        }
  
        /// <summary>
        /// 能否领取宝箱奖励
        /// </summary>
        /// <returns></returns>
        public bool IsGetStageReward()
        {
            var alreadRewards = ClaimedProgressIndexs();
            foreach (var stage in _stageAgent.Points)
            {
                if (alreadRewards.Contains(stage.Index))
                {
                    continue;
                }else if (_stageAgent.CurrentProgress >= stage.Point)
                {
                    return true;
                }
            }

            return false;
        }
        public bool IsCanBuyItem()
        {
            return CurrentStoreShowPoint == mgr.RichManInfo.CurPoint;
        }
        /// <summary>
        /// 商店道具与购买数据合并
        /// </summary>
        /// <param name="curPoint">-1:清空当前购买列表</param>
        public void SetBuyItems(int curPoint)
        {
            if (CurrentStoreShowPoint == curPoint && StoreBuyItems.Count > 0)
            {
                return;
            }
            CurrentStoreShowPoint = curPoint;
            var pointInfo = mgr.GetPointInfo(curPoint);
            if (curPoint < 0|| pointInfo==null|| pointInfo.PointType != RichManPointType.RmptStore)
            {
                StoreBuyItems.Clear();
                ClearActivityItem();
                return;
            }
            StoreBuyItems.Clear();
            
            foreach (var item in pointInfo.BuyItem)
            {
                var buy = GetActivityItemByIndex(item.Index) as ActivityBuyItem;
                if (buy != null) //合并次数
                {
                    item.AlreadyBuyTimes = buy.AlreadBuyTimes;
                }else
                {
                    item.AlreadyBuyTimes = 0;//重置次数
                }
                var buyItem = new ActivityBuyItem(item, this);
                StoreBuyItems.Add(buyItem);
            }
        }
        public List<ActivityBuyItem> GetBuyItems()
        {
            return StoreBuyItems;
        }

        /// <summary>
        /// index=0,newpro=0 表示清空购买列表
        /// </summary>
        /// <param name="msg"></param>
        public override void OnRefreshActivity(RefreshActivity msg)
        {
            if (msg.Index == 0 && msg.NewPro == 0)//表示清空购买列表
            {
                SetBuyItems(-1);
                ClearActivityItem();
                return;
            }
            foreach (var item in StoreBuyItems)
            {
                if (item.ItemIndex == msg.Index)
                {
                    item.DoUpdate(msg.NewPro, msg.NewStatus);
                    break;
                }
            }
            OnUpdateBuyActivityGoods?.Invoke();
        }
        /// <summary>
        /// 还有未购买商品
        /// </summary>
        /// <returns></returns>
        public bool IsStillUnpurchasedStore()
        {
            
            var pointInfo = GameDocument.Instance.LuckRichManManager.GetCurPointInfo();
            if (pointInfo.PointType != RichManPointType.RmptStore)
            {
                return false;
            }
            foreach (var item in StoreBuyItems)
            {
                //var buyItem = GetActivityItemByIndex(item.Id) as ActivityBuyItem;
                if(item.LimitBuyCount > item.AlreadBuyTimes)
                {
                    return true;
                }
            }
            return false;
        }

        #region 活动组件-阶段奖励宝箱

        public ActivityCompAgent CompAgent { get; } = new ActivityCompAgent(typeof(ActivityStageRewardComponent));


        #endregion

    }
}