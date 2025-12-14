using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneBlessRateCfg : HotfixConfigBase
    {
        /// <summary> 祝福评级率 * </summary>
        private bool isInit_lvl;
        private int _lvl;
        public int lvl
        {
            get
            {
                if (!isInit_lvl) { isInit_lvl = true; _lvl = GetInt("lvl"); }
                return _lvl;
            }
        }

        /// <summary> 评级tag（文字表的id）  </summary>
        private bool isInit_tag;
        private int _tag;
        public int tag
        {
            get
            {
                if (!isInit_tag) { isInit_tag = true; _tag = GetInt("tag"); }
                return _tag;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "lvl":
					return lvl;
				default:
					return null;
			}
		}
    }
}
