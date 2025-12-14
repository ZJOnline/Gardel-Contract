using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetTransfer : HotfixConfigBase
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

        /// <summary> 转化的目标宠物Id  </summary>
        private bool isInit_targetpetid;
        private int _targetpetid;
        public int targetpetid
        {
            get
            {
                if (!isInit_targetpetid) { isInit_targetpetid = true; _targetpetid = GetInt("targetpetid"); }
                return _targetpetid;
            }
        }

        /// <summary> 转化概率  </summary>
        private bool isInit_odds;
        private int _odds;
        public int odds
        {
            get
            {
                if (!isInit_odds) { isInit_odds = true; _odds = GetInt("odds"); }
                return _odds;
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
