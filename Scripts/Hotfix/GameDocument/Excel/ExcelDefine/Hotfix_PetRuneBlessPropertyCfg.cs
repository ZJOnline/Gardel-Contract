using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneBlessPropertyCfg : HotfixConfigBase
    {
        /// <summary> 符文品质 * </summary>
        private bool isInit_runerarity;
        private int _runerarity;
        public int runerarity
        {
            get
            {
                if (!isInit_runerarity) { isInit_runerarity = true; _runerarity = GetInt("runerarity"); }
                return _runerarity;
            }
        }

        /// <summary> 祝福消耗  </summary>
        private bool isInit_blessconsume;
        private List<List<int>> _blessconsume;
        public List<List<int>> blessconsume
        {
            get
            {
                if (!isInit_blessconsume) { isInit_blessconsume = true; _blessconsume = GetIntList2("blessconsume"); }
                return _blessconsume;
            }
        }

        /// <summary> 满级祝福附属性  </summary>
        private bool isInit_finalproperty;
        private List<List<int>> _finalproperty;
        public List<List<int>> finalproperty
        {
            get
            {
                if (!isInit_finalproperty) { isInit_finalproperty = true; _finalproperty = GetIntList2("finalproperty"); }
                return _finalproperty;
            }
        }

        /// <summary> 客户端显示附属性区间  </summary>
        private bool isInit_showproertyrange;
        private List<List<int>> _showproertyrange;
        public List<List<int>> showproertyrange
        {
            get
            {
                if (!isInit_showproertyrange) { isInit_showproertyrange = true; _showproertyrange = GetIntList2("showproertyrange"); }
                return _showproertyrange;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "runerarity":
					return runerarity;
				default:
					return null;
			}
		}
    }
}
