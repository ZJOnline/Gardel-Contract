using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ArenaConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 每日免费挑战次数  </summary>
        public int dailyfreetimes;
        /// <summary> 每次挑战消耗  </summary>
        public List<int> challengeconsume;
        /// <summary> 道具购买的商品ID  </summary>
        public List<int> ticketprice;
        /// <summary> 排行榜刷新时间间隔  </summary>
        public int rankrefrshtime;
        /// <summary> 竞技场每日任务  </summary>
        public List<int> dailymission;
        /// <summary> 竞技场挑战任务  </summary>
        public List<int> challengemission;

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
