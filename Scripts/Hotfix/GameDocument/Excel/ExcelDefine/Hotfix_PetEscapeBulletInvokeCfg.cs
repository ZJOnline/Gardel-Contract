using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetEscapeBulletInvokeCfg : HotfixConfigBase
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

        /// <summary> 区间时间(秒)  </summary>
        private bool isInit_rangetime;
        private List<int> _rangetime;
        public List<int> rangetime
        {
            get
            {
                if (!isInit_rangetime) { isInit_rangetime = true; _rangetime = GetIntList("rangetime"); }
                return _rangetime;
            }
        }

        /// <summary> 发射时间间隔(毫秒)  </summary>
        private bool isInit_invokeinterval;
        private int _invokeinterval;
        public int invokeinterval
        {
            get
            {
                if (!isInit_invokeinterval) { isInit_invokeinterval = true; _invokeinterval = GetInt("invokeinterval"); }
                return _invokeinterval;
            }
        }

        /// <summary> 发射点  </summary>
        private bool isInit_invokepoints;
        private List<int> _invokepoints;
        public List<int> invokepoints
        {
            get
            {
                if (!isInit_invokepoints) { isInit_invokepoints = true; _invokepoints = GetIntList("invokepoints"); }
                return _invokepoints;
            }
        }

        /// <summary> 随机发射点数量  </summary>
        private bool isInit_invokepointnum;
        private int _invokepointnum;
        public int invokepointnum
        {
            get
            {
                if (!isInit_invokepointnum) { isInit_invokepointnum = true; _invokepointnum = GetInt("invokepointnum"); }
                return _invokepointnum;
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
