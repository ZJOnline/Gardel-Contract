using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DemonDescendsConfig : HotfixConfigBase
    {
        /// <summary> 配置 * </summary>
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

        /// <summary> 活动抽奖道具  </summary>
        private bool isInit_drawuseitem;
        private List<int> _drawuseitem;
        public List<int> drawuseitem
        {
            get
            {
                if (!isInit_drawuseitem) { isInit_drawuseitem = true; _drawuseitem = GetIntList("drawuseitem"); }
                return _drawuseitem;
            }
        }

        /// <summary> 充值奖励需要点券  </summary>
        private bool isInit_rechargerewardneedcoupon;
        private int _rechargerewardneedcoupon;
        public int rechargerewardneedcoupon
        {
            get
            {
                if (!isInit_rechargerewardneedcoupon) { isInit_rechargerewardneedcoupon = true; _rechargerewardneedcoupon = GetInt("rechargerewardneedcoupon"); }
                return _rechargerewardneedcoupon;
            }
        }

        /// <summary> 单次充值任务奖励个数  </summary>
        private bool isInit_eachrechargerewards;
        private int _eachrechargerewards;
        public int eachrechargerewards
        {
            get
            {
                if (!isInit_eachrechargerewards) { isInit_eachrechargerewards = true; _eachrechargerewards = GetInt("eachrechargerewards"); }
                return _eachrechargerewards;
            }
        }

        /// <summary> 道具购买上限  </summary>
        private bool isInit_buyupperlimit;
        private int _buyupperlimit;
        public int buyupperlimit
        {
            get
            {
                if (!isInit_buyupperlimit) { isInit_buyupperlimit = true; _buyupperlimit = GetInt("buyupperlimit"); }
                return _buyupperlimit;
            }
        }

        /// <summary> 道具购买单价  </summary>
        private bool isInit_price;
        private List<int> _price;
        public List<int> price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetIntList("price"); }
                return _price;
            }
        }

        /// <summary> 每日任务  </summary>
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

        /// <summary> 单次抽奖积分  </summary>
        private bool isInit_eachdrawscore;
        private int _eachdrawscore;
        public int eachdrawscore
        {
            get
            {
                if (!isInit_eachdrawscore) { isInit_eachdrawscore = true; _eachdrawscore = GetInt("eachdrawscore"); }
                return _eachdrawscore;
            }
        }

        /// <summary> 上榜最低分数  </summary>
        private bool isInit_rankingneedminscore;
        private int _rankingneedminscore;
        public int rankingneedminscore
        {
            get
            {
                if (!isInit_rankingneedminscore) { isInit_rankingneedminscore = true; _rankingneedminscore = GetInt("rankingneedminscore"); }
                return _rankingneedminscore;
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
