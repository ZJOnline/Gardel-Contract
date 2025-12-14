using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffDisplayCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 战斗内效果图片  </summary>
        public string icontop;
        /// <summary> 战斗内种族图片  </summary>
        public string iconbottom;
        /// <summary> 战斗外资源名字（通用）  </summary>
        public string uiicon;
        /// <summary> 增减益效果  </summary>
        public int number;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 品质  </summary>
        public int grade;
        /// <summary> 是否在战斗界面显示  </summary>
        public bool isshowinfight;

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
