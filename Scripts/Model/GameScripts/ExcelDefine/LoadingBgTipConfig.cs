using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class LoadingBgTipConfig : ConfigBase
    {
        /// <summary> 背景图 * </summary>
        public string loadingbg;
        /// <summary> 随机Tips(为0表示不显示tips)  </summary>
        public int randomtipsid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "loadingbg":
					return loadingbg;
				default:
					return null;
			}
		}
    }
}
