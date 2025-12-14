using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public class TheWarPlan
    {
        private long m_theWarEndTimestamp;
        private long m_theWarStartTimestamp;

        private bool m_open;
        private int m_notAllowJoinMinites => GameDocument.Instance.TheWarManager.ConstConfig.preendtime;
        private string m_mapName;

        /// <summary> 本次开放地图配置表 </summary>
        public TheWarMapConfig MapConfig => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarMapConfig>()["mapname"][m_mapName];

        /// <summary> 指示本次计划的状态 </summary>
        public PlanStateEnum State
        {
            get
            {
                var serverTime = CommonTools.ServerTime;
                if (m_open)
                {
                    var endTime = CommonTools.TimestampToDateTime(m_theWarEndTimestamp);
                    var endRemain = endTime - serverTime;
                    if (endRemain.TotalMinutes <= 0) return PlanStateEnum.Over;
                    else if (endRemain.TotalMinutes < m_notAllowJoinMinites)
                    {
                        return PlanStateEnum.NotAllowJoin;
                    }
                    else
                    {
                        return PlanStateEnum.Activity;
                    }
                }
                else
                {
                    var starTime = CommonTools.TimestampToDateTime(m_theWarStartTimestamp);
                    var remainStart = starTime - serverTime;
                    if (remainStart.TotalMinutes <= 0) return PlanStateEnum.Activity;
                    else return PlanStateEnum.Over;
                }
            }
        }

        /// <summary> 远征活动结束时间倒计时 </summary>
        public TimeSpan EndTime
        {
            get
            {
                var state = State;
                if (state == PlanStateEnum.Activity || state == PlanStateEnum.NotAllowJoin)
                {
                    return TimeSpan.FromMilliseconds(m_theWarEndTimestamp - CommonTools.ServerTime.DateTimeToTimestamp());
                }
                return TimeSpan.Zero;
            }
        }

        /// <summary> 远征活动开启时间倒计时 </summary>
        public TimeSpan StarTime
        {
            get
            {
                var state = State;
                if (state == PlanStateEnum.Over)
                {
                    return TimeSpan.FromMilliseconds(m_theWarStartTimestamp - CommonTools.ServerTime.DateTimeToTimestamp());
                }
                return TimeSpan.Zero;
            }
        }

        public void Update(SC_UpdateTheWarState msg)
        {
            m_theWarEndTimestamp = msg.Open ? msg.SeasonTimestamp : 0;
            m_theWarStartTimestamp = msg.Open ? 0 : msg.SeasonTimestamp;
            m_open = msg.Open;
            m_mapName = msg.MapName;
        }

        public enum PlanStateEnum
        {
            /// <summary> 无 </summary>
            Null,
            /// <summary> 已结束 </summary>
            Over,
            /// <summary> 开放中 </summary>
            Activity,
            /// <summary> 开放中,但不可进入 </summary>
            NotAllowJoin,
        }

    }
}
