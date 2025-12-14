using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistActivityBossType : ConfigBase
    {
        /// <summary> 迷雾森林单位枚举 * </summary>
        public int unittype;
        /// <summary> 二阶段描述  </summary>
        public int desc;
        /// <summary> 血条下面的描述  </summary>
        public int stagetip;
        /// <summary> Boss头像  </summary>
        public string iconres;
        /// <summary> Boss各个阶段的图标跟描述  </summary>
        public List<string> stagedesc;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "unittype":
					return unittype;
				default:
					return null;
			}
		}
    }
}
