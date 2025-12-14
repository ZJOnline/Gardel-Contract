using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingBuffProperty : ConfigBase
    {
        /// <summary> 属性Id * </summary>
        public int id;
        /// <summary> 名字(id of StringRes)  </summary>
        public int name;
        /// <summary> BUFF类型图标  </summary>
        public string icon;
        /// <summary> 战斗使用上限  </summary>
        public int max_limit;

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
