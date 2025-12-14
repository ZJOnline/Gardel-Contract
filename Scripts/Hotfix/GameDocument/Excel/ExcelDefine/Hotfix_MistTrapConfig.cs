using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistTrapConfig : HotfixConfigBase
    {
        /// <summary> 陷阱枚举 * </summary>
        private bool isInit_traptype;
        private int _traptype;
        public int traptype
        {
            get
            {
                if (!isInit_traptype) { isInit_traptype = true; _traptype = GetInt("traptype"); }
                return _traptype;
            }
        }

        /// <summary> 陷阱名称  </summary>
        private bool isInit_trapname;
        private int _trapname;
        public int trapname
        {
            get
            {
                if (!isInit_trapname) { isInit_trapname = true; _trapname = GetInt("trapname"); }
                return _trapname;
            }
        }

        /// <summary> 陷阱品质  </summary>
        private bool isInit_trapquality;
        private int _trapquality;
        public int trapquality
        {
            get
            {
                if (!isInit_trapquality) { isInit_trapquality = true; _trapquality = GetInt("trapquality"); }
                return _trapquality;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "traptype":
					return traptype;
				default:
					return null;
			}
		}
    }
}
