using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HelpTipPageConfig : ConfigBase
    {
        /// <summary> 唯一标识 * </summary>
        public int id;
        /// <summary> 待显示元素列表，按顺序显示  </summary>
        public List<List<int>> contents;
        /// <summary> 备注  </summary>
        public string description;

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
