using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ForInvBossCloneCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 积分加成  </summary>
        public int integraladdition;
        /// <summary> 资源底  </summary>
        public string res;
        /// <summary> 显示特定的文字  </summary>
        public int showname;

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
