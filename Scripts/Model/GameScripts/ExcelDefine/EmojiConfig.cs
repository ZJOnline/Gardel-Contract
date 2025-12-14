using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class EmojiConfig : ConfigBase
    {
        /// <summary> 表情资源 * </summary>
        public string emojires;
        /// <summary> 表情描述  </summary>
        public int emojides;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "emojires":
					return emojires;
				default:
					return null;
			}
		}
    }
}
