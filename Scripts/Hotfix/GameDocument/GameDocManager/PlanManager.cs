using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETHotfix.GameManager.Activity;

namespace ETHotfix.GameManager
{
    public class PlanInfo
    {
        public string Name;
        public string desc;

        public int NameNumber;
        public int DescNumber;
        public int Type;
        public string Showtime;
        public TargetView target;

        public Activity activity;

        TimeSpan AM;
        TimeSpan PM;

        public EnumActivityState state;

        public int SubType;

        public bool UnLockLevel;

        public bool isConfig;
        public PlanInfo(PlanConfig plan)
        {
            isConfig = true;
            state = EnumActivityState.Activiting;
            NameNumber = plan.name;
            DescNumber = plan.desc;
            Type = plan.type;
            Showtime = plan.showtime;
            target = (TargetView)plan.features;
            UnLockLevel = TargetManager.GetUnLock(target);
            if (Type == 2)
            {
                var timeSplit = Showtime.Split('-');
                if (timeSplit.Length == 2)
                {
                    AM = DateTime.Parse(timeSplit[0]).TimeOfDay;
                    PM = DateTime.Parse(timeSplit[1]).TimeOfDay;
                    var tempNow = CommonTools.ServerTimeByTimeZone;
                    if (tempNow.TimeOfDay < AM)
                        state = EnumActivityState.CommingSoon;
                    else if (tempNow.TimeOfDay > PM)
                        state = EnumActivityState.Overed;
                    else
                        state = EnumActivityState.Activiting;
                }
            }
            else
            {
                if (UnLockLevel==false)
                {
                    state = EnumActivityState.Activiting;
                }
                else
                {
                    state = EnumActivityState.CommingSoon;
                }
               
            }
            if (target == TargetView.ResourceBattle)
            {
                SubType = plan.subtype;
             
            }
        }

        public PlanInfo(Activity activity)
        {
            isConfig = false;
            Type = 2;
            Name = activity.Name;
            desc = string.Empty;
            Showtime = activity.ActivityTime.start.ToString("yyyy.MM.dd")+"-"+ activity.ActivityTime.end.ToString("yyyy.MM.dd");
            state = activity.State;
            this.activity = activity;
            if (activity is GeneralActivity gen)
            {
                var list = new List<RewardView>();
                foreach (var item in gen.MissionList)
                {
                    list.AddRange(item.RewardList);
                }
                var reward = list.OrderByDescending(s => s.Quality).Take(3);
                desc =GameDocument.Instance.StrLib[3300];
                foreach (var item in reward)
                {
                    desc += item.Name + "、";
                }
            }
            if (activity is EnemyIntrusionActivity enemy)
            {
                if (enemy.ShowRewardList.Count>0)
                {
                    desc = GameDocument.Instance.StrLib[3300];
                    var reward = enemy.ShowRewardList.OrderByDescending(s => s.Quality).Take(3);
                    foreach (var item in reward)
                    {
                        desc += item.Name + "、";
                    }
                }
                else
                {
                    desc = string.Empty;
                }

            }
            if (activity is PointInstanceActivity point)
            {
                desc = GameDocument.Instance.StrLib[3300];
                var reward = point.ShowRewardList.OrderByDescending(s => s.Quality).Take(3);
                foreach (var item in reward)
                {
                    desc += item.Name + "、";
                }
            }
            desc= desc.TrimEnd('、');
        }

        public int GetWeight()
        {
            int weight = 0;
            switch (state)
            {
                case EnumActivityState.CommingSoon:
                    weight = 9000; break;
                case EnumActivityState.Overed:
                    weight = 8000; break;
                case EnumActivityState.Activiting:
                    weight = 10000; break;
            }
            weight += (1000);
            return weight;
        }

        public void UpdataStatus()
        {
            if (Type != 2)
            {
                if (UnLockLevel==false)
                {
                    state = EnumActivityState.Activiting;
                }
                else
                {
                    state = EnumActivityState.CommingSoon;
                }
            }
        }
    }
    public class PlanManager : GameDocManagerBase
    {
        private MultiKeyDictionary<PlanConfig> planConfig => GameDoc.ExcelLoader.GetExcelData<PlanConfig>();

        List<PlanInfo> planInfosConfig;
        protected override void OnInit()
        {
            
        }

        public List<PlanInfo> GetInfos()
        {
            if (planInfosConfig == null)
            {
                planInfosConfig = new List<PlanInfo>();
                foreach (var item in planConfig.ToList())
                {
                    planInfosConfig.Add(new PlanInfo(item));
                }
            }
            var infos = new List<PlanInfo>(planInfosConfig);
            var dayActivity = GameDoc.ActivityManager.GetDayActivity();
            foreach (var item in dayActivity)
            {
                infos.Add(new PlanInfo(item));
            }
            var activities = GameDoc.ActivityManager.GetActivity(true);
            foreach (var item in activities)
            {
                infos.Add(new PlanInfo(item));
            }
            return infos.OrderByDescending(s => s.GetWeight()).ToList();
        }


        public override void Reset()
        {

        }
    }

}

