using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneBlessPropertyCfg : ConfigBase
    {
        /// <summary> 符文品质 * </summary>
        public int runerarity;
        /// <summary> 祝福消耗  </summary>
        public List<List<int>> blessconsume;
        /// <summary> 满级祝福附属性  </summary>
        public List<List<int>> finalproperty;
        /// <summary> 客户端显示附属性区间  </summary>
        public List<List<int>> showproertyrange;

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
