using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffTriggerConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_triggerid;
        private int _triggerid;
        public int triggerid
        {
            get
            {
                if (!isInit_triggerid) { isInit_triggerid = true; _triggerid = GetInt("triggerid"); }
                return _triggerid;
            }
        }

        /// <summary> Buff触发效果的触发时机  </summary>
        private bool isInit_triggertime;
        private int _triggertime;
        public int triggertime
        {
            get
            {
                if (!isInit_triggertime) { isInit_triggertime = true; _triggertime = GetInt("triggertime"); }
                return _triggertime;
            }
        }

        /// <summary> Buff触发效果的必要条件  </summary>
        private bool isInit_triggercondition;
        private List<List<float>> _triggercondition;
        public List<List<float>> triggercondition
        {
            get
            {
                if (!isInit_triggercondition) { isInit_triggercondition = true; _triggercondition = GetFloatList2("triggercondition"); }
                return _triggercondition;
            }
        }

        /// <summary> Buff触发效果  </summary>
        private bool isInit_triggerfunc;
        private List<List<float>> _triggerfunc;
        public List<List<float>> triggerfunc
        {
            get
            {
                if (!isInit_triggerfunc) { isInit_triggerfunc = true; _triggerfunc = GetFloatList2("triggerfunc"); }
                return _triggerfunc;
            }
        }

        /// <summary> 效果生效特效Id(FightEffect)  </summary>
        private bool isInit_funcfxid;
        private int _funcfxid;
        public int funcfxid
        {
            get
            {
                if (!isInit_funcfxid) { isInit_funcfxid = true; _funcfxid = GetInt("funcfxid"); }
                return _funcfxid;
            }
        }

        /// <summary> 效果命中特效Id(FightEffect)  </summary>
        private bool isInit_hitfxid;
        private int _hitfxid;
        public int hitfxid
        {
            get
            {
                if (!isInit_hitfxid) { isInit_hitfxid = true; _hitfxid = GetInt("hitfxid"); }
                return _hitfxid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "triggerid":
					return triggerid;
				default:
					return null;
			}
		}
    }
}
