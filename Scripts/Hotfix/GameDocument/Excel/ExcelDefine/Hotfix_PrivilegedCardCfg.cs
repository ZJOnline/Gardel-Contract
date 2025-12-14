using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PrivilegedCardCfg : HotfixConfigBase
    {
        /// <summary> 不要改id * </summary>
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

        /// <summary> 购买即得奖励  </summary>
        private bool isInit_instantreward;
        private List<List<int>> _instantreward;
        public List<List<int>> instantreward
        {
            get
            {
                if (!isInit_instantreward) { isInit_instantreward = true; _instantreward = GetIntList2("instantreward"); }
                return _instantreward;
            }
        }

        /// <summary> 增加对应功能使用次数  </summary>
        private bool isInit_addcount;
        private List<List<int>> _addcount;
        public List<List<int>> addcount
        {
            get
            {
                if (!isInit_addcount) { isInit_addcount = true; _addcount = GetIntList2("addcount"); }
                return _addcount;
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
