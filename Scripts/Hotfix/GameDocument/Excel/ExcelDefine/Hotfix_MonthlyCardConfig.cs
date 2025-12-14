using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MonthlyCardConfig : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 立即获得的奖励  </summary>
        private bool isInit_instantrewards;
        private List<List<int>> _instantrewards;
        public List<List<int>> instantrewards
        {
            get
            {
                if (!isInit_instantrewards) { isInit_instantrewards = true; _instantrewards = GetIntList2("instantrewards"); }
                return _instantrewards;
            }
        }

        /// <summary> 每日获得奖励  </summary>
        private bool isInit_everydayrewards;
        private List<List<int>> _everydayrewards;
        public List<List<int>> everydayrewards
        {
            get
            {
                if (!isInit_everydayrewards) { isInit_everydayrewards = true; _everydayrewards = GetIntList2("everydayrewards"); }
                return _everydayrewards;
            }
        }

        /// <summary> 总计获得魔石奖励  </summary>
        private bool isInit_sumrewards;
        private int _sumrewards;
        public int sumrewards
        {
            get
            {
                if (!isInit_sumrewards) { isInit_sumrewards = true; _sumrewards = GetInt("sumrewards"); }
                return _sumrewards;
            }
        }

        /// <summary> 价格魔晶  </summary>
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

        /// <summary> 购买品项Id  </summary>
        private bool isInit_rechargeproductid;
        private int _rechargeproductid;
        public int rechargeproductid
        {
            get
            {
                if (!isInit_rechargeproductid) { isInit_rechargeproductid = true; _rechargeproductid = GetInt("rechargeproductid"); }
                return _rechargeproductid;
            }
        }

        /// <summary> 物品名称  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 物品品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 资源名称  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 道具提示  </summary>
        private bool isInit_tips;
        private int _tips;
        public int tips
        {
            get
            {
                if (!isInit_tips) { isInit_tips = true; _tips = GetInt("tips"); }
                return _tips;
            }
        }

        /// <summary> 物品描述  </summary>
        private bool isInit_desc_tips;
        private int _desc_tips;
        public int desc_tips
        {
            get
            {
                if (!isInit_desc_tips) { isInit_desc_tips = true; _desc_tips = GetInt("desc_tips"); }
                return _desc_tips;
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
