using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetCoreConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 未选中的标签  </summary>
        public string uncheckedlabel;
        /// <summary> 选中的标签  </summary>
        public string checkedlabel;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 抽卡概率  </summary>
        public int drawcardratetip;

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
