using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistTriggerEffect : ConfigBase
    {
        /// <summary> 特效ID * </summary>
        public int effectid;
        /// <summary> 特效资源名称  </summary>
        public string effectres;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "effectid":
					return effectid;
				default:
					return null;
			}
		}
    }
}
