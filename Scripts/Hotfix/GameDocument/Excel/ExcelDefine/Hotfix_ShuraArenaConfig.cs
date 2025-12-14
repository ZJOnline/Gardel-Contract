using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShuraArenaConfig : HotfixConfigBase
    {
        /// <summary> 层数 * </summary>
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

        /// <summary> 展示玩家人数  </summary>
        private bool isInit_showsize;
        private int _showsize;
        public int showsize
        {
            get
            {
                if (!isInit_showsize) { isInit_showsize = true; _showsize = GetInt("showsize"); }
                return _showsize;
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
