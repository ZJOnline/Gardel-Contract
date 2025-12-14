using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_SaleManGoodsCfg : HotfixConfigBase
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

        /// <summary> shopShellId  </summary>
        private bool isInit_shopshellid;
        private int _shopshellid;
        public int shopshellid
        {
            get
            {
                if (!isInit_shopshellid) { isInit_shopshellid = true; _shopshellid = GetInt("shopshellid"); }
                return _shopshellid;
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
