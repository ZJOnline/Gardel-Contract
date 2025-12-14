using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DemonDescendsConfig : ConfigBase
    {
        /// <summary> 配置 * </summary>
        public int id;
        /// <summary> 活动抽奖道具  </summary>
        public List<int> drawuseitem;
        /// <summary> 充值奖励需要点券  </summary>
        public int rechargerewardneedcoupon;
        /// <summary> 单次充值任务奖励个数  </summary>
        public int eachrechargerewards;
        /// <summary> 道具购买上限  </summary>
        public int buyupperlimit;
        /// <summary> 道具购买单价  </summary>
        public List<int> price;
        /// <summary> 每日任务  </summary>
        public List<int> dailymission;
        /// <summary> 单次抽奖积分  </summary>
        public int eachdrawscore;
        /// <summary> 上榜最低分数  </summary>
        public int rankingneedminscore;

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
