using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaHonorBigTypeCfg : ConfigBase
    {
        /// <summary> 分组 * </summary>
        public int bigtype;
        /// <summary> 背景图  </summary>
        public string bg;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 名字图片  </summary>
        public string nameimage;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "bigtype":
					return bigtype;
				default:
					return null;
			}
		}
    }
}
