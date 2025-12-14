using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneWorth : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 稀有度  </summary>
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

        /// <summary> 等级  </summary>
        private bool isInit_runelvl;
        private int _runelvl;
        public int runelvl
        {
            get
            {
                if (!isInit_runelvl) { isInit_runelvl = true; _runelvl = GetInt("runelvl"); }
                return _runelvl;
            }
        }

        /// <summary> 符文出售  </summary>
        private bool isInit_runesale;
        private List<List<int>> _runesale;
        public List<List<int>> runesale
        {
            get
            {
                if (!isInit_runesale) { isInit_runesale = true; _runesale = GetIntList2("runesale"); }
                return _runesale;
            }
        }

        /// <summary> 描述文字  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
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
