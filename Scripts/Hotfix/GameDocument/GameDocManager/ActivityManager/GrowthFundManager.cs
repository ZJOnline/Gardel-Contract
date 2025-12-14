using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.GameManager
{
    public class GrowthFundActivity : Activity, IActivityLoader, IPreconditionsByActivity, IShowActivity, IRequestableActivity, IActivityRedGetAward
    {
        private Template m_templateData;
        /// <summary> 活动ID </summary>
        public override long ID => m_templateData.ActivityID;
        /// <summary> 活动名称 </summary>
        public override string Name => m_templateData.ActivityName;
        public override string Icon => GetActivityImgName();
        /// <summary> 任务列表 </summary>
        public List<IActivityMission> MissionList => m_templateData.Missions;
        /// <summary> 兑换列表 </summary>
        public List<ActivityExchange> ExchangeList => m_templateData.Exchanges;

        public int HasGetAwardCount
        {
            get
            {
                int count = 0;
                if (IsContent)
                    count = MissionList.Where((it) => it.State == MissionStatusEnum.MseFinished).Count() + ExchangeList.Where((it) => it.State == MissionStatusEnum.MseFinished).Count();
                return count;
            }
        }
        /// <summary>
        /// 购买列表
        /// </summary>
        public List<ActivityBuyItem> BuyItemList => m_templateData.BuyItems;
        /// <summary> 活动描述 </summary>
        public override string ActivityDescrib => m_templateData.ActivityDes;
        /// <summary> 是否是模板类型的通用活动 </summary>
        public bool IsTemplateGA { get; private set; }
        public List<ActivityLoaderData> LoaderDatas { get; set; }
        public override EnumRedDotType RedDotType => EnumRedDotType.ErdtEveryLogIn;
        public string GetActivityImgName()
        {
            return m_templateData.HeadImageName;
        }

        private Dictionary<int, IActivityItem> activityItemDict = new Dictionary<int, IActivityItem>();

        public void InitLoaders()
        {
            LoaderDatas = new List<ActivityLoaderData>();
            //LoaderDatas.Add(new ActivityLoaderData() { loaderType = ActivityLoaderType.Icon, generalActivity = this });
            //LoaderDatas.Add(new ActivityLoaderData() { loaderType = ActivityLoaderType.Desc, generalActivity = this });
            foreach (var it in MissionList)
            {
                LoaderDatas.Add(new ActivityLoaderData() { loaderType = ActivityLoaderType.Mission, activityMission = it });
            }
            foreach (var it in ExchangeList)
            {
                LoaderDatas.Add(new ActivityLoaderData() { loaderType = ActivityLoaderType.Exchange, activityExchange = it });
            }
            foreach (var it in BuyItemList)
            {
                LoaderDatas.Add(new ActivityLoaderData() { loaderType = ActivityLoaderType.BuyItem, activityBuyItem = it });
            }
        }
        public void SortList()
        {
            LoaderDatas = LoaderDatas.OrderBy((it) =>
            {
                switch (it.loaderType)
                {
                    case ActivityLoaderType.Icon:
                        return 0;
                    case ActivityLoaderType.Desc:
                        return 1;
                    case ActivityLoaderType.Mission:
                        switch (it.activityMission.State)
                        {
                            case MissionStatusEnum.MseFinished:
                                return 2;
                            case MissionStatusEnum.MseUnFinished:
                                return 3;
                            case MissionStatusEnum.MseFinishedAndClaim:
                                return 4;
                        }
                        return 5;
                    case ActivityLoaderType.BuyItem:
                        return 5;
                    case ActivityLoaderType.Exchange:
                        return 5;
                }
                return 6;
            }).ToList();
        }
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            IsTemplateGA = activityData.Template != GeneralActivityTemplate.GatNull;
            m_templateData = new Template(activityData, this);
            foreach (var it in MissionList)
            {
                var mission = it as ActivityMission;
                activityItemDict[mission.ItemIndex] = mission;
            }
            foreach (var exchange in ExchangeList)
            {
                activityItemDict[exchange.ItemIndex] = exchange;
            }
            foreach (var buyItem in BuyItemList)
            {
                activityItemDict[buyItem.ItemIndex] = buyItem;
            }
            InitLoaders();
        }

        public IActivityItem GetActivityItemByIndex(int index)
        {
            activityItemDict.TryGetValue(index, out IActivityItem res);
            return res;
        }

        /// <summary> 模板数据 </summary>
        public class Template
        {
            public string HeadImageName;
            public long ActivityID;
            public string ActivityName;
            public string ActivityDes;
            public List<IActivityMission> Missions = new List<IActivityMission>();
            public List<ActivityExchange> Exchanges = new List<ActivityExchange>();
            public List<ActivityBuyItem> BuyItems = new List<ActivityBuyItem>();

            public Template(ClientActivity activityData, GrowthFundActivity hostActivity)
            {
                ActivityDes = activityData.Desc;
                HeadImageName = activityData.PictureName;
                ActivityID = activityData.ActicityId;
                ActivityName = activityData.Title;
                if (activityData.MissionLists != null)
                {
                    foreach (var clientMission in activityData.MissionLists)
                    {
                        Missions.Add(new ActivityMission(clientMission, hostActivity));
                    }
                }
                if (activityData.ExchangeLists != null)
                {
                    foreach (var clientexchange in activityData.ExchangeLists)
                    {
                        Exchanges.Add(new ActivityExchange(clientexchange, hostActivity));
                    }
                }
                if (activityData.BuyItemLists != null)
                {
                    foreach (var clientBuyItem in activityData.BuyItemLists)
                    {
                        BuyItems.Add(new ActivityBuyItem(clientBuyItem, hostActivity));
                    }
                }
            }
        }

        public void UpdateActivity(ClientActivity newActivityData)
        {
            Init(newActivityData);
        }
        public GrowthFundActivity(ClientActivity activityData) : base(activityData)
        {
            GameDocument.Instance.GrowthFundManager.UpdatePreconditionsAction += UpdatePreconditionsAction;
        }
        //public new string Name => GameDocument.Instance.StrLib[GameDocument.Instance.GrowthFundManager.GrowthFundDescribConfig.title];
        //public new string ActivityDescrib => GameDocument.Instance.StrLib[GameDocument.Instance.GrowthFundManager.GrowthFundDescribConfig.desc];
        //public new string GetActivityImgName()
        //{
        //    return GameDocument.Instance.GrowthFundManager.GrowthFundDescribConfig.icon;
        //}
        public string PageNodeName => SpecialActivityPageSelector.GrowthFundView;



        public ETTask RequestServerData()
        {
            return GameDocument.Instance.GrowthFundManager.CsGrowthFundInfo();
        }
        #region PreconditionsByActivity
        public ActivityBtnId ActivityBtnId => GameDocument.Instance.GrowthFundManager.ActivityBtnId;
        public bool IsContent => GameDocument.Instance.GrowthFundManager.IsContent;
        public List<string> Parameter => GameDocument.Instance.GrowthFundManager.Parameter;

        public Action<object> UpdatePreconditionsAction { get; set; }



        #endregion
    }
    public class GrowthFundMission : ActivityMission
    {
        public GrowthFundMission(ClientSubMission protoMissionData, Activity hostActivity) : base(protoMissionData, hostActivity)
        {

        }
        public override async ETTask<RetCode> ClaimRewardAsync()
        {
            var response = await GameDocument.Instance.GrowthFundManager.CSClaimGrowthFundReward(MissionId);

            return response.RetCode;
        }
    }
    public partial class GrowthFundManager : GameDocManagerBase, IPreconditionsByActivity
    {
        public GrowthFundActivity activity => GameDocument.Instance.ActivityManager.GrowthFundActivity;
        /// <summary>
        /// 是否已经购买了基金
        /// </summary>
        public bool hasBuyGrowthFund;
        public bool IsContent => hasBuyGrowthFund;
        public List<string> Parameter => btnTips;
        public List<int> hasGetIds;
        List<string> btnTips = new List<string>();
        MultiKeyDictionary<GrowthFundConfig> growthFundConfigs;

        public ActivityBtnId ActivityBtnId => ActivityBtnId.GrowthFund;

        public Action<object> UpdatePreconditionsAction { get; set; }
        public Action InitAction;
        public Action UpdateAction;
        protected override void OnInit()
        {
            hasGetIds = new List<int>();
            growthFundConfigs = GameDoc.ExcelLoader.GetExcelData<GrowthFundConfig>();
        }
        public override void Reset()
        {
            if (activity != null)
            {
                activity.MissionList.Clear();
            }
            hasBuyGrowthFund = false;
            hasGetIds.Clear();
        }
        public async ETTask CsGrowthFundInfo()
        {
            var response = await MessageSendHelper.CsGrowthfundinfo(new CS_GrowthFundInfo());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            else
            {
                hasBuyGrowthFund = response.Buy;
                hasGetIds = response.ClaimedIdList.ToList();
                InitActivity();
            }
        }

        public async void CsBuyGrowthFund()
        {
            var response = await MessageSendHelper.CsBuygrowthfund(new CS_BuyGrowthFund());
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            else
            {
                //投资成功
                TipsView.ShowTipsView(GameDoc.StrLib[1340]);
                hasBuyGrowthFund = true;
                foreach (var it in activity.MissionList)
                {
                    var mission = it as ActivityMission;

                    mission.DoUpdate(GameDoc.PlayerManager.PlayerLv, GameDoc.PlayerManager.PlayerLv >= it.MaxStep ? MissionStatusEnum.MseFinished : MissionStatusEnum.MseUnFinished);
                }
                UpdateAction?.Invoke();
            }
        }
        public async ETTask<SC_ClaimGrowthFundReward> CSClaimGrowthFundReward(int id)
        {
            var response = await MessageSendHelper.CsClaimgrowthfundreward(new CS_ClaimGrowthFundReward() { GrowthFundId = id });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                hasGetIds.Add(id);
                ActivityMission activityMission = activity.MissionList.FirstOrDefault((it) => it.MissionId == id) as ActivityMission;
                if (activityMission != null)
                {
                    activityMission.DoUpdate(GameDoc.PlayerManager.PlayerLv, MissionStatusEnum.MseFinishedAndClaim);
                }
                UpdateAction?.Invoke();
            }
            return response;
        }
        [MessageHandler(MessageId.SC_RefreshPlayerLv)]
        void ScRefreshPlayerLv(SC_RefreshPlayerLv response)
        {
            if (activity == null)
                return;
            foreach (var it in activity.MissionList)
            {
                var mission = it as ActivityMission;
                if (!hasGetIds.Contains(it.MissionId) && (it.State == MissionStatusEnum.MseUnFinished) && it.MaxStep <= response.NewLevel)
                {
                    mission.DoUpdate(response.NewLevel, MissionStatusEnum.MseFinished);
                }
                else
                {
                    mission.DoUpdate(response.NewLevel, mission.State);
                }
            }
        }
        public void InitActivity()
        {
            btnTips.Clear();
            btnTips.Add(GameDoc.StrLib[1335]);
            btnTips.Add(GameDoc.StrLib[1337]);
            activity.MissionList.Clear();

            foreach (GrowthFundConfig it in growthFundConfigs)
            {
                ClientSubMission clientActivity = new ClientSubMission();
                clientActivity.Index = it.id;
                clientActivity.Desc = GameDoc.StrLib[it.describ];
                clientActivity.TargetType = TargetTypeEnum.TeeGrowthFundLvl;
                clientActivity.PlayerPro = GameDoc.PlayerManager.PlayerLv;
                clientActivity.Target = it.targetplayerlv;
                clientActivity.EndTimestamp = -1;
                if (clientActivity.PlayerPro < clientActivity.Target)
                {
                    clientActivity.Status = MissionStatusEnum.MseUnFinished;
                }
                else
                {
                    if (hasGetIds.Contains(clientActivity.Index))
                    {
                        clientActivity.Status = MissionStatusEnum.MseFinishedAndClaim;
                    }
                    else
                    {
                        clientActivity.Status = MissionStatusEnum.MseFinished;
                    }
                }
                clientActivity.Reward = new RepeatedField<Reward>();
                var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<RewardConfig>()["rewardid"][it.reward];
                if (rewardConf != null)
                {
                    foreach (var item in rewardConf.showreward)
                    {
                        clientActivity.Reward.Add(new Reward() { Count = item[2], Id = item[1], RewardType = (RewardTypeEnum)item[0] });
                    }
                }
                clientActivity.Desc = string.Format(clientActivity.Desc, clientActivity.Target);
                activity.MissionList.Add(new GrowthFundMission(clientActivity, activity));
            }
            activity.InitLoaders();
            InitAction?.Invoke();
        }
    }
}