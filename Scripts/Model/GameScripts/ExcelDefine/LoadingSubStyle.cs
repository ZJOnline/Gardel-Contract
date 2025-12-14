using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class LoadingSubStyle : ConfigBase
    {
        /// <summary> 子类型 * </summary>
        public int substyle;
        /// <summary>
        ///随机loading背景图配置Id
        ///(LoadingBgRandom配置)
        /// </summary>
        public int loadingbgrandomid;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "substyle":
					return substyle;
				default:
					return null;
			}
		}
    }
}
