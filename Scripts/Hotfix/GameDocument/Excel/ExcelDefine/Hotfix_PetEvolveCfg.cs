using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetEvolveCfg : HotfixConfigBase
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

        /// <summary> 下一级消耗  </summary>
        private bool isInit_upconsume;
        private List<List<int>> _upconsume;
        public List<List<int>> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList2("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 增加战力  </summary>
        private bool isInit_addability;
        private int _addability;
        public int addability
        {
            get
            {
                if (!isInit_addability) { isInit_addability = true; _addability = GetInt("addability"); }
                return _addability;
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
