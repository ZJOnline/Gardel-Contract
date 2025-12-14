using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class QuickChat : ConfigBase
    {
        /// <summary> 快速聊天配置 * </summary>
        public int id;
        /// <summary> 配置对应语言  </summary>
        public int stringresid;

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
