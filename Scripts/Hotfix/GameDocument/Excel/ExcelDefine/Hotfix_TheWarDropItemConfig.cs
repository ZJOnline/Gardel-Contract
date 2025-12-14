using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarDropItemConfig : HotfixConfigBase
    {
        /// <summary> 道具掉落组id * </summary>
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

        /// <summary> 掉落池描述  </summary>
        private bool isInit_dropdescrib;
        private int _dropdescrib;
        public int dropdescrib
        {
            get
            {
                if (!isInit_dropdescrib) { isInit_dropdescrib = true; _dropdescrib = GetInt("dropdescrib"); }
                return _dropdescrib;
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
