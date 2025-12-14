using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArenaConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 每日免费挑战次数  </summary>
        private bool isInit_dailyfreetimes;
        private int _dailyfreetimes;
        public int dailyfreetimes
        {
            get
            {
                if (!isInit_dailyfreetimes) { isInit_dailyfreetimes = true; _dailyfreetimes = GetInt("dailyfreetimes"); }
                return _dailyfreetimes;
            }
        }

        /// <summary> 每次挑战消耗  </summary>
        private bool isInit_challengeconsume;
        private List<int> _challengeconsume;
        public List<int> challengeconsume
        {
            get
            {
                if (!isInit_challengeconsume) { isInit_challengeconsume = true; _challengeconsume = GetIntList("challengeconsume"); }
                return _challengeconsume;
            }
        }

        /// <summary> 道具购买的商品ID  </summary>
        private bool isInit_ticketprice;
        private List<int> _ticketprice;
        public List<int> ticketprice
        {
            get
            {
                if (!isInit_ticketprice) { isInit_ticketprice = true; _ticketprice = GetIntList("ticketprice"); }
                return _ticketprice;
            }
        }

        /// <summary> 排行榜刷新时间间隔  </summary>
        private bool isInit_rankrefrshtime;
        private int _rankrefrshtime;
        public int rankrefrshtime
        {
            get
            {
                if (!isInit_rankrefrshtime) { isInit_rankrefrshtime = true; _rankrefrshtime = GetInt("rankrefrshtime"); }
                return _rankrefrshtime;
            }
        }

        /// <summary> 竞技场每日任务  </summary>
        private bool isInit_dailymission;
        private List<int> _dailymission;
        public List<int> dailymission
        {
            get
            {
                if (!isInit_dailymission) { isInit_dailymission = true; _dailymission = GetIntList("dailymission"); }
                return _dailymission;
            }
        }

        /// <summary> 竞技场挑战任务  </summary>
        private bool isInit_challengemission;
        private List<int> _challengemission;
        public List<int> challengemission
        {
            get
            {
                if (!isInit_challengemission) { isInit_challengemission = true; _challengemission = GetIntList("challengemission"); }
                return _challengemission;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
