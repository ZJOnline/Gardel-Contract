using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GoldExchange : HotfixConfigBase
    {
        /// <summary> 兑换次数 * </summary>
        private bool isInit_exchangetimes;
        private int _exchangetimes;
        public int exchangetimes
        {
            get
            {
                if (!isInit_exchangetimes) { isInit_exchangetimes = true; _exchangetimes = GetInt("exchangetimes"); }
                return _exchangetimes;
            }
        }

        /// <summary> 兑换消耗的钻石  </summary>
        private bool isInit_exneeddiamond;
        private int _exneeddiamond;
        public int exneeddiamond
        {
            get
            {
                if (!isInit_exneeddiamond) { isInit_exneeddiamond = true; _exneeddiamond = GetInt("exneeddiamond"); }
                return _exneeddiamond;
            }
        }

        /// <summary> 1倍兑换参数时长（单位秒）  </summary>
        private bool isInit_time;
        private int _time;
        public int time
        {
            get
            {
                if (!isInit_time) { isInit_time = true; _time = GetInt("time"); }
                return _time;
            }
        }

        /// <summary> 是否有VIP加成  </summary>
        private bool isInit_vipaddtion;
        private bool _vipaddtion;
        public bool vipaddtion
        {
            get
            {
                if (!isInit_vipaddtion) { isInit_vipaddtion = true; _vipaddtion = GetBool("vipaddtion"); }
                return _vipaddtion;
            }
        }

        /// <summary> 多倍兑换消耗的钻石  </summary>
        private bool isInit_multipleexneeddiamond;
        private int _multipleexneeddiamond;
        public int multipleexneeddiamond
        {
            get
            {
                if (!isInit_multipleexneeddiamond) { isInit_multipleexneeddiamond = true; _multipleexneeddiamond = GetInt("multipleexneeddiamond"); }
                return _multipleexneeddiamond;
            }
        }

        /// <summary> 倍数  </summary>
        private bool isInit_multiplenumber;
        private int _multiplenumber;
        public int multiplenumber
        {
            get
            {
                if (!isInit_multiplenumber) { isInit_multiplenumber = true; _multiplenumber = GetInt("multiplenumber"); }
                return _multiplenumber;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "exchangetimes":
					return exchangetimes;
				default:
					return null;
			}
		}
    }
}
