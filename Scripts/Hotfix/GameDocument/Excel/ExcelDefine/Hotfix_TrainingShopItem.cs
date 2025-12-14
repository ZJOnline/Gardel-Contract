using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingShopItem : HotfixConfigBase
    {
        /// <summary> 道具ID * </summary>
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

        /// <summary> 类型(1buff 2魔灵)  </summary>
        private bool isInit_buff;
        private int _buff;
        public int buff
        {
            get
            {
                if (!isInit_buff) { isInit_buff = true; _buff = GetInt("buff"); }
                return _buff;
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
