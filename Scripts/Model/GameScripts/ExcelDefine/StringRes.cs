using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StringRes : ConfigBase
    {
        /// <summary> 編號 * </summary>
        public int id;
        /// <summary> 简中内容  </summary>
        public string content_cn;
        /// <summary> 繁中內容  </summary>
        public string content_tw;
        /// <summary> 英文  </summary>
        public string content_en;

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
