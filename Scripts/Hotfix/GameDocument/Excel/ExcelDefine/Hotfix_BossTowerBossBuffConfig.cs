using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BossTowerBossBuffConfig : HotfixConfigBase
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

        /// <summary> 前缀类型  </summary>
        private bool isInit_prefixtype;
        private int _prefixtype;
        public int prefixtype
        {
            get
            {
                if (!isInit_prefixtype) { isInit_prefixtype = true; _prefixtype = GetInt("prefixtype"); }
                return _prefixtype;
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
