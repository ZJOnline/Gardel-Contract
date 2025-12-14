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
    public interface IActivityLoader
    {
        void SortList();
        List<ActivityLoaderData> LoaderDatas { get; set; }
    }
    /// <summary>
    /// 活动红点可以有奖励领取
    /// </summary>
    public interface IActivityRedGetAward
    {
        /// <summary>
        /// 能够获得奖励的任务的数量
        /// </summary>
        int HasGetAwardCount { get; }
    }
    /// <summary> 通用模板任务 </summary>
    public class GeneralActivity : NormalActivity, IActivityLoader, IActivityRedGetAward, IShowActivity
    {
        private Template m_templateData;
        public virtual string PageNodeName
        {
            get
            {
                if (ID == (int)ActivityTypeEnum.AteItemCard)
                {
                    return AssetList.ActivityItemCard;
                }
                switch (ActivityType)
                {
                    case ActivityTypeEnum.AteBuyItem:
                        return AssetList.ActivityBuyItemTemplate;
                    default:
                        return AssetList.ActivityCommTemplate;
                }
            }
        }
        /// <summary> 活动ID </summary>
        public override long ID => m_templateData.ActivityID;
        /// <summary> 活动名称 </summary>
        public override string Name => m_templateData.ActivityName;
        public override string Icon => GetActivityImgName();
        /// <summary> 活动描述 </summary>
        public override string ActivityDescrib => m_templateData.ActivityDes;
        /// <summary> 是否是模板类型的通用活动 </summary>
        public bool IsTemplateGA { get; private set; }
        public List<ActivityLoaderData> LoaderDatas { get; set; } = new List<ActivityLoaderData>();
        public virtual int HasGetAwardCount => MissionList.Where((it) => it.State == MissionStatusEnum.MseFinished).Count()
            + ExchangeList.Where((it) => it.State == MissionStatusEnum.MseFinished).Count()
            + ExchangeList.Where((it) => it.CanExchange).Count()
            + BuyItemList.Where((it) => it.Price.Num == 0 && it.AlreadBuyTimes < it.LimitBuyCount).Count();//免费红点
        /// <summary>
        /// 是否是重置任务
        /// </summary>
        public virtual bool IsResetActivity => NextResetTime > 0;

        public string GetTimeDescript()
        {
            if (IsResetActivity)
                return TimeSpan.FromMilliseconds(NextResetTime - CommonTools.CurrentTimestamp).GetACTEndCountDown();
            return base.GetStateRelativeTimeSpan().GetACTEndCountDown();
        }
        private long NextResetTime;
        public string GetActivityImgName()
        {
            return m_templateData.HeadImageName;
        }

        public GeneralActivity(ClientActivity activityData)
            : base(activityData)
        {
            NextResetTime = activityData.NextResetTime;
        }

        public void InitLoaders()
        {
            LoaderDatas.Clear();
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

            InitLoaders();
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

            public Template(ClientActivity activityData, GeneralActivity hostActivity)
            {
                ActivityDes = activityData.Desc;
                HeadImageName = activityData.PictureName;
                ActivityID = activityData.ActicityId;
                ActivityName = activityData.Title;
            }
        }

        /// <summary>
        /// 通用活动工厂方法
        /// </summary>
        /// <param name="activityData"></param>
        /// <returns></returns>
        public static GeneralActivity CreateActivityFactory(ClientActivity activityData)
        {
            GeneralActivity ga = null;
            if (activityData.Template == GeneralActivityTemplate.GatNull)
            {
                ga = new GeneralActivity(activityData);
                Debug.Log($"<color=#ff00ff>初始化活动(通用){ga.Name}</color>");
            }
            else
            {
                switch (activityData.Template)
                {
                    case GeneralActivityTemplate.GatAlienRequest:
                        ga = new AlienRequestActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatSevenDaysSignIn:
                        ga = new SevenDayActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatSimpleExchange:
                        ga = new SimpleExchangeActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatCumuRecharge:
                        ga = new CumulativeRechargeActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatCumuOnline:
                        ga = new CumulativeOnlineActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatDailyOnline:
                        ga = new CumulativeOnlineActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatLimitedTimeDiscountStore:
                        ga = new LimitedTimeDiscountStoreActivity(activityData);
                        break;
                    case GeneralActivityTemplate.GatApocalypseBlessing:
                        ga = new ApocalypseBlessingActivity(activityData);
                        break;
                }
                if (ga != null)
                {
                    Debug.Log($"<color=#ff00ff>初始化活动(通用){ga.Name}:{activityData.Template}</color>");
                }
                else
                {
                    Debug.Log($"<color=#ff00ff>客户端未初始化活动(通用) {activityData.Template}</color>");
                }

            }
            return ga;

        }
        /// <summary>
        /// 设置活动的重置时间
        /// </summary>
        /// <param name="endTime"></param>
        public virtual void ResetActivityRefreshTime(long endTime)
        {
            NextResetTime = endTime;
            foreach (var it in MissionList)
            {
                var mission = it as IActivityItem;
                if (it.State != MissionStatusEnum.MseExpired)
                    mission.DoUpdate(0, MissionStatusEnum.MseUnFinished);
            }
            foreach (var it in ExchangeList)
            {
                if (it.State != MissionStatusEnum.MseExpired)
                    it.DoUpdate(0, MissionStatusEnum.MseUnFinished);
            }
            foreach (var it in BuyItemList)
            {
                it.DoUpdate(0, MissionStatusEnum.MseUnFinished);
            }

        }
    }
}
