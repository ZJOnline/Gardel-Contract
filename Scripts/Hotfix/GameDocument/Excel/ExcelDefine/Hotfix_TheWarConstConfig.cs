using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarConstConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 活动预结算时间(分钟)  </summary>
        private bool isInit_preendtime;
        private int _preendtime;
        public int preendtime
        {
            get
            {
                if (!isInit_preendtime) { isInit_preendtime = true; _preendtime = GetInt("preendtime"); }
                return _preendtime;
            }
        }

        /// <summary> 重新携带宠物冷却时间  </summary>
        private bool isInit_rechargepettime;
        private int _rechargepettime;
        public int rechargepettime
        {
            get
            {
                if (!isInit_rechargepettime) { isInit_rechargepettime = true; _rechargepettime = GetInt("rechargepettime"); }
                return _rechargepettime;
            }
        }

        /// <summary> 收挂机资源冷却时间(分钟)  </summary>
        private bool isInit_cooldown_of_claimafkreward;
        private int _cooldown_of_claimafkreward;
        public int cooldown_of_claimafkreward
        {
            get
            {
                if (!isInit_cooldown_of_claimafkreward) { isInit_cooldown_of_claimafkreward = true; _cooldown_of_claimafkreward = GetInt("cooldown_of_claimafkreward"); }
                return _cooldown_of_claimafkreward;
            }
        }

        /// <summary> 野怪格子战斗星级恢复体力值  </summary>
        private bool isInit_mosterfightstarrecoverenergy;
        private List<List<int>> _mosterfightstarrecoverenergy;
        public List<List<int>> mosterfightstarrecoverenergy
        {
            get
            {
                if (!isInit_mosterfightstarrecoverenergy) { isInit_mosterfightstarrecoverenergy = true; _mosterfightstarrecoverenergy = GetIntList2("mosterfightstarrecoverenergy"); }
                return _mosterfightstarrecoverenergy;
            }
        }

        /// <summary> 玩家格子战斗星级恢复体力值  </summary>
        private bool isInit_playerfightstarrecoverenergy;
        private List<List<int>> _playerfightstarrecoverenergy;
        public List<List<int>> playerfightstarrecoverenergy
        {
            get
            {
                if (!isInit_playerfightstarrecoverenergy) { isInit_playerfightstarrecoverenergy = true; _playerfightstarrecoverenergy = GetIntList2("playerfightstarrecoverenergy"); }
                return _playerfightstarrecoverenergy;
            }
        }

        /// <summary> 买活材料消耗(异界晶核)  </summary>
        private bool isInit_buybackcost;
        private List<List<int>> _buybackcost;
        public List<List<int>> buybackcost
        {
            get
            {
                if (!isInit_buybackcost) { isInit_buybackcost = true; _buybackcost = GetIntList2("buybackcost"); }
                return _buybackcost;
            }
        }

        /// <summary> 购买体力消耗  </summary>
        private bool isInit_buystamiacost;
        private List<List<int>> _buystamiacost;
        public List<List<int>> buystamiacost
        {
            get
            {
                if (!isInit_buystamiacost) { isInit_buystamiacost = true; _buystamiacost = GetIntList2("buystamiacost"); }
                return _buystamiacost;
            }
        }

        /// <summary> 购买回复体力值  </summary>
        private bool isInit_bustamiavalue;
        private int _bustamiavalue;
        public int bustamiavalue
        {
            get
            {
                if (!isInit_bustamiavalue) { isInit_bustamiavalue = true; _bustamiavalue = GetInt("bustamiavalue"); }
                return _bustamiavalue;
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
