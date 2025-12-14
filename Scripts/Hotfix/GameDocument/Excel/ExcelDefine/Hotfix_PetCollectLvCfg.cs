using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetCollectLvCfg : HotfixConfigBase
    {
        /// <summary> 图鉴等级 * </summary>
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

        /// <summary> 下一级所需经验  </summary>
        private bool isInit_upexp;
        private int _upexp;
        public int upexp
        {
            get
            {
                if (!isInit_upexp) { isInit_upexp = true; _upexp = GetInt("upexp"); }
                return _upexp;
            }
        }

        /// <summary> 提供总属性  </summary>
        private bool isInit_offerproperty;
        private List<List<int>> _offerproperty;
        public List<List<int>> offerproperty
        {
            get
            {
                if (!isInit_offerproperty) { isInit_offerproperty = true; _offerproperty = GetIntList2("offerproperty"); }
                return _offerproperty;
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
