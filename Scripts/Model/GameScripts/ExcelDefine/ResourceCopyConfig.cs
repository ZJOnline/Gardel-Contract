using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ResourceCopyConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 副本名  </summary>
        public int copyname;
        /// <summary> 初始可挑战次数  </summary>
        public int challengetimes;
        /// <summary> 购买消耗  </summary>
        public List<int> buytimesconsume;
        /// <summary> 特效  </summary>
        public string effect;
        /// <summary> 展示的资源图片  </summary>
        public string res;
        /// <summary> 文字颜色  </summary>
        public string textcolor;
        /// <summary> 掉落道具  </summary>
        public List<List<int>> showreward;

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
