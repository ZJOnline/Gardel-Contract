using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HelpConfig : ConfigBase
    {
        /// <summary> 帮助名字 * </summary>
        public string name;
        /// <summary> 帮助内容  </summary>
        public int content;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "name":
					return name;
				default:
					return null;
			}
		}
    }
}
