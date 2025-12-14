using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffTriggerConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int triggerid;
        /// <summary> Buff触发效果的触发时机  </summary>
        public int triggertime;
        /// <summary> Buff触发效果的必要条件  </summary>
        public List<List<float>> triggercondition;
        /// <summary> Buff触发效果  </summary>
        public List<List<float>> triggerfunc;
        /// <summary> 效果生效特效Id(FightEffect)  </summary>
        public int funcfxid;
        /// <summary> 效果命中特效Id(FightEffect)  </summary>
        public int hitfxid;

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
