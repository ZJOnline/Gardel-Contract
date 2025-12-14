using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightAttribute : HotfixConfigBase
    {
        /// <summary> 属性Id * </summary>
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

        /// <summary> 是否是百比值  </summary>
        private bool isInit_ispersent;
        private int _ispersent;
        public int ispersent
        {
            get
            {
                if (!isInit_ispersent) { isInit_ispersent = true; _ispersent = GetInt("ispersent"); }
                return _ispersent;
            }
        }

        /// <summary> 玩家基础属性  </summary>
        private bool isInit_playerdefault;
        private Fix64 _playerdefault;
        public Fix64 playerdefault
        {
            get
            {
                if (!isInit_playerdefault) { isInit_playerdefault = true; _playerdefault = GetFix64("playerdefault"); }
                return _playerdefault;
            }
        }

        /// <summary> 变化时是否飘字  </summary>
        private bool isInit_isshowchange;
        private bool _isshowchange;
        public bool isshowchange
        {
            get
            {
                if (!isInit_isshowchange) { isInit_isshowchange = true; _isshowchange = GetBool("isshowchange"); }
                return _isshowchange;
            }
        }

        /// <summary> 是否有最小百分比加成限制  </summary>
        private bool isInit_islimitminpersent;
        private bool _islimitminpersent;
        public bool islimitminpersent
        {
            get
            {
                if (!isInit_islimitminpersent) { isInit_islimitminpersent = true; _islimitminpersent = GetBool("islimitminpersent"); }
                return _islimitminpersent;
            }
        }

        /// <summary> 最小加成百分比  </summary>
        private bool isInit_minpersent;
        private int _minpersent;
        public int minpersent
        {
            get
            {
                if (!isInit_minpersent) { isInit_minpersent = true; _minpersent = GetInt("minpersent"); }
                return _minpersent;
            }
        }

        /// <summary> 是否有最大百分比加成限制  </summary>
        private bool isInit_islimitmaxpersent;
        private bool _islimitmaxpersent;
        public bool islimitmaxpersent
        {
            get
            {
                if (!isInit_islimitmaxpersent) { isInit_islimitmaxpersent = true; _islimitmaxpersent = GetBool("islimitmaxpersent"); }
                return _islimitmaxpersent;
            }
        }

        /// <summary> Boss是否有最大百分比加成限制  </summary>
        private bool isInit_islimitmaxpersent_boss;
        private bool _islimitmaxpersent_boss;
        public bool islimitmaxpersent_boss
        {
            get
            {
                if (!isInit_islimitmaxpersent_boss) { isInit_islimitmaxpersent_boss = true; _islimitmaxpersent_boss = GetBool("islimitmaxpersent_boss"); }
                return _islimitmaxpersent_boss;
            }
        }

        /// <summary> 最大加成百分比  </summary>
        private bool isInit_maxpersent;
        private int _maxpersent;
        public int maxpersent
        {
            get
            {
                if (!isInit_maxpersent) { isInit_maxpersent = true; _maxpersent = GetInt("maxpersent"); }
                return _maxpersent;
            }
        }

        /// <summary> 是否有最小值限制  </summary>
        private bool isInit_islimitminvalue;
        private bool _islimitminvalue;
        public bool islimitminvalue
        {
            get
            {
                if (!isInit_islimitminvalue) { isInit_islimitminvalue = true; _islimitminvalue = GetBool("islimitminvalue"); }
                return _islimitminvalue;
            }
        }

        /// <summary> 最小值  </summary>
        private bool isInit_minvalue;
        private int _minvalue;
        public int minvalue
        {
            get
            {
                if (!isInit_minvalue) { isInit_minvalue = true; _minvalue = GetInt("minvalue"); }
                return _minvalue;
            }
        }

        /// <summary> 是否有最大值限制  </summary>
        private bool isInit_islimitmaxvalue;
        private bool _islimitmaxvalue;
        public bool islimitmaxvalue
        {
            get
            {
                if (!isInit_islimitmaxvalue) { isInit_islimitmaxvalue = true; _islimitmaxvalue = GetBool("islimitmaxvalue"); }
                return _islimitmaxvalue;
            }
        }

        /// <summary> 最大值  </summary>
        private bool isInit_maxvalue;
        private int _maxvalue;
        public int maxvalue
        {
            get
            {
                if (!isInit_maxvalue) { isInit_maxvalue = true; _maxvalue = GetInt("maxvalue"); }
                return _maxvalue;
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
