using ETHotfix.Proto;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class ActivityManager : GameDocManagerBase, IUpdatableManager
    {
        public Action action_UpdateView;    //更新wishwellview
        public event System.Action<Activity> LookActivityAction;
        public event System.Action<Activity, long> LookActivityOneItemAction;
        public event System.Action<bool> InitRequestActivityAction;
        private Dictionary<long, GeneralActivity> generalActivityDict = new Dictionary<long, GeneralActivity>();
        private Dictionary<ActivityTypeEnum, Activity> specialActivityDict = new Dictionary<ActivityTypeEnum, Activity>();
        private Dictionary<EnumRankingType, RankActivity> rankActivityDict = new Dictionary<EnumRankingType, RankActivity>();
        public int Showeffectminquality => GameDoc.GameConfig.activityshoweffectminquality;
        /// <summary> 许愿池活动 </summary>
        public WishWellActivity WishWellActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteWishWell, out Activity value);
                return value as WishWellActivity;
            }
        }

        public TimeLimitInstanceActivity TimeLimitActivity
        {
            get { return specialActivityDict[ActivityTypeEnum.AteNull] as TimeLimitInstanceActivity; }
        }

        /// <summary> 外敌入侵活动 </summary>
        public EnemyIntrusionActivity EnemyIntrusionActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteForInv, out Activity value);
                return value as EnemyIntrusionActivity;
            }
        }
        /// <summary> 积分副本活动 </summary>
        public PointInstanceActivity PointInstanceActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AtePointCopy, out Activity value);
                return value as PointInstanceActivity;
            }
        }
        /// <summary> 新手积分活动 </summary>
        public NoviceCreditDataActivity NoviceCreditDataActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteNoviceCredit, out Activity value);
                return value as NoviceCreditDataActivity;
            }
        }

        public BossBattleActivity BossBattleActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteBossBattle, out Activity value);
                return value as BossBattleActivity;
            }
        }

        /// <summary> 累计签到活动 </summary>
        public CumuSignInActivity CumuSignInActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteCumuSignIn, out Activity value);
                return value as CumuSignInActivity;
            }
        }

        /// <summary>
        /// 限时直购礼包
        /// </summary>
        public DirectPurchaseGiftActivity DirectPurchaseGiftActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteDirectPurchaseGift, out Activity value);
                return value as DirectPurchaseGiftActivity;
            }
        }

        /// <summary>广告 </summary>
        public AdsActivity AdsActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteAds, out Activity value);
                return value as AdsActivity;
            }
        }

        /// <summary> 首充活动 </summary>
        public FirstPayActivity FirstPayActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteFirstPay, out Activity value);
                return value as FirstPayActivity;
            }
        }

        /// <summary> 刮刮乐活动 </summary>
        public ScratchFunActivity ScratchActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteScratchLottery, out Activity value);
                return value as ScratchFunActivity;
            }
        }
        /// <summary>
        /// 成长基金
        /// </summary>
        public GrowthFundActivity GrowthFundActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteGrowthFund, out Activity value);
                return value as GrowthFundActivity;
            }
        }
        public NewBeeGiftActivity NewBeeGiftActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteNewBeeGift, out Activity value);
                return value as NewBeeGiftActivity;
            }
        }
        /// <summary>
        /// 魔灵降临
        /// </summary>
        public PetTurntableActivity PetTurntableActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteDemonDescends, out Activity value);
                return value as PetTurntableActivity;

            }
        }

        /// <summary>
        /// 哈迪斯的宝藏
        /// </summary>
        public PetTreasureActivity PetTreasureActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteHadesTreasure, out Activity value);
                return value as PetTreasureActivity;

            }
        }

        public ZeroBuyActivity ZeroBuyActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteZeroCostPurchase, out Activity value);
                return value as ZeroBuyActivity;

            }
        }

        public ApocalypseBlessingActivity ApocalypseBlessingActivity
        {
            get
            {
                var firstOrDefault = generalActivityDict.FirstOrDefault((it) => it.Value is ApocalypseBlessingActivity);
                if (firstOrDefault.Value != null)
                {
                    return firstOrDefault.Value as ApocalypseBlessingActivity;
                }
                return null;
            }
        }

        public RechargeRebateActivity RechargeRebateActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteRechargeRebate, out Activity value);
                return value as RechargeRebateActivity;
            }
        }
        public RuneTreasureActivity RuneTreasureActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteRuneTreasure, out Activity value);
                return value as RuneTreasureActivity;
            }
        }

        /// <summary> 迷雾森林迷宫 </summary>
        public MistMazeActivity MistMazeActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteMistMaze, out Activity value);
                return value as MistMazeActivity;
            }
        }

        /// <summary>迷雾森林抓鬼</summary>
        public MistGhostBusterActivity MistGhostBusterActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteMistGhostBuster, out Activity value);
                return value as MistGhostBusterActivity;
            }
        }

        /// <summary> 获取活动货币数量 </summary>
        public long GetActivityCurrencyCount(int cfgId)
        {
            return GameDoc.BagManager.GetItemNumber(cfgId);
        }

        /// <summary> 获取排行榜类型的活动实例 </summary>
        public RankActivity GetRankActivityInstance(EnumRankingType rankType)
        {
            rankActivityDict.TryGetValue(rankType, out RankActivity value);

            return value;
        }

        /// <summary>
        /// 日礼包
        /// </summary>
        /// <returns></returns>
        public GeneralActivity DayActivity
        {
            get
            {
                generalActivityDict.TryGetValue(16, out GeneralActivity value);
                return value;
            }
        }

        /// <summary>
        /// 周礼包
        /// </summary>
        /// <returns></returns>
        public GeneralActivity WeekActivity
        {
            get
            {
                generalActivityDict.TryGetValue(17, out GeneralActivity value);
                return value;
            }
        }

        /// <summary>
        /// 月礼包
        /// </summary>
        /// <returns></returns>
        public GeneralActivity MonthActivity
        {
            get
            {
                generalActivityDict.TryGetValue(18, out GeneralActivity value);
                return value;
            }
        }
        public SevenDayActivity SevenDayActivity
        {
            get
            {
                var firstOrDefault = generalActivityDict.FirstOrDefault((it) => it.Value is SevenDayActivity);
                if (firstOrDefault.Value != null)
                {
                    return firstOrDefault.Value as SevenDayActivity;
                }
                return null;
            }
        }
        public DailyRechargeActivity DailyRechargeActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteDayDayRecharge, out Activity value);
                return value as DailyRechargeActivity;
            }
        }
        public DailyFirstRechagrgeActivity DailyFirstRechagrgeActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteDailyFirstRecharge, out Activity value);
                return value as DailyFirstRechagrgeActivity;
            }
        }

        public LuckRichManActivity LuckRichManActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteRichMan, out Activity value);
                return value as LuckRichManActivity;
            }
        }
        public FestivalBossActivity FestivalBossActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteFestivalBoss, out Activity activity);
                if (activity != null)
                    return activity as FestivalBossActivity;
                return null;
            }
        }
        public PetEscapeActivity PetEscapeActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AtePetAvoidance, out Activity activity);
                if (activity != null)
                    return activity as PetEscapeActivity;
                return null;
            }
        }
        public StarrySkyTreasureActivity StarrySkyTreasureActivity
        {
            get
            {
                specialActivityDict.TryGetValue(ActivityTypeEnum.AteStarTreasure, out Activity value);
                return value as StarrySkyTreasureActivity;
            }
        }        
        
        private void ForeachActivity(System.Action<Activity> action)
        {
            foreach (var activity in generalActivityDict.Values)
            {
                action?.Invoke(activity);
            }
            foreach (var activity in specialActivityDict.Values)
            {
                action?.Invoke(activity);
            }
            foreach (var activity in rankActivityDict.Values)
            {
                action?.Invoke(activity);
            }
        }

        /// <summary>
        /// 查询轮询分页或精彩活动分页的所有活动
        /// </summary>
        /// <returns></returns>
        public List<Activity> GetActivity(bool isLoopActivity)
        {
            List<Activity> res = new List<Activity>();
            ForeachActivity((activity) =>
            {
                if (activity.IsLoopActivity == isLoopActivity)
                    res.Add(activity);
            });
            return res;
        }


        /// <summary>
        /// 通过分页枚举获得活动列表
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Activity> GetActivitiesByPage(EnumClientActivityTabType type)
        {
            List<Activity> res = new List<Activity>();
            foreach (var activity in generalActivityDict.Values)
            {
                if (activity.ActivityPageType == type)
                    res.Add(activity);
            }
            foreach (var Act in specialActivityDict.Values)
            {
                if (Act.ActivityPageType == type && Act is IShowActivity)
                    res.Add(Act);
            }
            foreach (var Act in rankActivityDict.Values)
            {
                if (Act.ActivityPageType == type && Act is IShowActivity && Act.ShowInActivityView)
                    res.Add(Act);
            }
            return res;
        }

        /// <summary>所有一兑一兑换活动</summary>
        public List<Activity> GetAllExchangeActivity()
        {
            List<Activity> res = new List<Activity>();
            foreach (var activity in generalActivityDict.Values)
            {
                if (activity.ActivityType == ActivityTypeEnum.AteExchange)
                    res.Add(activity);
            }
            return res;
        }

        public List<Activity> GetDayActivity()
        {
            List<Activity> res = new List<Activity>();
            foreach (var activity in generalActivityDict.Values)
            {
                if (activity.ActivityCycleType == CycleTypeEnum.CteCycleDay)
                    res.Add(activity);
            }
            foreach (var Act in specialActivityDict.Values)
            {
                if (Act.ActivityCycleType == CycleTypeEnum.CteCycleDay)
                    res.Add(Act);
            }
            foreach (var Act in rankActivityDict.Values)
            {
                if (Act.ActivityCycleType == CycleTypeEnum.CteCycleDay)
                    res.Add(Act);
            }
            return res;
        }

        /// <summary> 活动额外参数配置表 </summary>
        public Excel.ActivityExtraConfig ActivityConfig { get; private set; }

        public event Action<Activity> ActivityInit;
        public event Action<Activity> GeneralActivityUpdate;
        public event Action<Activity> NormalActivityUpdate;

        /// <summary>
        /// 活动每页的请求状态
        /// </summary>
        public Dictionary<int, bool> PageStates { get; private set; } = new Dictionary<int, bool>();
        /// <summary>
        /// 活动宝箱领奖信息
        /// </summary>
        public Dictionary<long, StageRewardInfo> ActivityStageRewardInfos { get; } = new Dictionary<long, StageRewardInfo>();

        /// <summary>
        /// 是否获取了最大的页数
        /// </summary>
        public bool IsGetMaxPaget { get; private set; }
        /// <summary>
        /// 是否所有活动都初始化完成
        /// </summary>
        public bool IsInitAllActivityData
        {
            get
            {
                bool isAllInit = true;
                foreach (var item in PageStates)
                {
                    if (!item.Value)
                    {
                        isAllInit = false;
                        break;
                    }
                }
                return isAllInit && IsGetMaxPaget;
            }
        }

        protected override void OnInit()
        {
            ActivityConfig = GameDoc.ExcelLoader.GetExcelData<Excel.ActivityExtraConfig>()["id"][1];
            ActivitySetting = new Dictionary<EnumClientActivityTabType, ActivitySetting>();
            Array enumArr = Enum.GetValues(typeof(EnumClientActivityTabType));
            foreach (EnumClientActivityTabType enumValue in enumArr)
            {
                ActivitySetting[enumValue] = new ActivitySetting();
            }
            //ActivitySetting = CommonUtils.InitEnumDictionary<EnumClientActivityTabType, ActivitySetting>();
            Reset();
        }
        /// <summary>
        /// 从游戏服拉取活动数据
        /// </summary>
        /// <returns></returns>
        public void UpdateActivityList()
        {
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.ClaimActivity);
            MessageSendHelper.Send(new CS_ClaimActivity() { IsResume = GameDoc.LoginManager.LoginSucess });
            PageStates.Clear();
            InitRequestActivityAction?.Invoke(GameDoc.LoginManager.LoginSucess);
            IsGetMaxPaget = false;
        }
        [MessageHandler(MessageId.SC_ClaimActivity)]
        public void OnUpdateActivityList(SC_ClaimActivity response)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.ClaimActivity);
            UpdateActivityList(response);
        }
        [MessageHandler(MessageId.SC_TotalStageRewardInfo)]
        private void OnTotalStageRewardInfo(SC_TotalStageRewardInfo msg)
        {
            ActivityStageRewardInfos.Clear();
            foreach (var info in msg.StageRewardInfo)
            {
                ActivityStageRewardInfos.Add(info.ActivityId, info);
                EventManager.Dispatch(HotfixEventId.ActivityInitStageRewardInfo, info);
            }
        }

        [MessageHandler(MessageId.SC_UpdateStageRewardInfo)]
        private void OnUpdateStageRewardInfo(SC_UpdateStageRewardInfo msg)
        {
            ActivityStageRewardInfos[msg.Infos.ActivityId] = msg.Infos;
            EventManager.Dispatch(HotfixEventId.ActivityUpdateStageRewardInfo, msg.Infos);
        }
        private bool IsGeneralActivity(ETHotfix.Proto.ClientActivity activityData)
        {
            return (activityData.ActivityType == ActivityTypeEnum.AteGeneral || activityData.ActivityType == ActivityTypeEnum.AteExchange || activityData.ActivityType == ActivityTypeEnum.AteBuyItem);
        }

        private Activity CreateSpeicalActivity(ETHotfix.Proto.ClientActivity activityData)
        {
            Activity activityObject = null;
            switch (activityData.ActivityType)
            {
                case ActivityTypeEnum.AteForInv:
                    activityObject = new EnemyIntrusionActivity(activityData);
                    break;
                case ActivityTypeEnum.AtePointCopy:
                    activityObject = new PointInstanceActivity(activityData);
                    break;
                case ActivityTypeEnum.AteNoviceCredit:
                    activityObject = new NoviceCreditDataActivity(activityData);
                    break;
                case ActivityTypeEnum.AteCumuSignIn:
                    activityObject = new CumuSignInActivity(activityData);
                    break;
                case ActivityTypeEnum.AteFirstPay:
                    activityObject = new FirstPayActivity(activityData);
                    break;
                case ActivityTypeEnum.AteLimitGift:
                    activityObject = new LimitGiftActivity(activityData);
                    break;
                case ActivityTypeEnum.AteWorthGift:
                    activityObject = new PremiumGiftActivity(activityData);
                    break;
                case ActivityTypeEnum.AteBossBattle:
                    activityObject = new BossBattleActivity(activityData);
                    break;
                case ActivityTypeEnum.AteScratchLottery:
                    activityObject = new ScratchFunActivity(activityData);
                    break;
                case ActivityTypeEnum.AteWishWell:
                    activityObject = new WishWellActivity(activityData);
                    break;
                case ActivityTypeEnum.AteRanking:
                    activityObject = new RankActivity(activityData);
                    break;
                case ActivityTypeEnum.AteGrowthFund:
                    activityObject = new GrowthFundActivity(activityData);
                    break;
                case ActivityTypeEnum.AteNewBeeGift:
                    activityObject = new NewBeeGiftActivity(activityData);
                    break;
                case ActivityTypeEnum.AteAds:
                    activityObject = new AdsActivity(activityData);
                    break;
                case ActivityTypeEnum.AteDemonDescends:
                    activityObject = new PetTurntableActivity(activityData);
                    break;
                case ActivityTypeEnum.AteHadesTreasure:
                    activityObject = new PetTreasureActivity(activityData);
                    break;
                case ActivityTypeEnum.AteDayDayRecharge:
                    activityObject = new DailyRechargeActivity(activityData);
                    break;
                case ActivityTypeEnum.AteZeroCostPurchase:
                    activityObject = new ZeroBuyActivity(activityData);
                    break;
                case ActivityTypeEnum.AteRechargeRebate:
                    activityObject = new RechargeRebateActivity(activityData);
                    break;
                case ActivityTypeEnum.AteDirectPurchaseGift:
                    activityObject = new DirectPurchaseGiftActivity(activityData);
                    break;
                case ActivityTypeEnum.AteRuneTreasure:
                    activityObject = new RuneTreasureActivity(activityData);
                    break;
                case ActivityTypeEnum.AteDailyFirstRecharge:
                    activityObject = new DailyFirstRechagrgeActivity(activityData);
                    break;
                case ActivityTypeEnum.AteRichMan:
                    activityObject = new LuckRichManActivity(activityData);
                    break;
                case ActivityTypeEnum.AteMistMaze:
                    activityObject = new MistMazeActivity(activityData);
                    break;
                case ActivityTypeEnum.AteMistGhostBuster:
                    activityObject = new MistGhostBusterActivity(activityData);
                    break;
                case ActivityTypeEnum.AteFestivalBoss:
                    activityObject = new FestivalBossActivity(activityData);
                    break;
                case ActivityTypeEnum.AteStarTreasure:
                    activityObject = new StarrySkyTreasureActivity(activityData);
                    break;
                case ActivityTypeEnum.AtePetAvoidance:
                    activityObject = new PetEscapeActivity(activityData);
                    break;
            }
            return activityObject;
        }
        /// <summary>
        /// 从游戏服拉取活动数据
        /// </summary>
        /// <returns></returns>
        public async void UpdateActivityList(SC_ClaimActivity response)
        {
            IsResume = response.IsResume;
            PageStates[response.PageNum] = false;
            if (response.Activitys != null)
            {
                foreach (var activityData in response.Activitys)
                {
                    if (activityData.ActivityType == ActivityTypeEnum.AteNull) continue;
                    if (IsGeneralActivity(activityData))
                    {
                        if (generalActivityDict.TryGetValue(activityData.ActicityId, out GeneralActivity ga))
                        {
                            ga.Init(activityData);
                        }
                        else
                        {
                            ga = GeneralActivity.CreateActivityFactory(activityData);
                        }

                        if (ga != null)
                        {
                            generalActivityDict[ga.ID] = ga;
                            ActivityInit?.Invoke(ga);
                            if (ga is IRequestableActivity needInitAct)
                                await needInitAct.RequestServerData();
                        }

                    }
                    else
                    {
                        try
                        {
                            Activity activityObject = null;
                            if (activityData.ActivityType == ActivityTypeEnum.AteRanking)
                            {
                                if (rankActivityDict.TryGetValue(activityData.RankingType, out RankActivity rankAct))
                                {
                                    activityObject = rankAct;
                                }
                            }
                            else
                            {
                                specialActivityDict.TryGetValue(activityData.ActivityType, out activityObject);
                            }
                            if (activityObject == null)
                            {
                                activityObject = CreateSpeicalActivity(activityData);
                            }
                            else
                            {
                                activityObject.Init(activityData);
                            }

                            if (activityObject != null)
                            {
                                if (activityObject is RankActivity rankAct)
                                {
                                    rankActivityDict[rankAct.RankType] = rankAct;
                                }
                                else
                                {
                                    specialActivityDict[activityData.ActivityType] = activityObject;
                                }
                            }

                            if (activityObject is IRequestableActivity needInitAct)
                                await needInitAct.RequestServerData();
                            ActivityInit?.Invoke(activityObject);
                            Debug.Log($"<color=#ff00ff>初始化活动(特殊){activityData.ActivityType}</color>");


                        }
                        catch (Exception ex)
                        {
                            Debug.Log(ex);
                        }

                    }
                }
            }
            if (response.Notices != null)
            {
                GameDoc.NoticeManager.SetNotices(response.Notices.ToList());
            }
            if (response.PageNum >= response.TotalPage)
            {
                IsGetMaxPaget = true;
            }
            PageStates[response.PageNum] = true;
            //Debug.Log("client activity count=>" + (rankActivityDict.Count+ specialActivityDict.Count + generalActivityDict.Count));
        }
        /// <summary>
        /// 支持所以活动调用
        /// </summary>
        /// <param name="msg"></param>
        [MessageHandler(MessageId.SC_RefreshActivity)]
        private void RefreshActivity(SC_RefreshActivity msg)
        {
            foreach (var newData in msg.Refresh)
            {
                var activity = FindActivityById(newData.ActivityId);
                if (activity != null)
                {
                    if (activity is NormalActivity normal)
                    {
                        IActivityItem activityItem = normal.GetActivityItemByIndex(newData.Index);
                        activityItem?.DoUpdate(newData.NewPro, newData.NewStatus);
                        NormalActivityUpdate?.Invoke(activity);
                    }
                    //if (activity is GeneralActivity)
                    //{
                    //    GeneralActivityUpdate?.Invoke(activity);
                    //}
                    activity.OnRefreshActivity(newData);
                }

                //if (generalActivityDict.TryGetValue(newData.ActivityId, out GeneralActivity value))
                //{
                //    value.GetActivityItemByIndex(newData.Index)?.DoUpdate(newData.NewPro, newData.NewStatus);
                //    GeneralActivityUpdate?.Invoke(value);
                //}

            }
        }

        [MessageHandler(MessageId.SC_NewActivity)]
        private async void UpdateActivity(SC_NewActivity msg)
        {
            foreach (var newActivityData in msg.Activitys)
            {
                if (IsGeneralActivity(newActivityData))
                {
                    if (generalActivityDict.ContainsKey(newActivityData.ActicityId))
                    {
                        generalActivityDict[newActivityData.ActicityId].Init(newActivityData);
                    }
                    else
                    {
                        GeneralActivity ga = GeneralActivity.CreateActivityFactory(newActivityData);
                        generalActivityDict.Add(newActivityData.ActicityId, ga);
                    }
                    ActivityInit?.Invoke(generalActivityDict[newActivityData.ActicityId]);
                    if (generalActivityDict[newActivityData.ActicityId] is IRequestableActivity needInitAct)
                        await needInitAct.RequestServerData();
                }
                else//按理说不会有特殊活动发下来，这里以防万一
                {
                    var activityObject = CreateSpeicalActivity(newActivityData);
                    if (activityObject != null)
                    {
                        if (activityObject is RankActivity rankAct)
                        {
                            if (rankActivityDict.TryGetValue(rankAct.RankType, out RankActivity rank))
                            {
                                rank.Reset();
                            }
                            rankActivityDict[rankAct.RankType] = rankAct;
                        }
                        else
                        {
                            if (!specialActivityDict.ContainsKey(newActivityData.ActivityType))
                            {
                                specialActivityDict[newActivityData.ActivityType] = activityObject;
                            }
                            else
                            {
                                if (specialActivityDict[newActivityData.ActivityType] is GeneralActivity generalActivity)//按理说不会有特殊活动继承自GeneralActivity，这里以防万一
                                {
                                    generalActivity.Init(newActivityData);
                                }
                                else
                                {
                                    specialActivityDict[newActivityData.ActivityType].Reset();
                                    specialActivityDict[newActivityData.ActivityType] = activityObject;
                                }
                            }
                        }

                        ActivityInit?.Invoke(activityObject);
                        if (activityObject is IRequestableActivity needInitAct)
                            await needInitAct.RequestServerData();

                        Debug.Log($"<color=#ff00ff>初始化活动(特殊){newActivityData.ActivityType}</color>");
                    }
                }
            }
        }
        [MessageHandler(MessageId.SC_NewNotice)]
        private void UpdateNotice(SC_NewNotice msg)
        {
            GameDoc.NoticeManager.UpdateNotices(msg.Notices.ToList());
        }

        /// <summary>
        /// 服务器同步时间
        /// </summary>
        [MessageHandler(MessageId.SC_RefreshCumuOnline)]
        public void SCRefreshCumuOnline(SC_RefreshCumuOnline sC_RefreshCumu)
        {
            foreach (var it in generalActivityDict)
            {
                if (it.Value is CumulativeOnlineActivity cumulativeOnline)
                {
                    if (it.Key == sC_RefreshCumu.Id)
                        cumulativeOnline.OnSCUpdate(sC_RefreshCumu.CurrentTime, sC_RefreshCumu.CumuOnlineTime);
                }
            }
        }
        [MessageHandler(MessageId.SC_ResetActivity)]
        public void SCRestActivity(SC_ResetActivity msg)
        {
            if (generalActivityDict.TryGetValue(msg.ActivityId, out GeneralActivity value))
            {
                value.ResetActivityRefreshTime(msg.NextResetTime);
                NormalActivityUpdate?.Invoke(value);
            }
        }
        public override void Reset()
        {
            foreach (var activity in generalActivityDict.Values) activity.Reset();
            generalActivityDict.Clear();

            foreach (var activity in specialActivityDict.Values) activity.Reset();
            specialActivityDict.Clear();

            foreach (var activity in rankActivityDict.Values) activity.Reset();
            rankActivityDict.Clear();

            //"限时副本活动",这个活动比较特殊,内含外敌入侵和积分副本活动
            specialActivityDict.Add(ActivityTypeEnum.AteNull, new TimeLimitInstanceActivity());
            SetDefaultSetting();
            IsGetMaxPaget = false;

            ActivityStageRewardInfos.Clear();
        }
        /// <summary>
        /// 查看了活动
        /// </summary>
        /// <param name="activity"></param>
        public void LookActivity(Activity activity)
        {
            LookActivityAction?.Invoke(activity);
        }


        public void LookActivity(Activity activity, long insId)
        {
            LookActivityOneItemAction?.Invoke(activity, insId);
        }

        public Activity LastActivity;
        public void ShowAcitivty(Activity choesActivity, EnumClientActivityTabType enumClient = default)
        {
            if (choesActivity == null)
            {
                switch (enumClient)
                {
                    case EnumClientActivityTabType.EcattExciting:
                    case EnumClientActivityTabType.EcattPolling:
                        GameDoc.UIManager.ShowUI<ActivityView>();
                        break;
                    case EnumClientActivityTabType.EcattWelfare:
                        GameDoc.UIManager.ShowWindowWithSequence<WelfareActivityView>((it) =>
                        {
                            SetDefaultSetting(choesActivity);
                        });
                        break;
                    case EnumClientActivityTabType.EcattNormal:
                        GameDoc.UIManager.ShowWindowWithSequence<NormalActivityView>((it) =>
                        {
                            SetDefaultSetting(choesActivity);
                        });
                        break;
                }
                return;
            }
            SetActivitySetting(choesActivity);
            switch (choesActivity.ActivityPageType)
            {
                case EnumClientActivityTabType.EcattExciting:
                case EnumClientActivityTabType.EcattPolling:
                    GameDoc.UIManager.ShowUI<ActivityView>();
                    SetDefaultSetting(choesActivity);
                    break;
                case EnumClientActivityTabType.EcattWelfare:
                    GameDoc.UIManager.ShowWindowWithSequence<WelfareActivityView>((it) =>
                    {
                        SetDefaultSetting(choesActivity);
                    });
                    break;
                case EnumClientActivityTabType.EcattNormal:
                    GameDoc.UIManager.ShowWindowWithSequence<NormalActivityView>((it) =>
                    {
                        SetDefaultSetting(choesActivity);
                    });
                    break;
            }
        }
        public Dictionary<EnumClientActivityTabType, ActivitySetting> ActivitySetting { get; private set; }
        /// <summary>
        /// 是否断线重连
        /// </summary>
        public bool IsResume { get => isResume; set => isResume = value; }
        private bool isResume;

        public void SetActivitySetting(Activity choesActivity, Page page = default, NoticeInfo noticeInfo = null)
        {
            if (choesActivity is EnemyIntrusionActivity ||
               choesActivity is PointInstanceActivity)
                choesActivity = TimeLimitActivity;
            EnumClientActivityTabType pageType = choesActivity.ActivityPageType;
            ActivitySetting[pageType].choesActivity = choesActivity;
            ActivitySetting[pageType].page = page;
            ActivitySetting[pageType].noticeInfo = noticeInfo;
        }
        public void SetDefaultSetting(Activity choesActivity = null)
        {
            if (choesActivity == null)
            {
                foreach (var it in ActivitySetting)
                {
                    it.Value.choesActivity = null;
                    it.Value.page = Page.Wonderful;
                    it.Value.noticeInfo = null;
                }
                return;
            }
            EnumClientActivityTabType pageType = choesActivity.ActivityPageType;
            ActivitySetting[pageType].choesActivity = null;
            ActivitySetting[pageType].page = Page.Wonderful;
            ActivitySetting[pageType].noticeInfo = null;
        }
        public Activity FindActivtyByTag(ActivityTagEnum tagEnum)
        {
            foreach (var it in generalActivityDict)
            {
                if (it.Value.Tag == tagEnum)
                {
                    return it.Value;
                }
            }
            foreach (var it in rankActivityDict)
            {
                if (it.Value.Tag == tagEnum)
                {
                    return it.Value;
                }
            }
            foreach (var it in specialActivityDict)
            {
                if (it.Value.Tag == tagEnum)
                {
                    return it.Value;
                }
            }
            return null;
        }
        public Activity FindActivityById(long id)
        {
            if (generalActivityDict.ContainsKey(id))
            {
                return generalActivityDict[id];
            }
            Activity activity = specialActivityDict.FirstOrDefault((itor) => itor.Value.ID == id).Value;
            if (activity != null)
                return activity;
            activity = rankActivityDict.FirstOrDefault((itor) => itor.Value.ID == id).Value;
            if (activity != null)
                return activity;
            return null;
        }
        /// <summary>
        /// 每次刷新时间
        /// </summary>
        float onceTimeRefresh = 60f;
        float currenTime = 0;
        public void RefreshOnlineActivity()
        {
            ForeachActivity((activity) =>
            {
                if (activity is ICumulativeOnlineActivity cumulativeOnlineActivity)
                {
                    cumulativeOnlineActivity.RefreshTime();
                }
            });
        }
        public void OnUpdate()
        {
            if (Time.time - currenTime > onceTimeRefresh)
            {
                currenTime = Time.time;
                RefreshOnlineActivity();
            }
        }


        public async ETTask<SC_ClaimActivityRanking> CsClaimactivityranking(long activityId)
        {
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.ClaimActivityRanking);
            var response = await MessageSendHelper.CsClaimactivityranking(new CS_ClaimActivityRanking { ActivityId = activityId });
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.ClaimActivityRanking);
            return response;
        }

        #region 道具卡
        public Dictionary<int, ItemCardData> itemCardDic = new Dictionary<int, ItemCardData>();
        public Action action_UpdateItemCard;
        [MessageHandler(MessageId.SC_RefreshItemCard)]
        private void OnSC_RefreshItemCard(SC_RefreshItemCard request)
        {
            itemCardDic.Clear();
            ItemCardData icd;
            for (int i = 0; i < request.ItemCard.Count; i++)
            {
                icd = request.ItemCard[i];
                itemCardDic[icd.Index] = icd;
            }
            action_UpdateItemCard?.Invoke();
        }
        #endregion
    }

    public enum Page
    {
        Wonderful,
        Polling,
        Notice
    }
    public class ActivitySetting
    {
        public Page page;
        public Activity choesActivity;
        public NoticeInfo noticeInfo;
    }

    /// <summary> 实现该接口的特殊活动,会出现分页标签 </summary>
    public interface IShowActivity
    {
        string PageNodeName { get; }
    }

    /// <summary> 实现该接口的特殊活动,会出现分页标签,并且标签支持特效 </summary>
    public interface IShowActivityWithEffectLabel : IShowActivity
    {
        bool EnableEffect { get; }
    }

    /// <summary> 实现该接口,以支持UI展示奖励列表 </summary>
    public interface IShowRewardActivity
    {
        IList<RewardView> ShowRewardList { get; }
    }
}
