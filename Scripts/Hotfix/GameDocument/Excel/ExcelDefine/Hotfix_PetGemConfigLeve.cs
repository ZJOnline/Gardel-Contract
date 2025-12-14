using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetGemConfigLeve : HotfixConfigBase
    {
        /// <summary> 宝石精炼等级 * </summary>
        private bool isInit_lv;
        private int _lv;
        public int lv
        {
            get
            {
                if (!isInit_lv) { isInit_lv = true; _lv = GetInt("lv"); }
                return _lv;
            }
        }

        /// <summary> 精炼消耗  </summary>
        private bool isInit_uplvconsume;
        private List<List<int>> _uplvconsume;
        public List<List<int>> uplvconsume
        {
            get
            {
                if (!isInit_uplvconsume) { isInit_uplvconsume = true; _uplvconsume = GetIntList2("uplvconsume"); }
                return _uplvconsume;
            }
        }

        /// <summary> 宝石出售  </summary>
        private bool isInit_gemsale;
        private List<List<int>> _gemsale;
        public List<List<int>> gemsale
        {
            get
            {
                if (!isInit_gemsale) { isInit_gemsale = true; _gemsale = GetIntList2("gemsale"); }
                return _gemsale;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lv":
					return lv;
				default:
					return null;
			}
		}
    }
}
