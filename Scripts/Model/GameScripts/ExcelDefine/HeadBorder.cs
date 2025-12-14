using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class HeadBorder : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 头像框资源名  </summary>
        public string borderres;
        /// <summary> 默认头像框  </summary>
        public bool isdefault;
        /// <summary> 获取后到期时间  </summary>
        public int expiretime;
        /// <summary> 支持竞技场排名显示的资源  </summary>
        public string showarenarankres;
        /// <summary> 解锁条件提示  </summary>
        public int unlockadditiontip;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary>   </summary>
        public int title;
        /// <summary> 描述  </summary>
        public int desc;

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
