using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AdsConfig : HotfixConfigBase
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

        /// <summary> 普通广告奖励(RewardConfig表ID)  </summary>
        private bool isInit_freeadsgiftreward;
        private int _freeadsgiftreward;
        public int freeadsgiftreward
        {
            get
            {
                if (!isInit_freeadsgiftreward) { isInit_freeadsgiftreward = true; _freeadsgiftreward = GetInt("freeadsgiftreward"); }
                return _freeadsgiftreward;
            }
        }

        /// <summary> 转盘奖品列表(RewardConfig表ID)  </summary>
        private bool isInit_wheelbonuslist;
        private int _wheelbonuslist;
        public int wheelbonuslist
        {
            get
            {
                if (!isInit_wheelbonuslist) { isInit_wheelbonuslist = true; _wheelbonuslist = GetInt("wheelbonuslist"); }
                return _wheelbonuslist;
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
