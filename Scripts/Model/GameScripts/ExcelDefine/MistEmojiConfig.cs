using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistEmojiConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 表情文本id  </summary>
        public int textid;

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
