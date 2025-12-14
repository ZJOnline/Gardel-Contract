using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistRuleUIConfig : ConfigBase
    {
        /// <summary> ID * </summary>
        public int id;
        /// <summary> 地图规则UI  </summary>
        public List<string> prefablist;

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
